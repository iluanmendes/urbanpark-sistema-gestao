using backUrbanPark;
using backUrbanPark.Model;
using backUrbanPark.Model.DTO;
using MySqlConnector;

namespace backUrbanPark.Repository
{
    public static class SaidaVeiculoRepository
    {
        private const string SqlBuscarMovimentacaoAberta = @"
            SELECT
                mov.id_movimentacao AS IdMovimentacao,
                c.id_cliente AS IdCliente,
                c.nome AS NomeCliente,
                v.id_veiculo AS IdVeiculo,
                v.placa AS Placa,
                v.modelo AS Modelo,
                v.cor AS Cor,
                vg.id_vaga AS IdVaga,
                vg.numero_vaga AS NumeroVaga,
                mov.entrada AS DataHoraEntrada,
                mov.saida AS DataHoraSaida,
                mov.valor_pago AS ValorPago
            FROM movimentacoes AS mov
            INNER JOIN veiculos AS v
                ON v.id_veiculo = mov.id_veiculo
            INNER JOIN clientes AS c
                ON c.id_cliente = v.id_cliente
            INNER JOIN vagas AS vg
                ON vg.id_vaga = mov.id_vaga
            WHERE {0}
              AND mov.saida IS NULL
            LIMIT 1;";

        /// <summary>
        /// Busca os dados da movimentação ainda aberta do veículo informado pela placa.
        /// Retorna null se a placa não existir ou não houver entrada em aberto.
        /// </summary>
        public static DadosSaidaVeiculo? BuscarMovimentacaoAbertaPorPlaca(string placa)
        {
            return BuscarMovimentacaoAberta("v.placa = @valorBusca", "@valorBusca", placa);
        }

        /// <summary>
        /// Busca os dados da movimentação aberta associada à vaga selecionada no painel.
        /// Retorna null se a vaga não tiver movimentação em aberto.
        /// </summary>
        public static DadosSaidaVeiculo? BuscarMovimentacaoAbertaPorIdVaga(int idVaga)
        {
            return BuscarMovimentacaoAberta("mov.id_vaga = @valorBusca", "@valorBusca", idVaga);
        }

        private static DadosSaidaVeiculo? BuscarMovimentacaoAberta(
            string condicaoBusca,
            string nomeParametro,
            object valorBusca)
        {
            string sql = string.Format(SqlBuscarMovimentacaoAberta, condicaoBusca);
            using var comando = new MySqlCommand(sql);
            comando.Parameters.AddWithValue(nomeParametro, valorBusca);

            using var leitor = Banco.ExecutarConsulta(comando);

            if (!leitor.Read())
                return null;

            return new DadosSaidaVeiculo
            {
                IdMovimentacao = leitor.GetInt32("IdMovimentacao"),
                IdCliente = leitor.GetInt32("IdCliente"),
                NomeCliente = leitor.GetString("NomeCliente"),
                IdVeiculo = leitor.GetInt32("IdVeiculo"),
                Placa = leitor.GetString("Placa"),
                Modelo = leitor.GetString("Modelo"),
                Cor = leitor.IsDBNull(leitor.GetOrdinal("Cor"))
                    ? null
                    : leitor.GetString("Cor"),
                IdVaga = leitor.GetInt32("IdVaga"),
                NumeroVaga = leitor.GetInt32("NumeroVaga"),
                DataHoraEntrada = leitor.GetDateTime("DataHoraEntrada"),
                DataHoraSaida = leitor.IsDBNull(leitor.GetOrdinal("DataHoraSaida"))
                    ? null
                    : leitor.GetDateTime("DataHoraSaida"),
                ValorPago = leitor.IsDBNull(leitor.GetOrdinal("ValorPago"))
                    ? null
                    : leitor.GetDecimal("ValorPago")
            };
        }

        /// <summary>
        /// Encerra uma movimentação aberta. O valor deve ser calculado pela aplicação.
        /// </summary>
        public static bool RegistrarSaida(
            int idMovimentacao,
            DateTime dataHoraSaida,
            decimal valorPago)
        {
            const string sql = @"
                UPDATE movimentacoes
                SET saida = @saida,
                    valor_pago = @valorPago
                WHERE id_movimentacao = @idMovimentacao
                  AND saida IS NULL;";

            using var comando = new MySqlCommand(sql);
            comando.Parameters.AddWithValue("@saida", dataHoraSaida);
            comando.Parameters.AddWithValue("@valorPago", valorPago);
            comando.Parameters.AddWithValue("@idMovimentacao", idMovimentacao);

            return Banco.ExecutarComando(comando) > 0;
        }
    }
}
using backUrbanPark.Model;
using MySqlConnector;

namespace backUrbanPark.Repository
{
    public static class MovimentacaoRepository
    {
        /// <summary>
        /// Registra uma entrada. A saída e o valor pago permanecem nulos até o encerramento.
        /// </summary>
        public static bool RegistrarEntrada(Movimentacao movimentacao)
        {
            const string sql = @"
                INSERT INTO movimentacoes 
                    (id_veiculo, id_vaga, id_funcionario, entrada)
                VALUES
                    (@idVeiculo, @idVaga, @idFuncionario, @entrada);";

            using var comando = new MySqlCommand(sql);
            comando.Parameters.AddWithValue("@idVeiculo", movimentacao.IdVeiculo);
            comando.Parameters.AddWithValue("@idVaga", movimentacao.IdVaga);
            comando.Parameters.AddWithValue("@idFuncionario", movimentacao.IdFuncionario);
            comando.Parameters.AddWithValue("@entrada", movimentacao.Entrada);

            return Banco.ExecutarComando(comando) > 0;
        }

        /// <summary>
        /// Encerra uma movimentação aberta e grava o valor calculado pela aplicação.
        /// O gatilho do banco libera a vaga quando a saída é preenchida.
        /// </summary>
        public static bool RegistrarSaida(
            int idMovimentacao,
            DateTime saida,
            decimal valorPago)
        {
            const string sql = @"
                UPDATE movimentacoes
                SET saida = @saida,
                    valor_pago = @valorPago
                WHERE id_movimentacao = @idMovimentacao
                  AND saida IS NULL;";

            using var comando = new MySqlCommand(sql);
            comando.Parameters.AddWithValue("@saida", saida);
            comando.Parameters.AddWithValue("@valorPago", valorPago);
            comando.Parameters.AddWithValue("@idMovimentacao", idMovimentacao);

            return Banco.ExecutarComando(comando) > 0;
        }
    }
}
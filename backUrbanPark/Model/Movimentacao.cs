namespace backUrbanPark.Model
{
    /// <summary>
    /// Representa uma permanência de veículo registrada na tabela movimentacoes.
    /// </summary>
    public class Movimentacao
    {
        private int _idMovimentacao;
        private int _idVeiculo;
        private int _idVaga;
        private int _idFuncionario;
        private DateTime _entrada;
        private DateTime? _saida;
        private decimal? _valorPago;

        public int IdMovimentacao { get => _idMovimentacao; set => _idMovimentacao = value; }
        public int IdVeiculo { get => _idVeiculo; set => _idVeiculo = value; }
        public int IdVaga { get => _idVaga; set => _idVaga = value; }
        public int IdFuncionario { get => _idFuncionario; set => _idFuncionario = value; }
        public DateTime Entrada { get => _entrada; set => _entrada = value; }
        public DateTime? Saida { get => _saida; set => _saida = value; }
        public decimal? ValorPago { get => _valorPago; set => _valorPago = value; }

        public Movimentacao()
        {
        }

        public Movimentacao(
            int idVeiculo,
            int idVaga,
            int idFuncionario,
            DateTime entrada)
        {
            IdVeiculo = idVeiculo;
            IdVaga = idVaga;
            IdFuncionario = idFuncionario;
            Entrada = entrada;
        }

        public Movimentacao(
            int idMovimentacao,
            int idVeiculo,
            int idVaga,
            int idFuncionario,
            DateTime entrada,
            DateTime? saida,
            decimal? valorPago)
            : this(idVeiculo, idVaga, idFuncionario, entrada)
        {
            IdMovimentacao = idMovimentacao;
            Saida = saida;
            ValorPago = valorPago;
        }
    }
}
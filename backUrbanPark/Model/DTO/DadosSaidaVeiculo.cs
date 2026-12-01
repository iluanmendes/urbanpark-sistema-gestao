namespace backUrbanPark.Model.DTO
{
    /// <summary>
    /// Agrupa os dados necessários para localizar e apresentar a saída de um veículo.
    /// </summary>
    public class DadosSaidaVeiculo
    {
        public int IdMovimentacao { get; set; }
        public int IdCliente { get; set; }
        public string NomeCliente { get; set; } = string.Empty;
        public int IdVeiculo { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string? Cor { get; set; }
        public int IdVaga { get; set; }
        public int NumeroVaga { get; set; }
        public DateTime DataHoraEntrada { get; set; }
        public DateTime? DataHoraSaida { get; set; }
        public decimal? ValorPago { get; set; }
    }
}
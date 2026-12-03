using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backUrbanPark.Model.DTO
{
    public class Tarifa
    {
        private int _idTarifa;
        private int _horasIncluidas;
        private decimal _valorInicial;
        private decimal _valorHoraAdicional;
        private decimal _valorPernoite;
        private decimal _valorDiaria;
        private DateTime _inicioVigencia;
        private DateTime? _fimVigencia;

        public int IdTarifa { get => _idTarifa; set => _idTarifa = value; }
        public int HorasIncluidas { get => _horasIncluidas; set => _horasIncluidas = value; }
        public decimal ValorInicial { get => _valorInicial; set => _valorInicial = value; }
        public decimal ValorHoraAdicional { get => _valorHoraAdicional; set => _valorHoraAdicional = value; }
        public decimal ValorPernoite { get => _valorPernoite; set => _valorPernoite = value; }
        public decimal ValorDiaria { get => _valorDiaria; set => _valorDiaria = value; }
        public DateTime InicioVigencia { get => _inicioVigencia; set => _inicioVigencia = value; }
        public DateTime? FimVigencia { get => _fimVigencia; set => _fimVigencia = value; }

        public Tarifa()
        {
        }

        public Tarifa(
            int horasIncluidas,
            decimal valorInicial,
            decimal valorHoraAdicional,
            decimal valorPernoite,
            decimal valorDiaria)
        {
            HorasIncluidas = horasIncluidas;
            ValorInicial = valorInicial;
            ValorHoraAdicional = valorHoraAdicional;
            ValorPernoite = valorPernoite;
            ValorDiaria = valorDiaria;
        }

        public Tarifa(
            int idTarifa,
            int horasIncluidas,
            decimal valorInicial,
            decimal valorHoraAdicional,
            decimal valorPernoite,
            decimal valorDiaria,
            DateTime inicioVigencia,
            DateTime? fimVigencia)
            : this(horasIncluidas, valorInicial, valorHoraAdicional, valorPernoite, valorDiaria)
        {
            IdTarifa = idTarifa;
            InicioVigencia = inicioVigencia;
            FimVigencia = fimVigencia;
        }
    }
}

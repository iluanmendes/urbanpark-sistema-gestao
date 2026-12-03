using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backUrbanPark.Model
{
    public class Permanencia
    {
        private int _diasPermanencia;
        private int _horasPermanencia;
        private int _horasTotalPermanencia;
        private int _minutosPermanencia;

        public Permanencia(int diasPermanencia, 
            int horasPermancia, 
            int horasTotalPermanencia, 
            int minutosPermancia)
        {
            DiasPermanencia = diasPermanencia;
            HorasPermanencia = horasPermancia;
            HorasTotalPermanencia = horasTotalPermanencia;
            MinutosPermanencia = minutosPermancia;
        }

        public int DiasPermanencia { get => _diasPermanencia; set => _diasPermanencia = value; }
        public int HorasPermanencia { get => _horasPermanencia; set => _horasPermanencia = value; }
        public int HorasTotalPermanencia { get => _horasTotalPermanencia; set => _horasTotalPermanencia = value; }
        public int MinutosPermanencia { get => _minutosPermanencia; set => _minutosPermanencia = value; }
    }
}

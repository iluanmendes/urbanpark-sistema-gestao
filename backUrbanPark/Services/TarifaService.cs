using backUrbanPark.Model;
using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace backUrbanPark.Services
{
    public static class TarifaService
    {

        public static decimal calcularPagamento(int qtdDias, int qtdHoras, int qtdMinutos)
        {
            decimal valorTotal = 0;

            // Tarifa do banco de dados
            Tarifa? tarifaVigente = TarifaRepository.BuscarVigente();

            if(tarifaVigente != null)
            {
                // Calculo de diárias --- 
                if (qtdDias >= 1) {
                    valorTotal += tarifaVigente.ValorDiaria * qtdDias;                 
                }

                // Minutos adicionais
                if (qtdMinutos >= 15)
                {
                    valorTotal += tarifaVigente.ValorHoraAdicional;
                }

                // Cálculo das horas
                if (qtdHoras >= 1)
                {
                    // Valor primeira hora
                    valorTotal += tarifaVigente.ValorInicial;

                    // Valor horas adicionais
                    int horasAdicionais = qtdHoras - 1;
                    valorTotal += tarifaVigente.ValorHoraAdicional * horasAdicionais;
                }

            }

            return valorTotal;
        }


    }
}

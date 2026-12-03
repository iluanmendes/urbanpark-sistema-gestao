using backUrbanPark.Model.DTO;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace backUrbanPark.Repository
{

    public static class TarifaRepository
    {
        /// <summary>
        /// Retorna a tarifa válida no momento atual ou null se não houver tarifa vigente.
        /// </summary>
        public static Tarifa? BuscarVigente()
        {
            const string sql = @"
                SELECT
                    id_tarifa,
                    horas_incluidas,
                    valor_inicial,
                    valor_hora_adicional,
                    valor_pernoite,
                    valor_diaria,
                    inicio_vigencia,
                    fim_vigencia
                FROM tarifas
                WHERE inicio_vigencia <= CURRENT_TIMESTAMP
                  AND (fim_vigencia IS NULL OR fim_vigencia > CURRENT_TIMESTAMP)
                ORDER BY inicio_vigencia DESC
                LIMIT 1;";

            using var comando = new MySqlCommand(sql);
            using var leitor = Banco.ExecutarConsulta(comando);

            if (!leitor.Read())
                return null;

            int ordinalFimVigencia = leitor.GetOrdinal("fim_vigencia");

            return new Tarifa
            {
                IdTarifa = leitor.GetInt32("id_tarifa"),
                HorasIncluidas = leitor.GetInt32("horas_incluidas"),
                ValorInicial = leitor.GetDecimal("valor_inicial"),
                ValorHoraAdicional = leitor.GetDecimal("valor_hora_adicional"),
                ValorPernoite = leitor.GetDecimal("valor_pernoite"),
                ValorDiaria = leitor.GetDecimal("valor_diaria"),
                InicioVigencia = leitor.GetDateTime("inicio_vigencia"),
                FimVigencia = leitor.IsDBNull(ordinalFimVigencia)
                    ? null
                    : leitor.GetDateTime(ordinalFimVigencia)
            };
        }




    }
}

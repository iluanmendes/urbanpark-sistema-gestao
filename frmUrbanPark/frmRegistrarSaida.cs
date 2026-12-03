using backUrbanPark.Model;
using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
using backUrbanPark.Services;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace frmUrbanPark
{
    public partial class frmRegistrarSaida : Form
    {
        private string _numVaga;
        private int _idVaga;

        private DadosSaidaVeiculo? dadosSaida = null;
        private decimal vlrPagamento = 0;
        DateTime dataHoraSaida; 



        public frmRegistrarSaida()
        {
            InitializeComponent();
        }

        public frmRegistrarSaida(string numVaga, int idVaga) : this()
        {
            _numVaga = numVaga;
            _idVaga = idVaga;
        }

        private void btnBuscarPorPlaca_Click(object sender, EventArgs e)
        {

        }

        private void mskPlacaveiculo_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void frmRegistrarSaida_Load(object sender, EventArgs e)
        {

            dadosSaida = SaidaVeiculoRepository.BuscarMovimentacaoAbertaPorIdVaga(_idVaga);

            if (dadosSaida == null)
            {
                MessageBox.Show("Movimentação não encontrada", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            mskPlacaveiculo.Text = dadosSaida.Placa;
            txtNomeCliente.Text = dadosSaida.NomeCliente;
            txtCorModelo.Text = $"{dadosSaida.Cor}/{dadosSaida.Modelo}";
            txtNumeroVaga.Text = dadosSaida.NumeroVaga.ToString();
            txtDtHoraEntrada.Text = dadosSaida.DataHoraEntrada.ToString();

            /// 
            atualizarHorarioSaida();

            dataHoraSaida = dtInfoDtSaida.Value
                .AddHours(dtInfoHrSaida.Value.Hour)
                .AddMinutes(dtInfoHrSaida.Value.Minute)
                .AddSeconds(dtInfoHrSaida.Value.Second);

            calcularDiferencaPermanencia(dadosSaida.DataHoraEntrada, dataHoraSaida);

        }

        private void btnAtualizarDtHora_Click(object sender, EventArgs e)
        {
            atualizarHorarioSaida();
        }


        private void atualizarHorarioSaida()
        {
            dtInfoDtSaida.Value = DateTime.Now.Date;
            dtInfoHrSaida.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);
        }

        private void calcularDiferencaPermanencia(DateTime hInicio, DateTime hFim)
        {
            TimeSpan diferenca = hFim - hInicio;

            int qtdHoras = diferenca.Hours;
            int qtdMinutos = diferenca.Minutes;
            int qtdDias = diferenca.Days;

           vlrPagamento = TarifaService.calcularPagamento(qtdDias, qtdHoras, qtdMinutos);

            if (qtdDias >= 1)
            {
                lblInfoTempoPermanencia.Text =
                    $"{qtdDias.ToString()} {(qtdDias > 1 ? "dias" : "dia")}, " +
                    $"{qtdHoras:D2}:{qtdMinutos:D2}";
            }
            else
            {
                lblInfoTempoPermanencia.Text = $"{qtdHoras:D2}:{qtdMinutos:D2}";
            }

            lblValorAPagar.Text = vlrPagamento.ToString("C2");
        }

        private void lblInfoTempoPermanencia_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrarSaida_Click(object sender, EventArgs e)
        {
            if(dadosSaida == null)
            {
                MessageBox.Show("Movimentação não encontrada!",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );

                return;
            }

            bool sucesso = SaidaVeiculoRepository.RegistrarSaida(
                dadosSaida.IdMovimentacao, 
                dataHoraSaida, 
                vlrPagamento
            );

            if (sucesso) {
               
                MessageBox.Show("Movimentação registrada com sucesso",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                this.DialogResult = DialogResult.OK;                
            }

        }
    }
}

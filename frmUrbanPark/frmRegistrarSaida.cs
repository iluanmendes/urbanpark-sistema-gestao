using backUrbanPark.Model.DTO;
using backUrbanPark.Repository;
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

            DadosSaidaVeiculo? dadosSaida = SaidaVeiculoRepository.BuscarMovimentacaoAbertaPorIdVaga(_idVaga);

            if(dadosSaida == null)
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
            dtInfoDtSaida.Value = DateTime.Now.Date;
            dtInfoHrSaida.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);


        }
    }
}

using backUrbanPark.Model;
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
    public partial class frmRegistrarEntrada
    {
        private string _numVaga;
        private int _idVaga;

        private DadosEntradaVeiculo? dadosVeiculo = null;


        public frmRegistrarEntrada()
        {
            InitializeComponent();
        }

        public frmRegistrarEntrada(string numVaga, int idVaga) : this()
        {
            _numVaga = numVaga;
            _idVaga = idVaga;
        }


        private void frmRegistrarEntrada_Load(object sender, EventArgs e)
        {
            txtVagaSelecionada.Text = _numVaga;
            txtVagaSelecionada.Enabled = false;

            dtInfoDtEntrada.Value = DateTime.Now.Date;
            dtInfoHrEntrada.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);

            dtInfoHrEntrada.Enabled = false;
            dtInfoDtEntrada.Enabled = false;

        }

        private void btnBuscarPorPlaca_Click(object sender, EventArgs e)
        {
            dadosVeiculo = new DadosEntradaVeiculo();

            dadosVeiculo = EntradaRepository.BuscarDadosPorPlaca(mskPlacaveiculo.Text);

            if (dadosVeiculo == null)
            {

                MessageBox.Show("Veiculo não encontrado",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );

                btnRegistrarEntrada.Enabled = false;
                txtNomeCliente.Clear();
                txtCorModelo.Clear();

                return;
            }

            btnRegistrarEntrada.Enabled = true;
            txtNomeCliente.Text = dadosVeiculo.NomeCliente;
            txtCorModelo.Text = $"{dadosVeiculo.Cor}/{dadosVeiculo.Modelo}";

        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            /* Criar um objeto de movimentação
             * Data/Hora - OK
             * id_vaga - OK
             * id_veiculo - OK
             * id_funcionario - OK
             */

            if (dadosVeiculo == null)
            {
                MessageBox.Show("Não foi possível encontrar o veículo");
                return;
            }

            DateTime dataHoraEntrada = dtInfoDtEntrada.Value.Date
                .AddHours(dtInfoHrEntrada.Value.Hour)
                .AddMinutes(dtInfoHrEntrada .Value.Minute)
                .AddSeconds(dtInfoHrEntrada.Value .Second);            

            int idVeiculo = dadosVeiculo.IdVeiculo;
            int idVaga = this._idVaga;
            int idFuncionario = 3;

            Movimentacao novaMovimentacao = new Movimentacao(
                idVeiculo,
                idVaga,
                idFuncionario,
                dataHoraEntrada
            );

            if (MovimentacaoRepository.RegistrarEntrada(novaMovimentacao))
            {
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

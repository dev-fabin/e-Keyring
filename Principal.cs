using e_Keyring.DAL;
using e_Keyring.DAL.Modelo;
using e_Keyring.Negocio;
using PasswordGenerator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace e_Keyring
{
    public partial class Principal : Form
    {
        public enum EnumAcao
        {
            eIncluir = 1,
            eConsultar = 2,
            eAlterar = 3,
            eExcluir = 4
        }

        public NegocioBase NegocioBase = new NegocioBase();
        public NegocioKey NegocioKey = new NegocioKey();
        public EnumAcao Acao { get; set; }
        public Principal()
        {
            InitializeComponent();
        }

        private void TrocarTela(bool cadastro)
        {
            panelCadastro.Visible = cadastro;
            panelPesquisa.Visible = !cadastro;
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            var sKey = new Key
            {
                Id = Acao == EnumAcao.eIncluir ? 0 : Convert.ToInt32(txtID.Text),
                Name = txtName.Text,
                Password = txtPass.Text
            };

            if (Acao == EnumAcao.eIncluir)
            {
                NegocioKey.Inserir(sKey);

            }
            else if (Acao == EnumAcao.eAlterar)
            {
                NegocioKey.Alterar(sKey);
            }

            AlimentarGrid();
            TrocarTela(false);
            LimparTela();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            TrocarTela(false);
            LimparTela();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            gridKeys.Columns["consultar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridKeys.Columns["alterar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridKeys.Columns["excluir"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;


            this.gridKeys.DefaultCellStyle.Font = new Font("Tahoma", 10);
            this.gridKeys.DefaultCellStyle.ForeColor = Color.Black;
            this.gridKeys.DefaultCellStyle.BackColor = Color.White;
            this.gridKeys.DefaultCellStyle.SelectionForeColor = Color.Black;
            this.gridKeys.DefaultCellStyle.SelectionBackColor = Color.White;

            gridKeys.ReadOnly = true;

            TrocarTela(false);
            NegocioBase.CarregarBancoDados();
            AlimentarGrid();
        }

        private void AlimentarGrid() => gridKeys.DataSource = NegocioKey.AlimentarGrid();
        private void btnIncluir_Click(object sender, EventArgs e)
        {
            TrocarTela(true);
            Acao = EnumAcao.eIncluir;
            txtID.Visible = false;
            lblCodigo.Visible = false;
        }

        private void gridKeys_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            var sLinha = (Key)gridKeys.Rows[e.RowIndex].DataBoundItem;

            if (gridKeys.Columns[e.ColumnIndex].Name == "alterar")
            {
                Acao = EnumAcao.eAlterar;
                ReceberDados(sLinha);
                TrocarTela(true);
            }
            else if (gridKeys.Columns[e.ColumnIndex].Name == "excluir")
            {
                Acao = EnumAcao.eExcluir;
                ReceberDados(sLinha);
            }
            else if (gridKeys.Columns[e.ColumnIndex].Name == "consultar")
            {
                Acao = EnumAcao.eConsultar;
                ReceberDados(sLinha);
                TrocarTela(true);
            }
        }

        private void ReceberDados(Key key)
        {
            if (Acao != EnumAcao.eExcluir)
            {
                txtID.Text = key.Id.ToString();
                txtName.Text = key.Name;
                txtPass.Text = key.Password;

                txtName.ReadOnly = Acao == EnumAcao.eConsultar;
                txtPass.ReadOnly = Acao == EnumAcao.eConsultar;

            }
            else
            {
                DialogResult result = MessageBox.Show("Você realmente deseja excluir essa chave?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // Verifica a resposta do usuário
                if (result == DialogResult.Yes)
                {
                    NegocioKey.Excluir(key);
                    TrocarTela(false);
                    AlimentarGrid();
                    LimparTela();
                }
                else if (result == DialogResult.No)
                {
                    TrocarTela(false);
                }
            }

        }

        private void gridKeys_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            gridKeys.Rows[e.RowIndex].Cells["consultar"].ToolTipText = "Clique aqui para consultar.";
            gridKeys.Rows[e.RowIndex].Cells["alterar"].ToolTipText = "Clique aqui para editar.";
            gridKeys.Rows[e.RowIndex].Cells["excluir"].ToolTipText = "Clique aqui para excluir.";
        }

        private void LimparTela()
        {
            txtID.Text = "";
            txtName.Text = "";
            txtPass.Text = "";

            txtName.ReadOnly = false;
            txtPass.ReadOnly = false;

            txtID.Visible = true;
            lblCodigo.Visible = true;

            textBox1.Text = "";
        }

        private void btnGerarSenha_Click(object sender, EventArgs e)
        {
            var sPass = new Password(chkLower.Checked, chkUpper.Checked, chkNumeros.Checked, chkEspecial.Checked, Convert.ToInt32(txtQtd.Value));

            txtPass.Text = sPass.Next();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            CurrencyManager currencyManager = (CurrencyManager)BindingContext[gridKeys.DataSource];
            currencyManager.SuspendBinding();

            var sTexto = ((TextBox)sender).Text.ToLower();

            foreach (DataGridViewRow row in gridKeys.Rows)
            {
                if (sTexto == "")
                {
                    row.Visible = true;
                }
                else if (((Key)row.DataBoundItem) != null && ((Key)row.DataBoundItem).Name.ToString().ToLower().IndexOf(sTexto) > -1)
                {
                    row.Visible = true;
                }
                else
                {
                    row.Visible = false;
                }
            }

            currencyManager.ResumeBinding();
        }
    }
}

using Centro.Dal;
using Centro.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Centro.Views
{
    public partial class Frm_Formando : Form
    {
        private readonly FormandoDal _formando = new FormandoDal();
        public Formando Formando { get; private set; }
        public Frm_Formando()
        {
            InitializeComponent();
            Carregar();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Limpar()
        {
            txtEmail.Clear();
            txtNome.Clear();
            cbtxtDocumento.Text = "";
        }
        private void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                LabelInfo("Nome");
                return;

            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                LabelInfo("Email e deve ser único");
                return;

            }
            if (string.IsNullOrWhiteSpace(cbtxtDocumento.Text))
            {
                LabelInfo("Documento");
                return;
            }


             Formando form = new Formando(txtNome.Text, txtEmail.Text, cbtxtDocumento.Text);


                MessageBox.Show(FormandoDal.Inserir(form));
                LimparCampos();
            }
        

        private void LimparCampos()
        {
            txtEmail.Text = "";
            txtNome.Text = "";
            cbtxtDocumento.Text = "";
        }

        private void LabelInfo(string text)
        {
            LbInfo.Text = $"O Campo {text} é obrigatório!";
            LbInfo.ForeColor = Color.Red;
            LbInfo.Visible = true;
            return;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                btneliminar.Enabled = true;
            }
            int idFormando = int.Parse(dataGridView1.CurrentRow.Cells[0].Value.ToString());
            int idPessoa = int.Parse(dataGridView1.CurrentRow.Cells[1].Value.ToString());
            string nome = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            string email = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            string documento = dataGridView1.CurrentRow.Cells[4].Value.ToString();


            Formando = new Formando(idFormando, idPessoa, nome, email, documento);

            LbInfo1.Text = idFormando + "";

        }

        private void Carregar()
        {
            dataGridView1.DataSource = FormandoDal.TodosFormandos();
            dataGridView1.ReadOnly = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um formando para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.IsNewRow || linha.Cells[0].Value == null)
                {
                    MessageBox.Show("Selecione um formando válido.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar este formando?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idFormando = Convert.ToInt32(linha.Cells[0].Value);
                    int idPessoa = Convert.ToInt32(linha.Cells[1].Value);

                    bool resultado = FormandoDal.Eliminar(idFormando, idPessoa);

                    if (resultado)
                    {
                        MessageBox.Show("Formando eliminado com sucesso!");
                        LimparCampos();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao eliminar Formando.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }
    }
}


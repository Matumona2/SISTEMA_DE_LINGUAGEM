using Centro.Dal;
using Centro.Modelo;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Centro.Views
{
    public partial class Frm_Formador : Form
    {
        private Formador formadorSelecionado;

        public Frm_Formador()
        {
            InitializeComponent();
            Carregar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text)) { LabelInfo("Nome"); return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { LabelInfo("Email e deve ser único"); return; }
            if (string.IsNullOrWhiteSpace(cbTxtHabilitacao.Text)) { LabelInfo("Habilitação"); return; }
            if (string.IsNullOrWhiteSpace(cbAreaCompetencia.Text)) { LabelInfo("Competencia"); return; }

            try
            {
                if (formadorSelecionado != null)
                {

                    Formador formadorActualizado = new Formador(
                        txtNome.Text,
                        txtEmail.Text,
                        cbTxtHabilitacao.Text,
                        cbAreaCompetencia.Text
                    );

                    bool resultado = FormadorDal.Actualizar(formadorActualizado);

                    if (resultado)
                    {
                        MessageBox.Show("Formador actualizado com sucesso!");
                        formadorSelecionado = null;
                        LimparCampos();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Formador.");
                    }
                }
                else
                {
                    // INSERIR
                    Formador novoFormador = new Formador(txtNome.Text, txtEmail.Text, cbTxtHabilitacao.Text, cbAreaCompetencia.Text);

                    MessageBox.Show(FormadorDal.Inserir(novoFormador));
                    LimparCampos();
                    Carregar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um formador para actualizar.");
                return;
            }

            DataGridViewRow linha = dataGridView1.SelectedRows[0];

            if (linha.Cells[0].Value == null || linha.IsNewRow)
            {
                MessageBox.Show("Selecione um formador válido.");
                return;
            }

            int idFormador = int.Parse(linha.Cells[0].Value.ToString());
            int idPessoa = int.Parse(linha.Cells[1].Value.ToString());
            string nome = linha.Cells[2].Value?.ToString() ?? "";
            string email = linha.Cells[3].Value?.ToString() ?? "";
            string habilitacao = linha.Cells[4].Value?.ToString() ?? "";
            string areaCompetencia = linha.Cells[5].Value?.ToString() ?? "";

            formadorSelecionado = new Formador(idFormador, idPessoa, nome, email, habilitacao, areaCompetencia);

            txtNome.Text = nome;
            txtEmail.Text = email;
            cbTxtHabilitacao.Text = habilitacao;
            cbAreaCompetencia.Text = areaCompetencia;

            LbInfo1.Text = idFormador + "";
        }

        private void LimparCampos()
        {
            txtEmail.Text = "";
            txtNome.Text = "";
            cbTxtHabilitacao.Text = "";
            cbAreaCompetencia.Text = "";
        }

        private void LabelInfo(string text)
        {
            LbInfo.Text = $"O Campo {text} é obrigatório!";
            LbInfo.ForeColor = Color.Red;
            LbInfo.Visible = true;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
            formadorSelecionado = null;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                btnEliminar.Enabled = true;
            }
        }

        private void Carregar()
        {
            dataGridView1.DataSource = FormadorDal.TodosFormadores();
            dataGridView1.ReadOnly = true;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um formador para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells[0].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione um formador válido.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar este formador?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idFormador = int.Parse(linha.Cells[0].Value.ToString());
                    int idPessoa = int.Parse(linha.Cells[1].Value.ToString());

                    bool resultado = FormadorDal.Eliminar(idFormador, idPessoa);

                    if (resultado)
                    {
                        MessageBox.Show("Formador eliminado com sucesso!");
                        formadorSelecionado = null;
                        LimparCampos();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao eliminar Formador.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um formador para actualizar.");
                return;
            }

            DataGridViewRow linha = dataGridView1.SelectedRows[0];

            if (linha.IsNewRow || linha.Cells[0].Value == null)
            {
                MessageBox.Show("Selecione um formador válido.");
                return;
            }

            int idFormador = Convert.ToInt32(linha.Cells[0].Value);
            int idPessoa = Convert.ToInt32(linha.Cells[1].Value);
            string nome = linha.Cells[2].Value?.ToString() ?? "";
            string email = linha.Cells[3].Value?.ToString() ?? "";
            string habilitacao = linha.Cells[4].Value?.ToString() ?? "";
            string areaCompetencia = linha.Cells[5].Value?.ToString() ?? "";


            formadorSelecionado = new Formador(idFormador, idPessoa, nome, email, habilitacao, areaCompetencia);

            txtNome.Text = nome;
            txtEmail.Text = email;
            cbTxtHabilitacao.Text = habilitacao;
            cbAreaCompetencia.Text = areaCompetencia;

            LbInfo1.Text = idFormador + "";
        }
    }
}


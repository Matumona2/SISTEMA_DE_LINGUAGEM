using Centro.Dal;
using Centro.Modelo;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Centro.Views
{
    public partial class Frm_Inscricao : Form
    {
        private Inscricao InscricaoParaEditar = null;

        public Frm_Inscricao()
        {
            InitializeComponent();

            CarregarComboFormandos();
            CarregarComboCursos();
        }

        private void CarregarComboFormandos()
        {
            var dt = FormandoDal.TodosFormandos();
            cbFormando.DataSource = dt;
            cbFormando.DisplayMember = "nome";
            cbFormando.ValueMember = "id_pessoa"; 
            cbFormando.SelectedIndex = -1;
        }

        private void CarregarComboCursos()
        {
            var dt = CursoDal.TodosCursos();
            cbCurso.DataSource = dt;
            cbCurso.DisplayMember = "nome";
            cbCurso.ValueMember = "id_curso";
            cbCurso.SelectedIndex = -1;
        }

        private void LimparTela()
        {
            cbFormando.SelectedIndex = -1;
            cbCurso.SelectedIndex = -1;
            cbEstado.SelectedIndex = -1;
            dtpDataInscricao.Value = DateTime.Now;
        }

        private void LabelInfo(string text)
        {
            lbInf.Text = $"O Campo {text} é obrigatório!";
            lbInf.ForeColor = Color.Red;
            lbInf.Visible = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbFormando.SelectedIndex == -1) { LabelInfo("Formando"); return; }
            if (cbCurso.SelectedIndex == -1) { LabelInfo("Curso"); return; }
            if (cbEstado.SelectedIndex == -1) { LabelInfo("Estado"); return; }

            try
            {
                if (InscricaoParaEditar != null)
                {
                    
                    Inscricao inscricao = new Inscricao(
                        InscricaoParaEditar.Id_inscricao,
                        Convert.ToInt32(cbFormando.SelectedValue),
                        Convert.ToInt32(cbCurso.SelectedValue),
                        cbEstado.Text,
                        dtpDataInscricao.Value
                    );

                    bool resultado = InscricaoDal.Actualizar(inscricao);

                    if (resultado)
                    {
                        MessageBox.Show("Inscrição actualizada com sucesso!");
                        InscricaoParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Inscrição.");
                    }
                }
                else
                {
                    // INSERIR
                    Inscricao novaInscricao = new Inscricao(
                        0,
                        Convert.ToInt32(cbFormando.SelectedValue),
                        Convert.ToInt32(cbCurso.SelectedValue),
                        cbEstado.Text,
                        dtpDataInscricao.Value
                    );

                    string resultado = InscricaoDal.Inserir(novaInscricao);

                    MessageBox.Show(resultado);
                    LimparTela();
                    Carregar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Carregar()
        {
            dataGridView1.DataSource = InscricaoDal.TodasInscricoes();
            dataGridView1.ReadOnly = true;
        }

        private void Frm_Inscricao_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparTela();
            InscricaoParaEditar = null;
        }

        private void btnLimpar_Click_1(object sender, EventArgs e)
        {
            LimparTela();
        }

        private void btnSair_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
           try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione uma inscrição para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["ID"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione uma inscrição válida.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar esta inscrição?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idInscricao = Convert.ToInt32(linha.Cells["ID"].Value);

                    bool resultado = InscricaoDal.Eliminar(idInscricao);

                    if (resultado)
                    {
                        MessageBox.Show("Inscrição eliminada com sucesso!");
                        InscricaoParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Inscrição não encontrada.");
                    }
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
                MessageBox.Show("Selecione uma inscrição para actualizar.");
                return;
            }

            DataGridViewRow linha = dataGridView1.SelectedRows[0];

            if (linha.Cells["ID"].Value == null || linha.IsNewRow)
            {
                MessageBox.Show("Selecione uma inscrição válida.");
                return;
            }

            int idInscricao = Convert.ToInt32(linha.Cells["ID"].Value);
            string estado = linha.Cells["Estado"].Value?.ToString() ?? "";
            DateTime dataInsc = Convert.ToDateTime(linha.Cells["DataInscricao"].Value);
            string nomeFormando = linha.Cells["Formando"].Value?.ToString() ?? "";
            string nomeCurso = linha.Cells["Curso"].Value?.ToString() ?? "";

            InscricaoParaEditar = new Inscricao(idInscricao, 0, 0, estado, dataInsc);

            cbFormando.Text = nomeFormando;
            cbCurso.Text = nomeCurso;
            cbEstado.Text = estado;
            dtpDataInscricao.Value = dataInsc;
        }
    }
    }
 

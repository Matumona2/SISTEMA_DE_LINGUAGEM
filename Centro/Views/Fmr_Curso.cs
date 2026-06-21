using Centro.Dal;
using Centro.Modelo;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Centro.Views
{
    public partial class Fmr_Curso : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Curso CursoParaEditar { get; set; }

        public Fmr_Curso()
        {
            InitializeComponent();
            Carregar();

        
            txtDuracao.Enabled = false;
            txtCargaHoraria.Enabled = false;

            cbtxtNome.SelectedIndexChanged += cbtxtNome_SelectedIndexChanged;
        }


        private void cbtxtNome_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbtxtNome.Text)
            {
                case "Mecanica":
                    txtDuracao.Text = "12";
                    txtCargaHoraria.Text = "600";
                    break;
                case "Eng. Hidraulica": 
                    txtDuracao.Text = "12";
                    txtCargaHoraria.Text = "600";
                    break;
                case "Contabilidade":
                    txtDuracao.Text = "9";
                    txtCargaHoraria.Text = "450";
                    break;
                case "Electricidade": 
                    txtDuracao.Text = "12";
                    txtCargaHoraria.Text = "600";
                    break;
                default:
                    txtDuracao.Text = string.Empty;
                    txtCargaHoraria.Text = string.Empty;
                    break;
            }
        }

        private void Fmr_Curso_Load(object sender, EventArgs e)
        {
            if (CursoParaEditar != null)
            {
                cbtxtNome.Text = CursoParaEditar.Nome;
                txtDuracao.Text = CursoParaEditar.Duracao.ToString();
                txtCargaHoraria.Text = CursoParaEditar.Carga_horaria.ToString();
                cbModalidade.Text = CursoParaEditar.Modalidade;
            }
        }

        private void Carregar()
        {
            dataGridView1.DataSource = CursoDal.TodosCursos();
            dataGridView1.ReadOnly = true;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Limpar()
        {
            cbtxtNome.Text = "";
            cbModalidade.Text = "";
            txtCargaHoraria.Text = string.Empty;
            txtDuracao.Text = string.Empty;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            Limpar();
            CursoParaEditar = null;
        }

        private void LabelInfo(string text)
        {
            lbInf.Text = $"O Campo {text} é obrigatório!";
            lbInf.ForeColor = Color.Red;
            lbInf.Visible = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbtxtNome.Text)) { LabelInfo("Nome"); return; }
            if (string.IsNullOrWhiteSpace(txtDuracao.Text)) { LabelInfo("Duracao"); return; }
            if (string.IsNullOrWhiteSpace(txtCargaHoraria.Text)) { LabelInfo("Carga_Horaria"); return; }
            if (string.IsNullOrWhiteSpace(cbModalidade.Text)) { LabelInfo("Modalidade"); return; }

            try
            {
                if (CursoParaEditar != null)
                {
                    Curso curso = new Curso()
                    {
                        Id_curso = CursoParaEditar.Id_curso,
                        Carga_horaria = int.Parse(txtCargaHoraria.Text),
                        Nome = cbtxtNome.Text,
                        Duracao = int.Parse(txtDuracao.Text),
                        Modalidade = cbModalidade.Text
                    };

                    bool resultado = CursoDal.Actualizar(curso);

                    if (resultado)
                    {
                        MessageBox.Show("Curso actualizado com sucesso!");
                        CursoParaEditar = null;
                        Limpar();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Curso.");
                    }
                }
                else
                {
                    Curso novoCurso = new Curso()
                    {
                        Carga_horaria = int.Parse(txtCargaHoraria.Text),
                        Nome = cbtxtNome.Text,
                        Duracao = int.Parse(txtDuracao.Text),
                        Modalidade = cbModalidade.Text
                    };

                    bool resultado = CursoDal.Inserir(novoCurso);

                    if (resultado)
                    {
                        MessageBox.Show("Curso cadastrado com sucesso!");
                        Limpar();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao cadastrar Curso.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um curso para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells[0].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione um curso válido.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar este curso?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idCurso = int.Parse(linha.Cells[0].Value.ToString());

                    bool resultado = CursoDal.Eliminar(idCurso);

                    if (resultado)
                    {
                        MessageBox.Show("Curso eliminado com sucesso!");
                        CursoParaEditar = null;
                        Limpar();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao eliminar Curso.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0 || dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
                return;

            int idCurso = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            string nome = dataGridView1.CurrentRow.Cells[1].Value?.ToString() ?? "";
            string duracao = dataGridView1.CurrentRow.Cells[2].Value?.ToString() ?? "";
            string cargaHoraria = dataGridView1.CurrentRow.Cells[3].Value?.ToString() ?? "";
            string modalidade = dataGridView1.CurrentRow.Cells[4].Value?.ToString() ?? "";

            CursoParaEditar = new Curso()
            {
                Id_curso = idCurso,
                Nome = nome,
                Duracao = int.Parse(duracao),
                Carga_horaria = int.Parse(cargaHoraria),
                Modalidade = modalidade
            };

            cbtxtNome.Text = nome;
            txtDuracao.Text = duracao;
            txtCargaHoraria.Text = cargaHoraria;
            cbModalidade.Text = modalidade;
        }

        private void Fmr_Curso_Load_1(object sender, EventArgs e)
        {

        }
    }
}
using Centro.Dal;
using Centro.Modelo;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Centro.Views
{
    public partial class Frm_modulo : Form
    {
        private Modulo ModuloParaEditar = null;

        public Frm_modulo()
        {
            InitializeComponent();

            txtCargaHoraria.Enabled = false;

            cbtxtNome.SelectedIndexChanged += cbtxtNome_SelectedIndexChanged;

            CarregarComboCursos();
        }


        private void CarregarComboCursos()
        {
            var dt = CursoDal.TodosCursos();
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "nome";
            comboBox1.ValueMember = "id_curso";
            comboBox1.SelectedIndex = -1;
        }

        private void cbtxtNome_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbtxtNome.Text)
            {
                case "Introdução SQL":
                    txtCargaHoraria.Text = "60";
                    break;
                case "Modelação Relacional":
                    txtCargaHoraria.Text = "80";
                    break;
                case "Algoritimo":
                    txtCargaHoraria.Text = "50";
                    break;
                case "Linguagem":
                    txtCargaHoraria.Text = "100";
                    break;
                case "Comercio":
                    txtCargaHoraria.Text = "40";
                    break;
                default:
                    txtCargaHoraria.Text = string.Empty;
                    break;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Carregar()
        {
            DataTable dt = ModuloDal.TodosModulos();
            dataGridView1.DataSource = dt;
        }

        private void LimparTela()
        {
            cbtxtNome.SelectedIndexChanged -= cbtxtNome_SelectedIndexChanged;
            cbtxtNome.Text = string.Empty;
            cbtxtNome.SelectedIndexChanged += cbtxtNome_SelectedIndexChanged;

            txtCargaHoraria.Text = string.Empty;
            cbtxtNome.Enabled = true;
            comboBox1.SelectedIndex = -1;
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
            if (string.IsNullOrWhiteSpace(txtCargaHoraria.Text)) { LabelInfo("Carga_Horaria"); return; }
            if (comboBox1.SelectedIndex == -1) { LabelInfo("Curso"); return; }

            try
            {
                if (ModuloParaEditar != null)
                {
                    Modulo modulo = new Modulo()
                    {
                        Id_modulo = ModuloParaEditar.Id_modulo,
                        Id_curso = Convert.ToInt32(comboBox1.SelectedValue),
                        Nome = cbtxtNome.Text,
                        Carga_horaria = int.Parse(txtCargaHoraria.Text)
                    };

                    bool resultado = ModuloDal.Actualizar(modulo);

                    if (resultado)
                    {
                        MessageBox.Show("Módulo actualizado com sucesso!");
                        ModuloParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Módulo.");
                    }
                }
                else
                {
                    Modulo novoModulo = new Modulo()
                    {
                        Id_curso = Convert.ToInt32(comboBox1.SelectedValue),
                        Nome = cbtxtNome.Text,
                        Carga_horaria = int.Parse(txtCargaHoraria.Text)
                    };

                    bool resultado = ModuloDal.Inserir(novoModulo);

                    if (resultado)
                    {
                        MessageBox.Show("Módulo inserido com sucesso!");
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao inserir Módulo.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Frm_modulo_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow linha = dataGridView1.Rows[e.RowIndex];

            int id_modulo = Convert.ToInt32(linha.Cells["ID"].Value);
            string nome = linha.Cells["Nome"].Value.ToString();
            int carga_horaria = Convert.ToInt32(linha.Cells["Carga_horaria"].Value);

            ModuloParaEditar = new Modulo(id_modulo, 0, nome, carga_horaria);

            // Desliga temporariamente o evento para que preencher o nome
            // não acione a limpeza automática da carga horária
            cbtxtNome.SelectedIndexChanged -= cbtxtNome_SelectedIndexChanged;
            cbtxtNome.Text = nome;
            cbtxtNome.SelectedIndexChanged += cbtxtNome_SelectedIndexChanged;

            txtCargaHoraria.Text = carga_horaria.ToString();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um módulo para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["ID"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione um módulo válido.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar este módulo?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idModulo = Convert.ToInt32(linha.Cells["ID"].Value);

                    bool resultado = ModuloDal.Eliminar(idModulo);

                    if (resultado)
                    {
                        MessageBox.Show("Módulo eliminado com sucesso!");
                        ModuloParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Módulo não encontrado.");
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
                MessageBox.Show("Selecione um módulo para actualizar.");
                return;
            }

            DataGridViewRow linha = dataGridView1.SelectedRows[0];

            if (linha.Cells["ID"].Value == null || linha.IsNewRow)
            {
                MessageBox.Show("Selecione um módulo válido.");
                return;
            }

            int idModulo = Convert.ToInt32(linha.Cells["ID"].Value);
            string nome = linha.Cells["Nome"].Value?.ToString() ?? "";
            int cargaHoraria = Convert.ToInt32(linha.Cells["Carga_horaria"].Value);
            int idCurso = Convert.ToInt32(linha.Cells["Id_curso"].Value);

            ModuloParaEditar = new Modulo(idModulo, 0, nome, cargaHoraria);

            // Desliga temporariamente o evento para que preencher o nome
            // não acione a limpeza automática da carga horária
            cbtxtNome.SelectedIndexChanged -= cbtxtNome_SelectedIndexChanged;
            cbtxtNome.Text = nome;
            cbtxtNome.SelectedIndexChanged += cbtxtNome_SelectedIndexChanged;

            txtCargaHoraria.Text = cargaHoraria.ToString();
            comboBox1.SelectedValue = idCurso;
        }
    }
}
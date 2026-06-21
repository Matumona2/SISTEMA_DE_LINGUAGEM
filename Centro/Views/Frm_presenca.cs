using Centro.Dal;
using Centro.Modelo;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Centro.Views
{
    public partial class Frm_Presenca : Form
    {
        private Presenca PresencaParaEditar = null;

        public Frm_Presenca()
        {
            InitializeComponent();

            CarregarComboInscricoes();
            CarregarComboModulos();
            CarregarComboPresente();
        }

        private void CarregarComboInscricoes()
        {
            var dt = InscricaoDal.TodasInscricoes();
            cbInscricao.DataSource = dt;
            cbInscricao.DisplayMember = "Formando";
            cbInscricao.ValueMember = "ID";   
            cbInscricao.SelectedIndex = -1;
        }

        private void CarregarComboModulos()
        {
            var dt = ModuloDal.TodosModulos();
            cbModulo.DataSource = dt;
            cbModulo.DisplayMember = "Modulo";  
            cbModulo.ValueMember = "ID";
            cbModulo.SelectedIndex = -1;

          
        }

        private void CarregarComboPresente()
        {
            cbPresente.Items.Clear();
            cbPresente.Items.Add("Sim");
            cbPresente.Items.Add("Não");
            cbPresente.SelectedIndex = -1;
        }

        private void LimparTela()
        {
            cbInscricao.SelectedIndex = -1;
            cbModulo.SelectedIndex = -1;
            cbPresente.SelectedIndex = -1;
            DataPresenca.Value = DateTime.Now;
        }

        private void LabelInfo(string text)
        {
            lbInf.Text = $"O Campo {text} é obrigatório!";
            lbInf.ForeColor = Color.Red;
            lbInf.Visible = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbInscricao.SelectedIndex == -1) { LabelInfo("Inscrição"); return; }
            if (cbModulo.SelectedIndex == -1) { LabelInfo("Módulo"); return; }
            if (cbPresente.SelectedIndex == -1) { LabelInfo("Presente"); return; }

            try
            {
                if (PresencaParaEditar != null)
                {
                    Presenca presenca = new Presenca(
                        PresencaParaEditar.Id_presenca,
                        Convert.ToInt32(cbInscricao.SelectedValue),
                        Convert.ToInt32(cbModulo.SelectedValue),
                        0,
                         DataPresenca.Value,
                        cbPresente.Text
                    );

                    bool resultado = PresencaDal.Actualizar(presenca);

                    if (resultado)
                    {
                        MessageBox.Show("Presença actualizada com sucesso!");
                        PresencaParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Presença.");
                    }
                }
                else
                {
                    // INSERIR
                    Presenca novaPresenca = new Presenca(
                        0,
                        Convert.ToInt32(cbInscricao.SelectedValue),
                        Convert.ToInt32(cbModulo.SelectedValue),
                        0,
                         DataPresenca.Value,
                        cbPresente.Text
                    );

                    string resultado = PresencaDal.Inserir(novaPresenca);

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
            dataGridView1.DataSource = PresencaDal.TodasPresencas();
            dataGridView1.ReadOnly = true;
        }

        private void Frm_Presenca_Load(object sender, EventArgs e)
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
            PresencaParaEditar = null;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione uma presença para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["id_presenca"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione uma presença válida.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar esta presença?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idPresenca = Convert.ToInt32(linha.Cells["id_presenca"].Value);

                    bool resultado = PresencaDal.Eliminar(idPresenca);

                    if (resultado)
                    {
                        MessageBox.Show("Presença eliminada com sucesso!");
                        PresencaParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Presença não encontrada.");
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
                MessageBox.Show("Selecione uma presença para actualizar.");
                return;
            }

            DataGridViewRow linha = dataGridView1.SelectedRows[0];

            if (linha.Cells["id_presenca"].Value == null || linha.IsNewRow)
            {
                MessageBox.Show("Selecione uma presença válida.");
                return;
            }

            int idPresenca = Convert.ToInt32(linha.Cells["id_presenca"].Value);
            int idInscricao = Convert.ToInt32(linha.Cells["id_inscricao"].Value);
            int idModulo = Convert.ToInt32(linha.Cells["id_modulo"].Value);
            DateTime dataSessao = Convert.ToDateTime(linha.Cells["data_sessao"].Value);
            string presente = linha.Cells["presente"].Value?.ToString() ?? "";
            string nomeFormando = linha.Cells["formando"].Value?.ToString() ?? "";
            string nomeModulo = linha.Cells["modulo"].Value?.ToString() ?? "";

            PresencaParaEditar = new Presenca(idPresenca, idInscricao, idModulo, 0, dataSessao, presente);

            cbInscricao.Text = nomeFormando;
            cbModulo.Text = nomeModulo;
            cbPresente.Text = presente;
            DataPresenca.Value = dataSessao;
        }

        private void btnLimpar_Click_1(object sender, EventArgs e)
        {
            LimparTela();
        }

        private void btnSair_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
       
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione uma presença para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["id_presenca"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione uma presença válida.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar esta presença?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idPresenca = Convert.ToInt32(linha.Cells["id_presenca"].Value);

                    bool resultado = PresencaDal.Eliminar(idPresenca);

                    if (resultado)
                    {
                        MessageBox.Show("Presença eliminada com sucesso!");
                        PresencaParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Presença não encontrada.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
        
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma presença para actualizar.");
                return;
            }

            DataGridViewRow linha = dataGridView1.SelectedRows[0];

            if (linha.Cells["id_presenca"].Value == null || linha.IsNewRow)
            {
                MessageBox.Show("Selecione uma presença válida.");
                return;
            }

            int idPresenca = Convert.ToInt32(linha.Cells["id_presenca"].Value);
            int idInscricao = Convert.ToInt32(linha.Cells["id_inscricao"].Value);
            int idModulo = Convert.ToInt32(linha.Cells["id_modulo"].Value);
            DateTime dataSessao = Convert.ToDateTime(linha.Cells["data_sessao"].Value);
            string presente = linha.Cells["presente"].Value?.ToString() ?? "";
            string nomeFormando = linha.Cells["formando"].Value?.ToString() ?? "";
            string nomeModulo = linha.Cells["modulo"].Value?.ToString() ?? "";

            PresencaParaEditar = new Presenca(idPresenca, idInscricao, idModulo, 0, dataSessao, presente);

            cbInscricao.Text = nomeFormando;
            cbModulo.Text = nomeModulo;
            cbPresente.Text = presente;
            DataPresenca.Value = dataSessao;
        }
    }
    }
 

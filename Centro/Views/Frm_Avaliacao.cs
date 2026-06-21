using Centro.Dal;
using Centro.Modelo;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Centro.Views
{
    public partial class Frm_Avaliacao : Form
    {
        private Avaliacao AvaliacaoParaEditar = null;

        public Frm_Avaliacao()
        {
            InitializeComponent();

            CarregarComboInscricoes();
            CarregarComboModulos();

            Carregar();
        }

        private void CarregarComboInscricoes()
        {
            var dt = InscricaoDal.TodasInscricoes();
            cbInscricao.DataSource = dt;
            cbInscricao.DisplayMember = "ID"; // mostra o ID da inscrição (ajusta se quiseres mostrar outro campo, tipo nome do formando)
            cbInscricao.ValueMember = "ID";
            cbInscricao.SelectedIndex = -1;
        }

        private void CarregarComboModulos()
        {
            var dt = ModuloDal.TodosModulos();
            cbModulo.DataSource = dt;
            cbModulo.DisplayMember = "Modulo"; // mostra o nome do módulo
            cbModulo.ValueMember = "ID";
            cbModulo.SelectedIndex = -1;
        }

        private void Carregar()
        {
            dataGridView1.DataSource = AvaliacaoDal.TodasAvaliacoes();
            dataGridView1.ReadOnly = true;
        }

        private void LimparTela()
        {
            cbNumber.Value = 0;
            dtpDataInscricao.Value = DateTime.Now;
            cbInscricao.SelectedIndex = -1;
            cbModulo.SelectedIndex = -1;
        }

        private void LabelInfo(string text)
        {
            lbInf.Text = $"O Campo {text} é obrigatório!";
            lbInf.ForeColor = Color.Red;
            lbInf.Visible = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cbInscricao.SelectedIndex == -1) { LabelInfo("ID da inscrição"); return; }
            if (cbModulo.SelectedIndex == -1) { LabelInfo("ID do módulo"); return; }

            try
            {
                if (AvaliacaoParaEditar != null)
                {
                    // ACTUALIZAR
                    Avaliacao avaliacao = new Avaliacao(
                        AvaliacaoParaEditar.Id_avaliacao,
                        Convert.ToInt32(cbInscricao.SelectedValue),
                        Convert.ToInt32(cbModulo.SelectedValue),
                        (float)cbNumber.Value,
                        dtpDataInscricao.Value
                    );

                    bool resultado = AvaliacaoDal.Actualizar(avaliacao);

                    if (resultado)
                    {
                        MessageBox.Show("Avaliação actualizada com sucesso!");
                        AvaliacaoParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Avaliação.");
                    }
                }
                else
                {
                    // INSERIR
                    Avaliacao novaAvaliacao = new Avaliacao(
                        Convert.ToInt32(cbInscricao.SelectedValue),
                        Convert.ToInt32(cbModulo.SelectedValue),
                        (float)cbNumber.Value,
                        dtpDataInscricao.Value
                    );

                    string resultado = AvaliacaoDal.Inserir(novaAvaliacao);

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

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparTela();
            AvaliacaoParaEditar = null;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpar_Click_1(object sender, EventArgs e)
        {
            LimparTela();
        }

        private void btnSair_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
          if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione uma avaliação para actualizar.");
                return;
            }

            DataGridViewRow linha = dataGridView1.SelectedRows[0];

            if (linha.Cells["ID"].Value == null || linha.IsNewRow)
            {
                MessageBox.Show("Selecione uma avaliação válida.");
                return;
            }

            int idAvaliacao = Convert.ToInt32(linha.Cells["ID"].Value);
            float nota = Convert.ToSingle(linha.Cells["Nota"].Value);
            DateTime dataAval = Convert.ToDateTime(linha.Cells["DataAvaliacao"].Value);
            int idInscricao = Convert.ToInt32(linha.Cells["IdInscricao"].Value);
            string nomeModulo = linha.Cells["Modulo"].Value?.ToString() ?? "";

            AvaliacaoParaEditar = new Avaliacao(idAvaliacao, idInscricao, 0, nota, dataAval);

            // Preenche os campos do formulário
            cbNumber.Value = (decimal)nota;
            dtpDataInscricao.Value = dataAval;
            cbInscricao.SelectedValue = idInscricao;
            cbModulo.Text = nomeModulo;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione uma avaliação para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["ID"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione uma avaliação válida.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar esta avaliação?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idAvaliacao = Convert.ToInt32(linha.Cells["ID"].Value);

                    bool resultado = AvaliacaoDal.Eliminar(idAvaliacao);

                    if (resultado)
                    {
                        MessageBox.Show("Avaliação eliminada com sucesso!");
                        AvaliacaoParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Avaliação não encontrada.");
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
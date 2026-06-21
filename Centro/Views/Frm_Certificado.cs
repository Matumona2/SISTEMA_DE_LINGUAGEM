using Centro.Dal;
using Centro.Modelo;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Centro.Views
{
    public partial class Frm_Certificado : Form
    {
        private Certificado CertificadoParaEditar = null;

        public Frm_Certificado()
        {
            InitializeComponent();

            CarregarComboInscricoes();
        }

        private void CarregarComboInscricoes()
        {
            var dt = InscricaoDal.TodasInscricoes();
            cbInscricao.DataSource = dt;
            cbInscricao.DisplayMember = "Formando";
            cbInscricao.ValueMember = "ID";
            cbInscricao.SelectedIndex = -1;
        }

        private void LimparTela()
        {
            cbInscricao.SelectedIndex = -1;
            txtCodigo.Clear();
            DataEmissao.Value = DateTime.Now;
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
            if (string.IsNullOrWhiteSpace(txtCodigo.Text)) { LabelInfo("Código"); return; }

            if (!int.TryParse(txtCodigo.Text, out int codigo))
            {
                MessageBox.Show("O Código deve ser um número válido.");
                return;
            }

            try
            {
                if (CertificadoParaEditar != null)
                {
                    Certificado certificado = new Certificado(
                        CertificadoParaEditar.Id_certificado,
                        Convert.ToInt32(cbInscricao.SelectedValue),
                        codigo,
                        DataEmissao.Value
                    );

                    bool resultado = CertificadoDal.Actualizar(certificado);

                    if (resultado)
                    {
                        MessageBox.Show("Certificado actualizado com sucesso!");
                        CertificadoParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao actualizar Certificado.");
                    }
                }
                else
                {
                    // INSERIR
                    Certificado novoCertificado = new Certificado(
                        0,
                        Convert.ToInt32(cbInscricao.SelectedValue),
                        codigo,
                       DataEmissao.Value
                    );

                    string resultado = CertificadoDal.Inserir(novoCertificado);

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
            dataGridView1.DataSource = CertificadoDal.TodosCertificados();
            dataGridView1.ReadOnly = true;
        }

        private void Frm_Certificado_Load(object sender, EventArgs e)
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
            CertificadoParaEditar = null;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um certificado para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["id_certificado"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione um certificado válido.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar este certificado?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idCertificado = Convert.ToInt32(linha.Cells["id_certificado"].Value);

                    bool resultado = CertificadoDal.Eliminar(idCertificado);

                    if (resultado)
                    {
                        MessageBox.Show("Certificado eliminado com sucesso!");
                        CertificadoParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Certificado não encontrado.");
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
                MessageBox.Show("Selecione um certificado para actualizar.");
                return;
            }

            DataGridViewRow linha = dataGridView1.SelectedRows[0];

            if (linha.Cells["id_certificado"].Value == null || linha.IsNewRow)
            {
                MessageBox.Show("Selecione um certificado válido.");
                return;
            }

            int idCertificado = Convert.ToInt32(linha.Cells["id_certificado"].Value);
            int idInscricao = Convert.ToInt32(linha.Cells["id_inscricao"].Value);
            int codigo = Convert.ToInt32(linha.Cells["codigo"].Value);
            DateTime dataEmissao = Convert.ToDateTime(linha.Cells["data_emissao"].Value);
            string nomeFormando = linha.Cells["formando"].Value?.ToString() ?? "";

            CertificadoParaEditar = new Certificado(idCertificado, idInscricao, codigo, dataEmissao);

            cbInscricao.Text = nomeFormando;
            txtCodigo.Text = codigo.ToString();
            DataEmissao.Value = dataEmissao;
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
      
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecione um certificado para eliminar.");
                    return;
                }

                DataGridViewRow linha = dataGridView1.SelectedRows[0];

                if (linha.Cells["id_certificado"].Value == null || linha.IsNewRow)
                {
                    MessageBox.Show("Selecione um certificado válido.");
                    return;
                }

                DialogResult resposta = MessageBox.Show(
                    "Deseja realmente eliminar este certificado?",
                    "Confirmação",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resposta == DialogResult.Yes)
                {
                    int idCertificado = Convert.ToInt32(linha.Cells["id_certificado"].Value);

                    bool resultado = CertificadoDal.Eliminar(idCertificado);

                    if (resultado)
                    {
                        MessageBox.Show("Certificado eliminado com sucesso!");
                        CertificadoParaEditar = null;
                        LimparTela();
                        Carregar();
                    }
                    else
                    {
                        MessageBox.Show("Certificado não encontrado.");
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
                MessageBox.Show("Selecione um certificado para actualizar.");
                return;
            }

            DataGridViewRow linha = dataGridView1.SelectedRows[0];

            if (linha.Cells["id_certificado"].Value == null || linha.IsNewRow)
            {
                MessageBox.Show("Selecione um certificado válido.");
                return;
            }

            int idCertificado = Convert.ToInt32(linha.Cells["id_certificado"].Value);
            int idInscricao = Convert.ToInt32(linha.Cells["id_inscricao"].Value);
            int codigo = Convert.ToInt32(linha.Cells["codigo"].Value);
            DateTime dataEmissao = Convert.ToDateTime(linha.Cells["data_emissao"].Value);
            string nomeFormando = linha.Cells["formando"].Value?.ToString() ?? "";

            CertificadoParaEditar = new Certificado(idCertificado, idInscricao, codigo, dataEmissao);

            cbInscricao.Text = nomeFormando;
            txtCodigo.Text = codigo.ToString();
            DataEmissao.Value = dataEmissao;
        }

        private void btnSair_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpar_Click_1(object sender, EventArgs e)
        {
            LimparTela();
        }
    }
    
    }

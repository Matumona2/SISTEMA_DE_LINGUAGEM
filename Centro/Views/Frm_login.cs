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
using Centro.Views;

namespace Centro.Views
{
    public partial class Frm_login : Form
    {
        public Frm_login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text.Trim();
            string senha = txtSenha.Text;

            if (string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Informe o nome de usuário.");
                txtNome.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(senha))
            {
                MessageBox.Show("Informe a senha.");
                txtSenha.Focus();
                return;
            }

            Usuario usuario = UsuarioDal.Autenticar(nome, senha);

            if (usuario != null)
            {
                MessageBox.Show($"Bem-vindo, {usuario.Nome}!");

                this.Hide();

                Form1 telaPrincipal = new Form1();
                telaPrincipal.Show();
                
            }
            else
            {
                MessageBox.Show("Nome ou senha incorretos.");
                txtSenha.Clear();
                txtSenha.Focus();
            }
        }
    }
}
  



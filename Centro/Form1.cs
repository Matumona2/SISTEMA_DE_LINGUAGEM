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

namespace Centro
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void novoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Formador fm = new Frm_Formador();
            fm.ShowDialog();
        }

        private void novoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Frm_Formando fmd = new Frm_Formando();
            fmd.ShowDialog();
        }

        private void novoToolStripMenuItem2_Click(object sender, EventArgs e)
        {
           Fmr_Curso cu = new Fmr_Curso(); cu.ShowDialog();
        }

        private void listarToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void listarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
           
        }

        private void listarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            
        }

        private void novoToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            Frm_modulo de = new Frm_modulo(); de.ShowDialog();
        }

        private void novaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Inscricao fi = new Frm_Inscricao(); 
            fi.ShowDialog();
        }

        private void novoToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            Frm_Avaliacao fa = new Frm_Avaliacao(); fa.ShowDialog();
        }

        private void novoToolStripMenuItem5_Click(object sender, EventArgs e)
        {
            Frm_Certificado fc = new Frm_Certificado(); fc.ShowDialog();
        }

        private void presencaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Presenca pre = new Frm_Presenca(); pre.ShowDialog();
        }

        private void novoToolStripMenuItem6_Click(object sender, EventArgs e)
        {
            Frm_Formador frm_Formador = new Frm_Formador(); frm_Formador.ShowDialog();
        }

        private void novoToolStripMenuItem7_Click(object sender, EventArgs e)
        {
        }

        private void novoToolStripMenuItem8_Click(object sender, EventArgs e)
        {
          
        }

        private void novoToolStripMenuItem9_Click(object sender, EventArgs e)
        {
            
        }

        private void novoToolStripMenuItem10_Click(object sender, EventArgs e)
        {
            
        }

        private void novoToolStripMenuItem11_Click(object sender, EventArgs e)
        {
          
        }

        private void novoToolStripMenuItem12_Click(object sender, EventArgs e)
        {
            Frm_Certificado fmr_Certificado = new Frm_Certificado(); fmr_Certificado.ShowDialog();
        }

        private void novoToolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            
        }

        private void novoToolStripMenuItem1_Click_2(object sender, EventArgs e)
        {
            Frm_Formando frm_Formando = new Frm_Formando(); frm_Formando.ShowDialog();
        }

        private void novoToolStripMenuItem2_Click_1(object sender, EventArgs e)
        {
            Fmr_Curso fmr_Curso = new Fmr_Curso(); fmr_Curso.ShowDialog();

        }

        private void novoToolStripMenuItem3_Click_1(object sender, EventArgs e)
        {
            Frm_modulo frm_modulo = new Frm_modulo(); frm_modulo.ShowDialog();
        }

        private void novoToolStripMenuItem4_Click_1(object sender, EventArgs e)
        {
            Frm_Inscricao fmr_Inscricao = new Frm_Inscricao(); fmr_Inscricao.ShowDialog();
        }

        private void novaAvaliçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Avaliacao fmr_Avaliacao = new Frm_Avaliacao(); fmr_Avaliacao.ShowDialog();
        }

        private void novoCertificadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Frm_Certificado fmr_Certificate = new Frm_Certificado(); fmr_Certificate.ShowDialog();
        }

        private void presençasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Frm_Presenca pre = new Frm_Presenca(); pre.ShowDialog();
        }
    }
}

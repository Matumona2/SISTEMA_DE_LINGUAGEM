namespace Centro
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.arquivoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formadorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.novoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.moduloToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.inscriçãoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.avaliaçãoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.certificadoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.novoToolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
            this.presençasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.novoToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.novoToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
            this.novoToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.novoToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
            this.novaAvaliçãoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.novoCertificadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.presençasToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.arquivoToolStripMenuItem,
            this.formadorToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1107, 33);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // arquivoToolStripMenuItem
            // 
            this.arquivoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sairToolStripMenuItem});
            this.arquivoToolStripMenuItem.Name = "arquivoToolStripMenuItem";
            this.arquivoToolStripMenuItem.Size = new System.Drawing.Size(91, 29);
            this.arquivoToolStripMenuItem.Text = "Arquivo";
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(143, 34);
            this.sairToolStripMenuItem.Text = "Sair";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // formadorToolStripMenuItem
            // 
            this.formadorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novoToolStripMenuItem,
            this.listarToolStripMenuItem,
            this.cuToolStripMenuItem,
            this.moduloToolStripMenuItem,
            this.inscriçãoToolStripMenuItem,
            this.avaliaçãoToolStripMenuItem,
            this.certificadoToolStripMenuItem1,
            this.presençasToolStripMenuItem});
            this.formadorToolStripMenuItem.Name = "formadorToolStripMenuItem";
            this.formadorToolStripMenuItem.Size = new System.Drawing.Size(107, 29);
            this.formadorToolStripMenuItem.Text = "Cadastros";
            // 
            // novoToolStripMenuItem
            // 
            this.novoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novoToolStripMenuItem6});
            this.novoToolStripMenuItem.Name = "novoToolStripMenuItem";
            this.novoToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.novoToolStripMenuItem.Text = "Formador";
            this.novoToolStripMenuItem.Click += new System.EventHandler(this.novoToolStripMenuItem_Click);
            // 
            // listarToolStripMenuItem
            // 
            this.listarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novoToolStripMenuItem1});
            this.listarToolStripMenuItem.Name = "listarToolStripMenuItem";
            this.listarToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.listarToolStripMenuItem.Text = "Formando";
            this.listarToolStripMenuItem.Click += new System.EventHandler(this.listarToolStripMenuItem_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // cuToolStripMenuItem
            // 
            this.cuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novoToolStripMenuItem2});
            this.cuToolStripMenuItem.Name = "cuToolStripMenuItem";
            this.cuToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.cuToolStripMenuItem.Text = "Curso";
            // 
            // moduloToolStripMenuItem
            // 
            this.moduloToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novoToolStripMenuItem3});
            this.moduloToolStripMenuItem.Name = "moduloToolStripMenuItem";
            this.moduloToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.moduloToolStripMenuItem.Text = "Modulo";
            // 
            // inscriçãoToolStripMenuItem
            // 
            this.inscriçãoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novoToolStripMenuItem4});
            this.inscriçãoToolStripMenuItem.Name = "inscriçãoToolStripMenuItem";
            this.inscriçãoToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.inscriçãoToolStripMenuItem.Text = "Inscrição";
            // 
            // avaliaçãoToolStripMenuItem
            // 
            this.avaliaçãoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novaAvaliçãoToolStripMenuItem});
            this.avaliaçãoToolStripMenuItem.Name = "avaliaçãoToolStripMenuItem";
            this.avaliaçãoToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.avaliaçãoToolStripMenuItem.Text = "Avaliação";
            // 
            // certificadoToolStripMenuItem1
            // 
            this.certificadoToolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.novoCertificadoToolStripMenuItem});
            this.certificadoToolStripMenuItem1.Name = "certificadoToolStripMenuItem1";
            this.certificadoToolStripMenuItem1.Size = new System.Drawing.Size(270, 34);
            this.certificadoToolStripMenuItem1.Text = "Certificado";
            // 
            // novoToolStripMenuItem6
            // 
            this.novoToolStripMenuItem6.Name = "novoToolStripMenuItem6";
            this.novoToolStripMenuItem6.Size = new System.Drawing.Size(270, 34);
            this.novoToolStripMenuItem6.Text = "Novo";
            this.novoToolStripMenuItem6.Click += new System.EventHandler(this.novoToolStripMenuItem6_Click);
            // 
            // presençasToolStripMenuItem
            // 
            this.presençasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.presençasToolStripMenuItem1});
            this.presençasToolStripMenuItem.Name = "presençasToolStripMenuItem";
            this.presençasToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.presençasToolStripMenuItem.Text = "Presenças";
            // 
            // novoToolStripMenuItem1
            // 
            this.novoToolStripMenuItem1.Name = "novoToolStripMenuItem1";
            this.novoToolStripMenuItem1.Size = new System.Drawing.Size(270, 34);
            this.novoToolStripMenuItem1.Text = "Novo";
            this.novoToolStripMenuItem1.Click += new System.EventHandler(this.novoToolStripMenuItem1_Click_2);
            // 
            // novoToolStripMenuItem2
            // 
            this.novoToolStripMenuItem2.Name = "novoToolStripMenuItem2";
            this.novoToolStripMenuItem2.Size = new System.Drawing.Size(270, 34);
            this.novoToolStripMenuItem2.Text = "Novo";
            this.novoToolStripMenuItem2.Click += new System.EventHandler(this.novoToolStripMenuItem2_Click_1);
            // 
            // novoToolStripMenuItem3
            // 
            this.novoToolStripMenuItem3.Name = "novoToolStripMenuItem3";
            this.novoToolStripMenuItem3.Size = new System.Drawing.Size(270, 34);
            this.novoToolStripMenuItem3.Text = "Novo";
            this.novoToolStripMenuItem3.Click += new System.EventHandler(this.novoToolStripMenuItem3_Click_1);
            // 
            // novoToolStripMenuItem4
            // 
            this.novoToolStripMenuItem4.Name = "novoToolStripMenuItem4";
            this.novoToolStripMenuItem4.Size = new System.Drawing.Size(270, 34);
            this.novoToolStripMenuItem4.Text = "Novo";
            this.novoToolStripMenuItem4.Click += new System.EventHandler(this.novoToolStripMenuItem4_Click_1);
            // 
            // novaAvaliçãoToolStripMenuItem
            // 
            this.novaAvaliçãoToolStripMenuItem.Name = "novaAvaliçãoToolStripMenuItem";
            this.novaAvaliçãoToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.novaAvaliçãoToolStripMenuItem.Text = "Nova Avalição";
            this.novaAvaliçãoToolStripMenuItem.Click += new System.EventHandler(this.novaAvaliçãoToolStripMenuItem_Click);
            // 
            // novoCertificadoToolStripMenuItem
            // 
            this.novoCertificadoToolStripMenuItem.Name = "novoCertificadoToolStripMenuItem";
            this.novoCertificadoToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.novoCertificadoToolStripMenuItem.Text = "Novo Certificado";
            this.novoCertificadoToolStripMenuItem.Click += new System.EventHandler(this.novoCertificadoToolStripMenuItem_Click);
            // 
            // presençasToolStripMenuItem1
            // 
            this.presençasToolStripMenuItem1.Name = "presençasToolStripMenuItem1";
            this.presençasToolStripMenuItem1.Size = new System.Drawing.Size(270, 34);
            this.presençasToolStripMenuItem1.Text = "Presenças";
            this.presençasToolStripMenuItem1.Click += new System.EventHandler(this.presençasToolStripMenuItem1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1107, 361);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem arquivoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formadorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem novoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem novoToolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem cuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem moduloToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem inscriçãoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem avaliaçãoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem certificadoToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem presençasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem novoToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem novoToolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem novoToolStripMenuItem3;
        private System.Windows.Forms.ToolStripMenuItem novoToolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem novaAvaliçãoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem novoCertificadoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem presençasToolStripMenuItem1;
    }
}


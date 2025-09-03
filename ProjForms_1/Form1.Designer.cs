namespace ProjForms_1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            btnCadastro = new Button();
            lblTitulo = new Label();
            txtRecebePalavra = new TextBox();
            lblDigite = new Label();
            panel1 = new Panel();
            btnTela1para2 = new Button();
            lblPalavra = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCadastro
            // 
            btnCadastro.Font = new Font("Segoe UI", 10F);
            btnCadastro.Location = new Point(453, 283);
            btnCadastro.Name = "btnCadastro";
            btnCadastro.Size = new Size(217, 52);
            btnCadastro.TabIndex = 0;
            btnCadastro.Text = "Entrar";
            btnCadastro.UseVisualStyleBackColor = true;
            btnCadastro.Click += btnCadastro_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = SystemColors.ActiveCaption;
            lblTitulo.Font = new Font("Snap ITC", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.HighlightText;
            lblTitulo.Location = new Point(311, 22);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(503, 57);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Meu primeiro APP";
            // 
            // txtRecebePalavra
            // 
            txtRecebePalavra.Location = new Point(453, 166);
            txtRecebePalavra.Name = "txtRecebePalavra";
            txtRecebePalavra.Size = new Size(217, 31);
            txtRecebePalavra.TabIndex = 2;
            // 
            // lblDigite
            // 
            lblDigite.AutoSize = true;
            lblDigite.Font = new Font("SimSun", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDigite.Location = new Point(472, 115);
            lblDigite.Name = "lblDigite";
            lblDigite.Size = new Size(179, 18);
            lblDigite.TabIndex = 3;
            lblDigite.Text = "Digite uma palavra:";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(lblTitulo);
            panel1.Controls.Add(lblDigite);
            panel1.Controls.Add(lblPalavra);
            panel1.Controls.Add(txtRecebePalavra);
            panel1.Controls.Add(btnTela1para2);
            panel1.Controls.Add(btnCadastro);
            panel1.Location = new Point(12, 21);
            panel1.Name = "panel1";
            panel1.Size = new Size(1038, 523);
            panel1.TabIndex = 4;
            // 
            // btnTela1para2
            // 
            btnTela1para2.Location = new Point(949, 226);
            btnTela1para2.Name = "btnTela1para2";
            btnTela1para2.Size = new Size(57, 109);
            btnTela1para2.TabIndex = 0;
            btnTela1para2.Text = ">";
            btnTela1para2.UseVisualStyleBackColor = true;
            btnTela1para2.Click += btnTela1para2_Click;
            // 
            // lblPalavra
            // 
            lblPalavra.AutoSize = true;
            lblPalavra.Location = new Point(528, 235);
            lblPalavra.Name = "lblPalavra";
            lblPalavra.Size = new Size(67, 25);
            lblPalavra.TabIndex = 5;
            lblPalavra.Text = "Palavra";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(1077, 575);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCadastro;
        private Label lblTitulo;
        private TextBox txtRecebePalavra;
        private Label lblDigite;
        private Panel panel1;
        private Label lblPalavra;
        private Button btnTela1para2;
    }
}

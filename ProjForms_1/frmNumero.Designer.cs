namespace ProjForms_1
{
    partial class frmNumero
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNumero));
            lblEscolheNumero = new Label();
            btnSelecionar = new Button();
            lblTetxNumero = new Label();
            nudNumero = new NumericUpDown();
            lblNumero = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)nudNumero).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblEscolheNumero
            // 
            lblEscolheNumero.AutoSize = true;
            lblEscolheNumero.BackColor = SystemColors.Control;
            lblEscolheNumero.Font = new Font("Goudy Stout", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEscolheNumero.Location = new Point(46, 10);
            lblEscolheNumero.Margin = new Padding(2, 0, 2, 0);
            lblEscolheNumero.Name = "lblEscolheNumero";
            lblEscolheNumero.Size = new Size(344, 22);
            lblEscolheNumero.TabIndex = 0;
            lblEscolheNumero.Text = "Escolha um numero:";
            // 
            // btnSelecionar
            // 
            btnSelecionar.Location = new Point(108, 191);
            btnSelecionar.Margin = new Padding(2, 2, 2, 2);
            btnSelecionar.Name = "btnSelecionar";
            btnSelecionar.Size = new Size(243, 56);
            btnSelecionar.TabIndex = 1;
            btnSelecionar.Text = "Selecionar";
            btnSelecionar.UseVisualStyleBackColor = true;
            btnSelecionar.Click += btnSelecionar_Click;
            // 
            // lblTetxNumero
            // 
            lblTetxNumero.AutoSize = true;
            lblTetxNumero.Font = new Font("Tempus Sans ITC", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTetxNumero.Location = new Point(181, 113);
            lblTetxNumero.Margin = new Padding(2, 0, 2, 0);
            lblTetxNumero.Name = "lblTetxNumero";
            lblTetxNumero.Size = new Size(80, 24);
            lblTetxNumero.TabIndex = 2;
            lblTetxNumero.Text = "Numero";
            // 
            // nudNumero
            // 
            nudNumero.Location = new Point(167, 142);
            nudNumero.Margin = new Padding(2, 2, 2, 2);
            nudNumero.Name = "nudNumero";
            nudNumero.Size = new Size(126, 23);
            nudNumero.TabIndex = 3;
            nudNumero.TextAlign = HorizontalAlignment.Center;
            nudNumero.ValueChanged += nudNumero_ValueChanged;
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.BackColor = SystemColors.ActiveCaption;
            lblNumero.Font = new Font("Rockwell Extra Bold", 40F);
            lblNumero.Location = new Point(192, 42);
            lblNumero.Margin = new Padding(2, 0, 2, 0);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(64, 63);
            lblNumero.TabIndex = 4;
            lblNumero.Text = "0";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.HotTrack;
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.Controls.Add(btnSelecionar);
            panel1.Controls.Add(nudNumero);
            panel1.Controls.Add(lblNumero);
            panel1.Controls.Add(lblTetxNumero);
            panel1.Controls.Add(lblEscolheNumero);
            panel1.Location = new Point(71, 7);
            panel1.Margin = new Padding(2, 2, 2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(449, 256);
            panel1.TabIndex = 5;
            // 
            // frmNumero
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(563, 281);
            Controls.Add(panel1);
            Margin = new Padding(2, 2, 2, 2);
            Name = "frmNumero";
            Text = "frmNumero";
            ((System.ComponentModel.ISupportInitialize)nudNumero).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblEscolheNumero;
        private Button btnSelecionar;
        private Label lblTetxNumero;
        private NumericUpDown nudNumero;
        private Label lblNumero;
        private Panel panel1;
    }
}
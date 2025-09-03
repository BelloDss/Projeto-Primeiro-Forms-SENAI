namespace ProjForms_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCadastro_Click(object sender, EventArgs e)
        {
            string entrada = txtRecebePalavra.Text;
            lblPalavra.Text = entrada;
        }

        private void btnTela1para2_Click(object sender, EventArgs e)
        {
            Form frmNumero = new frmNumero();
            //frmNumero.Show();
            //abre uma nova tela deixando a primeira livre
            
            //Abre e trava a segunda
            frmNumero.ShowDialog();
        }
    }
}

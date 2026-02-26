namespace UI_Teretana
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnKorisnici_Click(object sender, EventArgs e)
        {
            Form2 novaForma = new Form2();
            novaForma.Show();
        }
    }
}

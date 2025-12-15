namespace WinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCambiarColor_Click(object sender, EventArgs e)
        {
            int rojo = int.Parse(txtRojo.Text);
            int verde = int.Parse(txtVerde.Text);
            int azul = int.Parse(txtAzul.Text);

            if (rojo < 0 || rojo > 255)
            {
                MessageBox.Show("El valor de rojo debe estar entre 0 y 255.");

            }
            else if (verde < 0 || verde > 255)
            {
                MessageBox.Show("El valor de verde debe estar entre 0 y 255.");
            }
            else if (azul < 0 || azul > 255)
            {
                MessageBox.Show("El valor de azul debe estar entre 0 y 255.");

            }
            else
            {
                this.BackColor = Color.FromArgb(rojo, verde, azul);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int posX = int.Parse(txtX.Text);
            int posY = int.Parse(txtY.Text);

            this.btnCambiarPosicion.Location = new Point(posX, posY);


        }
    }
}

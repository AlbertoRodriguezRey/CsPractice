using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form14Metodos : Form
    {
        public Form14Metodos()
        {
            InitializeComponent();
        }

        int getDobleValor(int numero)
        {
            return numero * 2;
        }

        private void btnDobleValor_Click(object sender, EventArgs e)
        {
            int num = int.Parse(this.txtNumero.Text);
            int resultado = this.getDobleValor(num);
            this.lblResultado.Text = "El doble es: " + resultado;
        }

        void cambiarColor(Button boton)
        {
            boton.BackColor = Color.Peru;
        }

        private void btnObjetoRef_Click(object sender, EventArgs e)
        {
            this.cambiarColor(this.btnDobleRef);
            this.cambiarColor(this.btnDobleValor);
        }

        void getDobleRef(ref int numero)
        {
            numero = numero * 2;
        }

        private void btnDobleRef_Click(object sender, EventArgs e)
        {
            int num = int.Parse(this.txtNumero.Text);
            this.getDobleRef(ref num);
            this.lblResultado.Text = "El doble es: " + num;
        }

        private void lblRaton_MouseMove(object sender, MouseEventArgs e)
        {
            this.lblRaton.Text = "X: " + e.X + " Y: " + e.Y;
        }

        private void txtNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar) == false && char.IsControl(e.KeyChar) == false)
            {
                e.Handled = true;
            }
        }

        private void txtLetras_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }
}

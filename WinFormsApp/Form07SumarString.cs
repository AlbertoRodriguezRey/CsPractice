using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form07SumarString : Form
    {
        public Form07SumarString()
        {
            InitializeComponent();
        }

        private void btnSumarNumeros_Click(object sender, EventArgs e)
        {
            string textoNumeros = this.txtNumeros.Text;
            int suma = 0;
            //RECORREMOS TODO EL CONTENIDO DE TEXTONUMEROS
            for (int i = 0; i < textoNumeros.Length; i++)
            {
                //RECUPERAMOS CADA CARACTER DEL TEXTO
                char caracter = textoNumeros[i];
                //CONVERTIMOS EL CARACTER A NUMERO
                int numero = Convert.ToInt32(caracter.ToString());
                suma += numero;
            }
            this.lblResultado.Text = "La suma de los numeros "+ textoNumeros + " es: " + suma;
        }
    }
}

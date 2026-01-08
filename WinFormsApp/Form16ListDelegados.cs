using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form16ListDelegados : Form
    {   
        int contador = 0;
        public Form16ListDelegados()
        {
            InitializeComponent();
            //INICIALIZAMOS LA VARIABLE CONTADOR A CERO
            this.contador = 0;
            //ALMACENAMOS TODOS LOS BOTONES EN UNA NUEVA COLECCION
            List<Button> botones = new List<Button>();
            //AÑADIMOS DINAMICAMENTE TODOS LOS BOTONES DEL FORMULARIO
            foreach (Control control in this.Controls)
            {
                if (control is Button)
                {
                    botones.Add((Button)control);
                }
            }
            //VAMOS A CREAR UN METODO PARA QUE TODOS LOS BOTONES LEAN
            //AL SER PULSADOS
            foreach (Button boton in botones)
            {
                boton.Click += Boton_Click;
            }
        }

        private void Boton_Click(object? sender, EventArgs e)
        {
            this.contador += 1;
            this.txtContador.Text = this.contador.ToString();
            //QUEREMOS ACCEDER AL OBJETO QUE HA REALIZADO LA PETICION
            //AL METODO, MEDIANTE sender SE CAPTURA ESE OBJETO
            ((Button)sender).BackColor = Color.Aqua;
        }
    }
}

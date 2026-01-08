using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form15ArrayList : Form
    {
        public Form15ArrayList()
        {
            InitializeComponent();

            List<Button> botones = new List<Button>();
            //DETECTA AUTOMATICAMENTE LOS ELEMENTOS
            botones.Add(this.button1);
            botones.Add(this.button2);
            botones.Add(this.button3);
            //botones.Add(this.textBox1); //ERROR DE COMPILACION


            ArrayList coleccion = new ArrayList();
            coleccion.Add(this.button1);
            coleccion.Add(this.button2);
            coleccion.Add(this.button3);

            ((Button)coleccion[0]).BackColor = Color.Yellow;
            foreach (Button boton in coleccion)
            {
                boton.BackColor = Color.Aqua;
            }
            //SI AGREGAMOS OTRO CONTROL QUE NO SEA UN BOTON?
            coleccion.Add(this.textBox1);
            foreach (Control boton in coleccion)
            {
                boton.BackColor = Color.LightSalmon;

                if (boton is TextBox)
                {
                    ((TextBox)boton).Paste();
                }

                this.button1.Click += metodoDeLegado;

            }

            void metodoDeLegado(Object sender, EventArgs e) 
            { 
                    
            } 
        }
    }
}

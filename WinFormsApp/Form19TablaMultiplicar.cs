using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form19TablaMultiplicar : Form
    {
        List<Button> botones = new List<Button>();
        List<TextBox> cuadrosResultado = new List<TextBox>();
        public Form19TablaMultiplicar()
        {
            InitializeComponent();
            //almacenamos todos los botones y cuadros de texto del formulario
            foreach (Control c in this.Controls)
            {
                //si es un boton lo añadimos a la lista de botones y le asignamos el evento click
                if (c is Button)
                {
                    Button btn = (Button)c;
                    botones.Add(btn);
                    btn.Click += MostrarTabla;
                }
                //si es un cuadro de texto lo añadimos a la lista de cuadros de texto
                if (c is TextBox)
                {
                    cuadrosResultado.Add((TextBox)c);
                }
            }
            //ordenamos los cuadros de texto por su posición vertical (Top) asi ignoramos el orden de creacion
            cuadrosResultado.Sort((a, b) => a.Top.CompareTo(b.Top));
        }

        private void MostrarTabla(object sender, EventArgs e)
        {
            Button btnPulsado = (Button)sender;

            if (int.TryParse(btnPulsado.Text, out int numero))
            {
                for (int i = 0; i < cuadrosResultado.Count; i++)
                {
                    int resultado = numero * (i + 1);
                    cuadrosResultado[i].Text = resultado.ToString();
                }
            }
        }
    }
}
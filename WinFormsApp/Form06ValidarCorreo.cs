using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form06ValidarCorreo : Form
    {
        public Form06ValidarCorreo()
        {
            InitializeComponent();
        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            // Guardamos el texto en una variable para trabajar más limpio
            string email = txtCorreo.Text;

            // 1. Verificar que exista @
            // IndexOf devuelve -1 si no encuentra el caracter
            //Comentario de prueba para el git
            if (email.IndexOf("@") == -1)
            {
                MessageBox.Show("Falta la arroba (@).");
                return;
            }

            // 2. @ ni al inicio ni al final
            if (email.StartsWith("@") || email.EndsWith("@"))
            {
                MessageBox.Show("La @ no puede estar al inicio ni al final.");
                return;
            }

            // 3. No exista más de una @
            // LÓGICA: Si la posición de la primera @ es distinta a la de la última @,
            // significa que hay al menos dos.
            if (email.IndexOf("@") != email.LastIndexOf("@"))
            {
                MessageBox.Show("No puede haber más de una @.");
                return;
            }

            // 4. Existe un punto
            if (email.IndexOf(".") == -1)
            {
                MessageBox.Show("Falta el punto.");
                return;
            }

            // 5. Un punto después de la @
            // Necesitamos saber dónde está la última aparición del punto (para el dominio)
            // y dónde está la arroba.
            int ultimoPunto = email.LastIndexOf(".");
            int arroba = email.IndexOf("@");

            // Si el índice del punto es menor que el de la arroba, el punto está antes.
            if (ultimoPunto < arroba)
            {
                MessageBox.Show("Debe haber un punto después de la @.");
                return;
            }

            // 6. Dominio de 2 a 3 caracteres
            // El dominio es lo que hay DESPUÉS del último punto.
            // Substring(inicio) corta desde esa posición hasta el final.
            // Sumamos +1 para empezar justo después del punto, no en el punto.
            string dominio = email.Substring(ultimoPunto + 1);

            if (dominio.Length < 2 || dominio.Length > 3)
            {
                MessageBox.Show("El dominio debe ser de 2 a 3 caracteres.");
                return;
            }

            // Si el código llega aquí, pasó todos los filtros
            MessageBox.Show("Email Correcto");
        }
    }
}

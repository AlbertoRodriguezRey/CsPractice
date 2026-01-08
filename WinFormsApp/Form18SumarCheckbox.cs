using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form18SumarCheckbox : Form
    {
        List<CheckBox> listaCheckbox = new List<CheckBox>();
        public Form18SumarCheckbox()
        {
            InitializeComponent();
            this.listaCheckbox = new List<CheckBox>();
            foreach (CheckBox chk in this.panel1.Controls)
            {
                this.listaCheckbox.Add(chk);
                chk.CheckedChanged += SumarNumeros;
            }
        }

        private void SumarNumeros(object? sender, EventArgs e)
        {
            CheckBox chkPulsado = (CheckBox)sender;
            int numero = int.Parse(chkPulsado.Text);
            int suma = int.Parse(this.txtSuma.Text);
            if (chkPulsado.Checked)
            {
                suma += numero;
            }
            else
            {
                suma -= numero;
            }
            this.txtSuma.Text = suma.ToString();
        }

        private void btnIniciarApp_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            foreach (CheckBox chk in this.listaCheckbox)
            {
                int aleat = random.Next(1, 50);
                chk.Text = aleat.ToString();
            }

        }
    }
}

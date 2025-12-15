using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp
{
    public partial class Form03DiaNacimiento : Form
    {
        public Form03DiaNacimiento()
        {
            InitializeComponent();
        }

        private void Form03DiaNacimiento_Load(object sender, EventArgs e)
        {
           
        }

        private void btnMostrarDia_Click(object sender, EventArgs e)
        {
            // 1. Obtener datos de las cajas de texto
            // Usamos try/catch para evitar errores si el usuario escribe letras en lugar de números
            try
            {
                int dia = int.Parse(txtDia.Text);
                int mes = int.Parse(txtMes.Text);
                int anio = int.Parse(txtAño.Text);

                // --- AJUSTE DE MESES (ENERO Y FEBRERO) ---
                // Si el mes es Enero (1) o Febrero (2), se consideran meses 13 y 14 del año anterior.
                if (mes == 1)
                {
                    mes = 13;
                    anio = anio - 1;
                }
                else if (mes == 2)
                {
                    mes = 14;
                    anio = anio - 1;
                }

                // --- CÁLCULOS PASO A PASO ---

                // Paso 1: Multiplicar el Mes más 1 por 3 y dividirlo entre 5
                // Nota: Al ser enteros (int), C# elimina los decimales automáticamente
                int operacion1 = ((mes + 1) * 3) / 5;

                // Paso 2: Dividir el año entre 4
                int operacion2 = anio / 4;

                // Paso 3: Dividir el año entre 100
                int operacion3 = anio / 100;

                // Paso 4: Dividir el año entre 400
                int operacion4 = anio / 400;

                // Paso 5: Suma total según la fórmula
                // dia + (mes * 2) + año + op1 + op2 - op3 + op4 + 2
                int sumaTotal = dia + (mes * 2) + anio + operacion1 + operacion2 - operacion3 + operacion4 + 2;

                // Paso 6: Dividir el resultado anterior entre 7
                int division7 = sumaTotal / 7;

                // Paso 7: Restar el número del paso 5 con el número del paso 6 por 7
                // Esto es equivalente a obtener el "Módulo" o residuo (sumaTotal % 7)
                int resultadoFinal = sumaTotal - (division7 * 7);

                // --- INTERPRETAR EL RESULTADO (LA TABLA) ---
                string diaSemana = "";

                if (resultadoFinal == 0)
                {
                   diaSemana = "SÁBADO";
                } else if (resultadoFinal == 1)
                {
                    diaSemana = "DOMINGO";
                } else if (resultadoFinal == 2)
                {
                    diaSemana = "LUNES";
                } else if (resultadoFinal == 3)
                {
                    diaSemana = "MARTES";
                } else if (resultadoFinal == 4)
                {
                    diaSemana = "MIÉRCOLES";
                } else if (resultadoFinal == 5)
                {
                    diaSemana = "JUEVES";
                } else if (resultadoFinal == 6)
                {
                    diaSemana = "VIERNES";
                }

                //A PACO NO LE GUSTAN LOS SWITCHES, PREFIERE IFs

                //switch (resultadoFinal)
                //{
                //    case 0: diaSemana = "SÁBADO"; break;
                //    case 1: diaSemana = "DOMINGO"; break;
                //    case 2: diaSemana = "LUNES"; break;
                //    case 3: diaSemana = "MARTES"; break;
                //    case 4: diaSemana = "MIÉRCOLES"; break;
                //    case 5: diaSemana = "JUEVES"; break;
                //    case 6: diaSemana = "VIERNES"; break;
                //    default: diaSemana = "ERROR EN CÁLCULO"; break;
                //}

                // Mostrar el resultado
                label4.Text = "El dia de la semana es: " + diaSemana;
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, introduce solo números válidos en los campos.");
            }
        }
    }
}

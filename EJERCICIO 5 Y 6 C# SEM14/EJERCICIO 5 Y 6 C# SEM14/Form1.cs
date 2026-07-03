using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EJERCICIO_5_Y_6_C__SEM14
{
    public partial class Form1 : Form
    {
        private string[] nombresConsulta = { "Ana Torres", "Luis Ramos", "María Díaz" };
        private double[] notasConsulta = { 18, 14, 11 };

        private string[] nombresRanking = { "Ana", "Luis", "María", "Carlos" };
        private double[] notasRanking = { 18, 14, 19, 11 };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MostrarDatosConsulta();
            MostrarRankingActual();

            lblResultado.Text = "Resultado: -";
            lblMayor.Text = "Primer puesto: -";
        }

        // EJERCICIO 5
        // CONSULTA POR NOMBRE
        

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string buscado = txtBuscar.Text.Trim().ToLower();

            if (buscado == "")
            {
                lblResultado.Text = "Escribe un nombre para buscar.";
                txtBuscar.Focus();
                return;
            }

            int posicion = -1;

            for (int i = 0; i < nombresConsulta.Length; i++)
            {
                string nombreActual = nombresConsulta[i].ToLower();

                if (nombreActual.Contains(buscado))
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion != -1)
            {
                lblResultado.Text = $"Nota: {notasConsulta[posicion]:F2}";
            }
            else
            {
                lblResultado.Text = "Estudiante no encontrado.";
            }
        }

        private void btnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            lblResultado.Text = "Resultado: -";
            txtBuscar.Focus();
        }

        private void MostrarDatosConsulta()
        {
            lstDatos.Items.Clear();

            for (int i = 0; i < nombresConsulta.Length; i++)
            {
                lstDatos.Items.Add($"{nombresConsulta[i]} - Nota: {notasConsulta[i]:F2}");
            }
        }

        // EJERCICIO 6
        // RANKING POR NOTA

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < notasRanking.Length - 1; i++)
            {
                for (int j = 0; j < notasRanking.Length - 1 - i; j++)
                {
                    if (notasRanking[j] < notasRanking[j + 1])
                    {
                        double auxNota = notasRanking[j];
                        notasRanking[j] = notasRanking[j + 1];
                        notasRanking[j + 1] = auxNota;

                        string auxNombre = nombresRanking[j];
                        nombresRanking[j] = nombresRanking[j + 1];
                        nombresRanking[j + 1] = auxNombre;
                    }
                }
            }

            MostrarRankingActual();

            lblMayor.Text = $"Primer puesto: {nombresRanking[0]} ({notasRanking[0]:F2})";
        }

        private void btnRestablecerRanking_Click(object sender, EventArgs e)
        {
            nombresRanking = new string[] { "Ana", "Luis", "María", "Carlos" };
            notasRanking = new double[] { 18, 14, 19, 11 };

            lblMayor.Text = "Primer puesto: -";

            MostrarRankingActual();
        }

        private void MostrarRankingActual()
        {
            lstRanking.Items.Clear();

            for (int i = 0; i < nombresRanking.Length; i++)
            {
                lstRanking.Items.Add($"{i + 1}. {nombresRanking[i]} - Nota: {notasRanking[i]:F2}");
            }
        }
    }
}
    


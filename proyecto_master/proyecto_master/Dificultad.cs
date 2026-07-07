using proyecto_master.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_master
{
    public partial class Dificultad : Form
    {
        public Dificultad()
        {
            InitializeComponent();
        }
        private void AsignarDificultadYContinuar(int segundos)
        {
            GestorJuego.Instancia.TiempoPorPregunta = segundos;
            GestorJuego.Instancia.PrepararJuego(); // Selecciona las 15 preguntas

            if (GestorJuego.Instancia.PreguntasJuego.Count == 0)
            {
                MessageBox.Show("No hay preguntas disponibles para las categorías seleccionadas. Añade más preguntas al banco de datos.");
                return;
            }

            Preguntas formPreg = new Preguntas();
            this.Hide();
            formPreg.ShowDialog();
            this.Close();
        }

        private void Dificultad_Load(object sender, EventArgs e)
        {

        }

        private void btnFacil_Click(object sender, EventArgs e)
        {
            AsignarDificultadYContinuar(0);
        }

        private void btnNormal_Click(object sender, EventArgs e)
        {
            AsignarDificultadYContinuar(30);
        }

        private void btnDificil_Click(object sender, EventArgs e)
        {
            AsignarDificultadYContinuar(15);
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Categorias categorias = new Categorias();
            this.Hide();
            categorias.ShowDialog();
            this.Close();
        }
    }
}

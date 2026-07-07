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
    public partial class Resultados : Form
    {
        public Resultados()
        {
            InitializeComponent();
            CargarResultados();
            CalcularYMostrarTotales();
        }
        private void CargarResultados()
        {
            // Configurar columnas manualmente
            dgvResultados.AutoGenerateColumns = false;
            dgvResultados.Columns.Add("colMateria", "Materia");
            dgvResultados.Columns.Add("colPregunta", "Pr" +
                "egunta");
            dgvResultados.Columns.Add("colEstado", "Estado / Corrección");

            // Mapear los datos de las columnas a las propiedades de la clase RespuestaUsuario
            dgvResultados.Columns["colMateria"].DataPropertyName = "Materia";
            dgvResultados.Columns["colPregunta"].DataPropertyName = "PreguntaTexto";
            dgvResultados.Columns["colEstado"].DataPropertyName = "Correccion"; // Cumple el requisito de 1 sola columna

            // Ajustar el ancho
            dgvResultados.Columns["colPregunta"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvResultados.Columns["colEstado"].Width = 200;

            // Cargar los datos del Singleton al DataGridView
            dgvResultados.DataSource = GestorJuego.Instancia.Resultados;
        }
        private void CalcularYMostrarTotales()
        {
            int totalPreguntas = GestorJuego.Instancia.Resultados.Count;

            int acertadas = GestorJuego.Instancia.Resultados.Count(r => r.EsCorrecta == true);

            int incorrectas = totalPreguntas - acertadas;

            double porcentaje = totalPreguntas > 0 ? ((double)acertadas / totalPreguntas) * 100 : 0;

            lblTotal.Text = $"Resultados Finales:\n" +
                            $"✓ Correctas: {acertadas}\n" +
                            $"✗ Incorrectas: {incorrectas}\n" +
                            $"Puntaje Total: {acertadas} / {totalPreguntas} ({porcentaje:F0}%)";
        }
        private void Resultados_Load(object sender, EventArgs e)
        {
            dgvResultados.DataSource = null;
            dgvResultados.DataSource = GestorJuego.Instancia.Resultados;

            dgvResultados.ReadOnly = true; 
            dgvResultados.AllowUserToAddRows = false; 
            dgvResultados.AllowUserToDeleteRows = false;

            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; 
            dgvResultados.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvResultados.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvResultados.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
            dgvResultados.Columns["colPregunta"].FillWeight = 300; 

        }

        private void btnRegresarI_Click(object sender, EventArgs e)
        {
            Categorias categorias = new Categorias();
            this.Hide();
            categorias.ShowDialog();
            this.Close();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
            this.Close();
        }

        private void dgvResultados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

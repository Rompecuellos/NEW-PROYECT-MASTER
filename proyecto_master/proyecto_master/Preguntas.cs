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
    public partial class Preguntas : Form
    {
        private int indicePreguntaActual = 0;
        private int tiempoRestante;
        private Pregunta preguntaActual;
        private const int MAX_PREGUNTAS = 15;
        public Preguntas()
        {
            InitializeComponent();
            AsignarIndicesABotones();
            ConfigurarJuego();
            MostrarSiguientePregunta();
        }
        private void AsignarIndicesABotones()
        {
            btnOpcion0.Tag = 0;
            btnOpcion1.Tag = 1;
            btnOpcion2.Tag = 2;
            btnOpcion3.Tag = 3; 
        }
        private void ConfigurarJuego()
        {
            if (GestorJuego.Instancia.TiempoPorPregunta > 0)
            {
                pbTiempo.Maximum = GestorJuego.Instancia.TiempoPorPregunta;
                pbTiempo.Visible = true;
                timerJuego.Interval = 1000;
            }
            else
            {
                pbTiempo.Visible = false; // Dificultad fácil (sin tiempo)
            }
        }
        private void MostrarSiguientePregunta()
        {
            // Validar límite de 15 preguntas o fin de la lista
            if (indicePreguntaActual >= GestorJuego.Instancia.PreguntasJuego.Count || indicePreguntaActual >= MAX_PREGUNTAS)
            {
                IrAResultados();
                return;
            }
            timerJuego.Stop();
            int totalPreguntasJuego = Math.Min(GestorJuego.Instancia.PreguntasJuego.Count, MAX_PREGUNTAS);
            lblNumeroPregunta.Text = $"Pregunta {indicePreguntaActual + 1} de {totalPreguntasJuego}";

            preguntaActual = GestorJuego.Instancia.PreguntasJuego[indicePreguntaActual];
            lblPregunta.Text = preguntaActual.Texto;

            // Asignar opciones a los botones
            btnOpcion0.Text = preguntaActual.Opciones[0];
            btnOpcion1.Text = preguntaActual.Opciones[1];
            btnOpcion2.Text = preguntaActual.Opciones[2];
            btnOpcion3.Text = preguntaActual.Opciones[3];

            if (GestorJuego.Instancia.TiempoPorPregunta > 0)
            {
                tiempoRestante = GestorJuego.Instancia.TiempoPorPregunta;
                pbTiempo.Value = pbTiempo.Maximum; 
                timerJuego.Start();
            }
        }
        private void EvaluarRespuesta(int indiceSeleccionado)
        {
            timerJuego.Stop();
            bool esCorrecta = (indiceSeleccionado == preguntaActual.IndiceCorrecta);

            if (esCorrecta)
            {
                MessageBox.Show("¡Respuesta Correcta!", "Acierto", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string razon = indiceSeleccionado == -1 ? "Se acabó el tiempo." : "Respuesta Incorrecta.";
                MessageBox.Show($"{razon}\nLa respuesta correcta era: {preguntaActual.ObtenerRespuestaCorrecta()}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Guardar el resultado en la sesión
            GestorJuego.Instancia.Resultados.Add(new RespuestaUsuario
            {
                Materia = preguntaActual.Materia,
                PreguntaTexto = preguntaActual.Texto,
                EsCorrecta = esCorrecta,
                Correccion = esCorrecta ? "✓ Correcto" : $"✗ Era: {preguntaActual.ObtenerRespuestaCorrecta()}"
            });

            indicePreguntaActual++;
            MostrarSiguientePregunta();
        }

        private void Preguntas_Load(object sender, EventArgs e)
        {
            lblPregunta.AutoSize = false;
            lblPregunta.Width = panelPregunta.Width - 40; // Deja un margen a los lados
            lblPregunta.Height = 80;
        }

        private void btnOpcion0_Click(object sender, EventArgs e)
        {
            EvaluarRespuesta(0);
        }

        private void btnOpcion1_Click(object sender, EventArgs e)
        {
            EvaluarRespuesta(1);
        }

        private void btnOpcion2_Click(object sender, EventArgs e)
        {
            EvaluarRespuesta(2);
        }

        private void btnOpcion3_Click(object sender, EventArgs e)
        {
            EvaluarRespuesta(3);
        }

        private void timerJuego_Tick(object sender, EventArgs e)
        {
            tiempoRestante--;
            pbTiempo.Value = tiempoRestante;

            if (tiempoRestante <= 0)
            {
                EvaluarRespuesta(-1); 
            }
        }
        private void IrAResultados()
        {
            timerJuego.Stop();
            Resultados formRes = new Resultados();
            this.Hide();
            formRes.ShowDialog();
            this.Close();
        }

        private void pbTiempo_Click(object sender, EventArgs e)
        {

        }

        private void lblPregunta_Click(object sender, EventArgs e)
        {

        }
    }
}

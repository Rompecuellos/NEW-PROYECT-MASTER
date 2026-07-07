using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_master
{
    public partial class Form1 : Form
    {
        private void BordesRedondeados(Panel panel, int radio)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radio, radio, 180, 90);
            path.AddArc(panel.Width - radio, 0, radio, radio, 270, 90);
            path.AddArc(panel.Width - radio, panel.Height - radio, radio, radio, 0, 90);
            path.AddArc(0, panel.Height - radio, radio, radio, 90, 90);
            path.CloseAllFigures();
            panel.Region = new Region(path);
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            Categorias formCat = new Categorias();
            this.Hide();
            formCat.ShowDialog();
            this.Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panelInicio_Paint(object sender, PaintEventArgs e)
        {
          LinearGradientBrush degradado = new LinearGradientBrush
          (panelInicio.ClientRectangle,
          Color.Gray,
          Color.LightGray,
          LinearGradientMode.Vertical);
          e.Graphics.FillRectangle(degradado, panelInicio.ClientRectangle);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            BordesRedondeados(panelInicio, 50);
        }

        private void btnInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "ProgramQuiz\n" +
                "Versión: 2.0 \n" +
                "Autores: Carlos Didier Mendoza Candela \nGustavo Mitchell Hernandez Estrada \n" +
                "¡Pon a prueba tu mente!", "Acerca de:", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void panelContenedor_Resize(object sender, EventArgs e)
        {

        }
    }
}

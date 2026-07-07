using proyecto_master.Modelos;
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
    public partial class Categorias : Form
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
        public Categorias()
        {
            InitializeComponent();
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            GestorJuego.Instancia.MateriasSeleccionadas.Clear();

            if (chkCalculo.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Cálculo");
            if (chkPOO.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Programación Orientada a Objetos");
            if (chkSO.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Sistemas Operativos");
            if (chkAlgebraL.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Álgebra Lineal");
            if (chkRedes.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Redes Computacionales");
            if (chkTICS.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("TICS");
            if (chkED.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Ecuaciones Diferenciales");
            if (chkFP.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Fundamentos de Programación");
            if (chkAritmetica.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Aritmética");
            if (chkAlgebra.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Álgebra");

            if (chkMezclar.Checked)
            {
                GestorJuego.Instancia.MateriasSeleccionadas.Add("Cálculo");
                GestorJuego.Instancia.MateriasSeleccionadas.Add("Programación Orientada a Objetos");
                GestorJuego.Instancia.MateriasSeleccionadas.Add("Sistemas Operativos");
                GestorJuego.Instancia.MateriasSeleccionadas.Add("Redes Computacionales");
                GestorJuego.Instancia.MateriasSeleccionadas.Add("TICS");
                GestorJuego.Instancia.MateriasSeleccionadas.Add("Aritmética");
                GestorJuego.Instancia.MateriasSeleccionadas.Add("Álgebra Lineal");
                GestorJuego.Instancia.MateriasSeleccionadas.Add("Álgebra");
                GestorJuego.Instancia.MateriasSeleccionadas.Add("Ecuaciones Diferenciales");
                GestorJuego.Instancia.MateriasSeleccionadas.Add("Fundamentos de Programación");
            }
            else
            {
                // Si no está marcado, guardamos los CheckBoxes que el usuario tenga activos
                if (chkCalculo.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Cálculo");
                if (chkPOO.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Programación Orientada a Objetos");
                if (chkSO.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Sistemas Operativos");
                if (chkRedes.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Redes Computacionales");
                if (chkED.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Ecuaciones Diferenciales");
                if (chkAlgebra.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Álgebra");
                if (chkAlgebraL.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Álgebra Lineal");
                if (chkTICS.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("TICS");
                if (chkFP.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Fundamentos de Programación");
                if (chkAritmetica.Checked) GestorJuego.Instancia.MateriasSeleccionadas.Add("Aritmética");
            }

            if (GestorJuego.Instancia.MateriasSeleccionadas.Count == 0)
            {
                MessageBox.Show("Por favor selecciona al menos una materia.");
                return;
            }

            Dificultad formDif = new Dificultad();
            this.Hide();
            formDif.ShowDialog();
            this.Close();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            this.Hide();
            form1.ShowDialog();
            this.Close();
        }

        private void chkCalculo_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkFP_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Categorias_Load(object sender, EventArgs e)
        {
            BordesRedondeados(panelAreaM, 50);
            BordesRedondeados(panelAreaP, 50);
            BordesRedondeados(panelMezcla, 30);
        }

        private void chkMezclar_CheckedChanged(object sender, EventArgs e)
        {
            bool permitirOtros = !chkMezclar.Checked;
            chkCalculo.Enabled = permitirOtros;
            chkPOO.Enabled = permitirOtros;
            chkSO.Enabled = permitirOtros;
            chkRedes.Enabled = permitirOtros;
            chkAlgebra.Enabled = permitirOtros;
            chkAritmetica.Enabled = permitirOtros;
            chkFP.Enabled = permitirOtros;
            chkED.Enabled = permitirOtros;
            chkTICS.Enabled = permitirOtros;
            chkAlgebraL.Enabled = permitirOtros;
            
            if (chkMezclar.Checked)
            {
                chkCalculo.Checked = false;
                chkPOO.Checked = false;
                chkSO.Checked = false;
                chkRedes.Checked = false;
                chkAlgebra.Checked = false;
                chkAritmetica.Checked = false;
                chkFP.Checked = false;
                chkED.Checked = false;
                chkTICS.Checked = false;
                chkAlgebraL.Checked = false;
            }
        }

        private void panelAreaM_Paint(object sender, PaintEventArgs e)
        {
          LinearGradientBrush degradado = new LinearGradientBrush
          (panelAreaM.ClientRectangle,
          Color.Gray,
          Color.LightGray,
          LinearGradientMode.Vertical);
          e.Graphics.FillRectangle(degradado, panelAreaM.ClientRectangle);
        }

        private void panelAreaP_Paint(object sender, PaintEventArgs e)
        {
          LinearGradientBrush degradado = new LinearGradientBrush
          (panelAreaP.ClientRectangle,
          Color.Gray,
          Color.LightGray,
          LinearGradientMode.Vertical);
          e.Graphics.FillRectangle(degradado, panelAreaP.ClientRectangle);
        }

        private void panelMezcla_Paint(object sender, PaintEventArgs e)
        {
          LinearGradientBrush degradado = new LinearGradientBrush
          (panelMezcla.ClientRectangle,
          Color.Gray,
          Color.LightGray,
          LinearGradientMode.Vertical);
          e.Graphics.FillRectangle(degradado, panelMezcla.ClientRectangle);
        }
    }
}
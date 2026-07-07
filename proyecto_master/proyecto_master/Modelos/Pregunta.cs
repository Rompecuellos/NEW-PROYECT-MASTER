using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_master.Modelos
{
    public class Pregunta
    {
        public string Materia { get; set; }
        public string Texto { get; set; }
        public string[] Opciones { get; set; }
        public int IndiceCorrecta { get; set; }

        public Pregunta(string materia, string texto, string[] opciones, int indiceCorrecta)
        {
            Materia = materia;
            Texto = texto;
            Opciones = opciones;
            IndiceCorrecta = indiceCorrecta;
        }

        public string ObtenerRespuestaCorrecta()
        {
            return Opciones[IndiceCorrecta];
        }
    }
}

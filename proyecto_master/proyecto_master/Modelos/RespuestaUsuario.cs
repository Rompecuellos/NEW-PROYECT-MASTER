using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_master.Modelos
{
    public class RespuestaUsuario
    {
        public string Materia { get; set; }
        public string PreguntaTexto { get; set; }
        public bool EsCorrecta { get; set; }
        public string Correccion { get; set; }
    }
}

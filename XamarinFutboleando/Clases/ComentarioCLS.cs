using System;
using System.Collections.Generic;
using System.Text;

namespace XamarinFutboleando.Clases
{
    public class ComentarioCLS
    {
        public int idcomentario { get; set; }
        public int idjuego { get; set; }
        public string comentario { get; set; }
        public int idusuario { get; set; }
        public string usuario { get; set; }
        public string usuarioyfechacadena { get; set; }
        public string fcomentariocadena { get; set; }
        public int vecescomentario { get; set; }
    }
}

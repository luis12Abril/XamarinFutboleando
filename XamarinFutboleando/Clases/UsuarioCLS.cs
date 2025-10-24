using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace XamarinFutboleando.Clases
{
    public class UsuarioCLS
    {
        // Creo dos propiedades privadas
        public string nombreusuario { get; set; }
        public string contra { get; set; }
        public int idusuario { get; set; }
        public int idtipousuario { get; set; }
        public string nombretipousuario { get; set; }
        public int visitaspc { get; set; }
        public int visitascel { get; set; }
        public int totalvisitaspc { get; set; }
        public int totalvisitascel { get; set; }
        public int idarbitrocolegio { get; set; }
        
    }
}

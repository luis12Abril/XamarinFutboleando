using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace XamarinFutboleando.Clases
{
    public class JuegosdelEquipoCLS
    {
        public int idjuego { get; set; }
        public string nombrejornada { get; set; }
        public string fechacadena { get; set; }
        public string equipo1 { get; set; }
        public int golequipo1 { get; set; }
        public string equipo2 { get; set; }
        public int golequipo2 { get; set; }
        public string estatus { get; set; }
        public string nombrecampo { get; set; }
        public string nombrearbitro { get; set; }
        public string resequipo01 { get; set; }
        public string resequipo02 { get; set; }
        public int idequipo01 { get; set; }
        public int idequipo02 { get; set; }
        public string colorjuego { get; set; }
    }
}

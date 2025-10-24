using System;
using System.Collections.Generic;
using System.Text;

namespace XamarinFutboleando.Clases
{
    //internal class ProgramacionColegioCLS
    public class ProgramacionColegioCLS
    {
        public int idprogramacioncolegio { get; set; }
        public int idarbitrocolegio { get; set; }
        public int idcampocolegio { get; set; }
        public int idequipocolegio01 { get; set; }
        public int idequipocolegio02 { get; set; }
        public DateTime fjuegocolegio { get; set; }
        public string comentario { get; set; }      // ES LA DESCRIPCION DE LA CEDULA ARBITRAL
        public string colegioarbitro { get; set; }
        public string arbitrocolegio { get; set; }
        public string nombrearbitrocolegio { get; set; }
        public string appaternoarbitrocolegio { get; set; }
        public string apmaternoarbitrocolegio { get; set; }
        public string campocolegio { get; set; }
        public string equipo01colegio { get; set; }
        public string equipo02colegio { get; set; }
        public string fjuegocolegiocadena { get; set; }
        public string colorjuego { get; set; }
        public string nombreappaterno { get; set; }

    }
}

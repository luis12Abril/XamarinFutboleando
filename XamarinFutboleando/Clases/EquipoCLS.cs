using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace XamarinFutboleando.Clases
{
    public class EquipoCLS
    {
        public int idequipo { get; set; }
        public string nombre { get; set; }
        public int jugados { get; set; }
        public int ganados { get; set; }
        public int perdidos { get; set; }
        public int empatados { get; set; }
        public int empatadosganados { get; set; }
        public int golesfavor { get; set; }
        public int golescontra { get; set; }
        public int diferenciagoles { get; set; }
        public int puntos { get; set; }
        public int posicion { get; set; }
        public string fotequipo { get; set; }
        public string representante { get; set; }
        public byte[] foto2 { get; set; }
        public int años { get; set; }
        public int meses { get; set; }
        public string promedioedad { get; set; }
        [JsonIgnore]
        public ImageSource fotolistview { get; set; }
        public int puntosextras { get; set; }

    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace XamarinFutboleando.Clases
{
    public class PublicidadCLS
    {
        public int idpublicidad { get; set; }
        public int idtorneo { get; set; }
        public string foto { get; set; }
        [JsonIgnore]
        public ImageSource fotopublicidad { get; set; }
    }
}

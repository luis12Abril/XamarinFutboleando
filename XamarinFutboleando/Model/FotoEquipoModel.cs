using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;
using Xamarin.Forms;

namespace XamarinFutboleando.Model
{
    public class FotoEquipoModel : BaseBinding
    {
        private ImageSource _Imagen;

        // IMAGEN
        public ImageSource Imagen
        {
            get { return _Imagen; }
            set { SetValue(ref _Imagen, value); }
        }
    }
}

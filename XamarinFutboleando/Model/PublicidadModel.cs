using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class PublicidadModel : BaseBinding
    {
        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingModel;
        public bool IsLoadingModel
        {
            get { return _IsLoadingModel; }
            set { SetValue(ref _IsLoadingModel, value); }
        }

        // UNA LISTA DE PUBLICIDAD
        private List<PublicidadCLS> _listaPublicidadModel;
        public List<PublicidadCLS> listaPublicidadModel
        {
            get { return _listaPublicidadModel; }
            set { SetValue(ref _listaPublicidadModel, value); }
        }
    }
}

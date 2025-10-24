using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class UltimosCincoModel : BaseBinding
    {
        // UNA LISTA DE EQUIPOS
        private List<UltimosCincoCLS> _listaUltimosCincoModel;
        public List<UltimosCincoCLS> listaUltimosCincoModel
        {
            get { return _listaUltimosCincoModel; }
            set { SetValue(ref _listaUltimosCincoModel, value); }
        }

        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingUltimosCincoModel;
        public bool IsLoadingUltimosCincoModel
        {
            get { return _IsLoadingUltimosCincoModel; }
            set { SetValue(ref _IsLoadingUltimosCincoModel, value); }
        }
    }
}

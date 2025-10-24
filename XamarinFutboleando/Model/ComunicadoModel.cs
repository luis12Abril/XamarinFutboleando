using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class ComunicadoModel : BaseBinding
    {
        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingComunicadosModel;
        public bool IsLoadingComunicadosModel
        {
            get { return _IsLoadingComunicadosModel; }
            set { SetValue(ref _IsLoadingComunicadosModel, value); }
        }

        // UNA LISTA DE COMUNICADOS
        private List<ComunicadoCLS> _listaComunicadoModel;
        public List<ComunicadoCLS> listaComunicadoModel
        {
            get { return _listaComunicadoModel; }
            set { SetValue(ref _listaComunicadoModel, value); }
        }



        // UNA LISTA DE CLASE COMUNICADO (ESTA NO SE SI SIRVE)
        //private ComunicadoCLS _ComunicadoCLSModel;
        //public ComunicadoCLS oComunicadoCLS
        //{
        //    get { return _ComunicadoCLSModel; }
        //    set { SetValue(ref _ComunicadoCLSModel, value); }
        //}


    }
}

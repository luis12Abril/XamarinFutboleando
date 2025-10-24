using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class JuegosModel : BaseBinding
    {
        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingJuegosModel;
        public bool IsLoadingJuegosModel
        {
            get { return _IsLoadingJuegosModel; }
            set { SetValue(ref _IsLoadingJuegosModel, value); }
        }

        // UNA LISTA DE EQUIPOS (VOY A CHECAR SI SE OCUPA)
        private List<EquipoCLS> _listaEquipoModel;
        public List<EquipoCLS> listaEquipoModel
        {
            get { return _listaEquipoModel; }
            set { SetValue(ref _listaEquipoModel, value); }
        }

        // UNA LISTA DE JUEGOSDELEQUIPOCLS (ESTE ES EL PRINCIPAL)
        private List<JuegosdelEquipoCLS> _listaJuegosdelTorneoModel;
        public List<JuegosdelEquipoCLS> listaJuegosdelTorneoModel
        {
            get { return _listaJuegosdelTorneoModel; }
            set { SetValue(ref _listaJuegosdelTorneoModel, value); }
        }

        // UNA LISTA DE JORNADAS, SE USA PARA LLENAR EL PICKER
        private List<string> _listaJornadaModel;
        public List<string> listaJornadaModel
        {
            get { return _listaJornadaModel; }
            set { SetValue(ref _listaJornadaModel, value); }
        }


        // SE OCUPA CUANDO SE HACE EL FILTRO POR JORNADAS
        private string _nombreJornadaModel;
        public string nombreJornadaModel
        {
            get { return _nombreJornadaModel; }
            set { SetValue(ref _nombreJornadaModel, value); }
        }
    }
}

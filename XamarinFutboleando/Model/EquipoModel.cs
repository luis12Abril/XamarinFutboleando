using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class EquipoModel : BaseBinding
    {
        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingEquipoPralModel;
        public bool IsLoadingEquipoPralModel
        {
            get { return _IsLoadingEquipoPralModel; }
            set { SetValue(ref _IsLoadingEquipoPralModel, value); }
        }

        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingEquipoModel;
        public bool IsLoadingEquipoModel
        {
            get { return _IsLoadingEquipoModel; }
            set { SetValue(ref _IsLoadingEquipoModel, value); }
        }

        // UNA LISTA DE EQUIPOS
        private List<EquipoCLS> _listaEquipoModel;
        public List<EquipoCLS> listaEquipoModel
        {
            get { return _listaEquipoModel; }
            set { SetValue(ref _listaEquipoModel, value); }
        }

        // UNA LISTA DE JUEGOSDELEQUIPO
        private List<JuegosdelEquipoCLS> _listaJuegosdelEquipoModel;
        public List<JuegosdelEquipoCLS> listaJuegosdelEquipoModel
        {
            get { return _listaJuegosdelEquipoModel; }
            set { SetValue(ref _listaJuegosdelEquipoModel, value); }
        }

        //// UNA LISTA DE CLASE EQUIPO (ESTA NO SE SI SIRVE)
        //private EquipoCLS _EquipoCLSModel;
        //public EquipoCLS oEquipoCLSModel
        //{
        //    get { return _EquipoCLSModel; }
        //    set { SetValue(ref _EquipoCLSModel, value); }
        //}


        // AQUI VOY A OCUPAR UNA PARA JORNADAS, ES PARA EL PICKER
        //// UNA LISTA DE EQUIPO
        //private List<string> _listaEquipoModel;
        //public List<string> listaEquipoModel
        //{
        //    get { return _listaEquipoModel; }
        //    set { SetValue(ref _listaEquipoModel, value); }
        //}

        //// NOMBRE EQUIPO
        //private string _nombreequipoModel;
        //public string nombreequipoModel
        //{
        //    get { return _nombreequipoModel; }
        //    set { SetValue(ref _nombreequipoModel, value); }
        //}
    }
}

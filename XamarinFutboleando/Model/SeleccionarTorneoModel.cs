using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class SeleccionarTorneoModel : BaseBinding
    {
        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingModelSeleccionarTorneo;
        public bool IsLoadingModelSeleccionarTorneo
        {
            get { return _IsLoadingModelSeleccionarTorneo; }
            set { SetValue(ref _IsLoadingModelSeleccionarTorneo, value); }
        }

        // UNA LISTA DE ESTADO
        private List<string> _listaEstadoModel;
        public List<string> listaEstadoModel
        {
            get { return _listaEstadoModel; }
            set { SetValue(ref _listaEstadoModel, value); }
        }

        // NOMBRE ESTADO
        private string _nombreEstadoModel;
        public string nombreEstadoModel
        {
            get { return _nombreEstadoModel; }
            set { SetValue(ref _nombreEstadoModel, value); }
        }

        // UNA LISTA DE MUNICIPIO
        private List<string> _listaMunicipioModel;
        public List<string> listaMunicipioModel
        {
            get { return _listaMunicipioModel; }
            set { SetValue(ref _listaMunicipioModel, value); }
        }

        // NOMBRE MUNICIPIO
        private string _nombreMunicipioModel;
        public string nombreMunicipioModel
        {
            get { return _nombreMunicipioModel; }
            set { SetValue(ref _nombreMunicipioModel, value); }
        }

        // UNA LISTA DE LIGA
        private List<string> _listaLigaModel;
        public List<string> listaLigaModel
        {
            get { return _listaLigaModel; }
            set { SetValue(ref _listaLigaModel, value); }
        }

        // NOMBRE LIGA
        private string _nombreLigaModel;
        public string nombreLigaModel
        {
            get { return _nombreLigaModel; }
            set { SetValue(ref _nombreLigaModel, value); }
        }

        // UNA LISTA DE TORNEO
        private List<string> _listaTorneoModel;
        public List<string> listaTorneoModel
        {
            get { return _listaTorneoModel; }
            set { SetValue(ref _listaTorneoModel, value); }
        }

        // NOMBRE TORNEO
        private string _nombreTorneoModel;
        public string nombreTorneoModel
        {
            get { return _nombreTorneoModel; }
            set { SetValue(ref _nombreTorneoModel, value); }
        }

        //// NOMBRE USUARIO
        //private string _nombreUsuarioModel;
        //public string nombreUsuarioModel
        //{
        //    get { return _nombreUsuarioModel; }
        //    set { SetValue(ref _nombreUsuarioModel, value); }
        //}
    }
}

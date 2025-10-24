using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class JugadorModel : BaseBinding
    {
        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingJugadorModel;
        public bool IsLoadingJugadorModel
        {
            get { return _IsLoadingJugadorModel; }
            set { SetValue(ref _IsLoadingJugadorModel, value); }
        }

 
        // UNA LISTA DE JUGADOR
        private List<JugadorCLS> _listaJugadorModel;
        public List<JugadorCLS> listaJugadorModel
        {
            get { return _listaJugadorModel; }
            set { SetValue(ref _listaJugadorModel, value); }
        }


        // UNA LISTA DE EQUIPO
        private List<string> _listaEquipoModel;
        public List<string> listaEquipoModel
        {
            get { return _listaEquipoModel; }
            set { SetValue(ref _listaEquipoModel, value); }
        }

        // NOMBRE EQUIPO
        private string _nombreequipoModel;
        public string nombreequipoModel
        {
            get { return _nombreequipoModel; }
            set { SetValue(ref _nombreequipoModel, value); }
        }


        //// UNA LISTA DE CLASE JUGADOR
        //private JugadorCLS _JugadorCLSModel;
        //public JugadorCLS oJugadorCLSModel
        //{
        //    get { return _JugadorCLSModel; }
        //    set { SetValue(ref _JugadorCLSModel, value); }
        //}
    }
}

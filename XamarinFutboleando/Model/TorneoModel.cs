using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;
namespace XamarinFutboleando.Model
{
    public class TorneoModel : BaseBinding
    {
        private TorneoCLS _oTorneoCLS;
        public TorneoCLS oTorneoCLS
        {
            get { return _oTorneoCLS; }
            set { SetValue(ref _oTorneoCLS, value); }
        }

        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoading;
        public bool IsLoading
        {
            get { return _IsLoading; }
            set { SetValue(ref _IsLoading, value); }
        }

        // UNA LISTA DE TORNEOS
        private List<TorneoCLS> _listaTorneo;
        public List<TorneoCLS> listaTorneo
        {
            get { return _listaTorneo; }
            set { SetValue(ref _listaTorneo, value); }
        }

        // UNA LISTA DE JUGADORESPORAÑO
        private List<JugadoresPorAñoCLS> _listaJugadoresPorAño;
        public List<JugadoresPorAñoCLS> listaJugadoresPorAño
        {
            get { return _listaJugadoresPorAño; }
            set { SetValue(ref _listaJugadoresPorAño, value); }
        }

        // UNA LISTA DE EQUIPOS
        private List<string> _listaEquipos;
        public List<string> listaEquipos
        {
            get { return _listaEquipos; }
            set { SetValue(ref _listaEquipos, value); }
        }

        // NOMBRE EQUIPO
        private string _nombreEquipoModel;
        public string nombreEquipoModel
        {
            get { return _nombreEquipoModel; }
            set { SetValue(ref _nombreEquipoModel, value); }
        }

        // TOTAL DE JUGADORES
        private int _TotalJugadores;
        public int TotalJugadores
        {
            get { return _TotalJugadores; }
            set { SetValue(ref _TotalJugadores, value); }
        }

        // TOTAL DE VISITAS WEB
        private int _TotalVisitasTorneoWeb;
        public int TotalVisitasTorneoWeb
        {
            get { return _TotalVisitasTorneoWeb; }
            set { SetValue(ref _TotalVisitasTorneoWeb, value); }
        }

        // TOTAL DE VISITAS APP
        private int _TotalVisitasTorneoApp;
        public int TotalVisitasTorneoApp
        {
            get { return _TotalVisitasTorneoApp; }
            set { SetValue(ref _TotalVisitasTorneoApp, value); }
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;
using XamarinFutboleando.Model;

namespace XamarinFutboleando.ViewPage
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SeleccionarTorneo : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static SeleccionarTorneo instance;
        public SeleccionarTorneoModel oSeleccionarTorneoModel { get; set; }

        private List<EstadoCLS> listaEstado;
        private List<MunicipioCLS> listaMunicipio;
        private List<LigaCLS> listaLiga;
        private List<TorneoCLS> listaTorneo;
       
        private SeleccionaTorneoCLS SeleccionaTorneo;
        public string tituloPagina { get; set; }
        private bool primeravez; 

        public static SeleccionarTorneo GetInstance()
        {
            if (instance == null)
            {
                return new SeleccionarTorneo();
            }
            else
            {
                return instance;
            }
        }

        public SeleccionarTorneo()
        {
            InitializeComponent();

            oSeleccionarTorneoModel = new SeleccionarTorneoModel();
            //oJugadorModel.listaJugadorModel = new List<JugadorCLS>();
           
            tituloPagina = "SELECCIONA EL TONEO";
            // Settings.IdTorneo = 0;
            //oSeleccionarTorneoModel.nombreUsuarioModel = "¡Hola, " + Settings.NombreUsuario + "!";
            BindingContext = this;
         

            if (Settings.IdUsuario == 0)
            {
                Application.Current.MainPage = new MainPage();
            }
            listarCombos();

            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            //lstJugador.Command = new Command(() =>
            //{
            //    // listarVisitas();     // AQUI NO QUIERO QUE ME REFRESQUE JUGADORES PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
            //    // PARA QUE APAREZCA EL LOADING
            //    oSeleccionarTorneoModel.IsLoadingModel = true;

            //    oSeleccionarTorneoModel.IsLoadingModel = false;
            //});
        }


        public async void listarCombos()
        {
            //oSeleccionarTorneoModel.nombreUsuarioModel = "¡Hola, " + Settings.NombreUsuario + "!";
            // PARA QUE APAREZCA EL LOADING
            oSeleccionarTorneoModel.IsLoadingModelSeleccionarTorneo = true;


            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetTorneoHabilitado = App.Current.Resources["GetTorneo"].ToString();
            int EstaTorneoHabilitado = await GenericMetodos.GetTorneoHabilitado<int>(obtenerURLGetTorneoHabilitado + "/?idtorneo=" + Settings.IdTorneo + "&num=" + 1);

            if(EstaTorneoHabilitado == 0)
            {
                Settings.IdTorneo = 0;
            }

            if (Settings.IdTorneo != 0)
            {
                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                string obtenerURLGetSeleccionaTorneo = App.Current.Resources["GetSeleccionaTorneo"].ToString();
                SeleccionaTorneo = await GenericMetodos.Get<SeleccionaTorneoCLS>(obtenerURLGetSeleccionaTorneo + "/?idtorneo=" + Settings.IdTorneo);

                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                string obtenerURLGetEstado = App.Current.Resources["GetEstado"].ToString();
                listaEstado = await GenericMetodos.GetAll<EstadoCLS>(obtenerURLGetEstado);
                oSeleccionarTorneoModel.listaEstadoModel = listaEstado.Select(p => p.nombre).ToList();

                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                string obtenerURLGetMunicipio = App.Current.Resources["GetMunicipio"].ToString();
                listaMunicipio = await GenericMetodos.GetAll<MunicipioCLS>(obtenerURLGetMunicipio + "/?idestado=" + SeleccionaTorneo.idestado);
                oSeleccionarTorneoModel.listaMunicipioModel = listaMunicipio.Select(p => p.nombre).ToList();

                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                string obtenerURLGetLiga = App.Current.Resources["GetLiga"].ToString();
                listaLiga = await GenericMetodos.GetAll<LigaCLS>(obtenerURLGetLiga + "/?idmunicipio=" + SeleccionaTorneo.idmunicipio);
                oSeleccionarTorneoModel.listaLigaModel = listaLiga.Select(p => p.nombre).ToList();

                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                string obtenerURLGetTorneo = App.Current.Resources["GetTorneo"].ToString();
                listaTorneo = await GenericMetodos.GetAll<TorneoCLS>(obtenerURLGetTorneo + "/?idliga=" + SeleccionaTorneo.idliga);
                oSeleccionarTorneoModel.listaTorneoModel = listaTorneo.Select(p => p.nombre).ToList();


                primeravez = true;
                oSeleccionarTorneoModel.nombreTorneoModel = SeleccionaTorneo.nombretorneo;
                oSeleccionarTorneoModel.nombreLigaModel = SeleccionaTorneo.nombreliga;
                oSeleccionarTorneoModel.nombreMunicipioModel = SeleccionaTorneo.nombremunicipio;
                oSeleccionarTorneoModel.nombreEstadoModel = SeleccionaTorneo.nombreestado;
                primeravez = false;
                //oSeleccionarTorneoModel.nombreMunicipioModel = SeleccionaTorneo.nombremunicipio;
               
              
            }
            else
            {
                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                string obtenerURLGetEstado = App.Current.Resources["GetEstado"].ToString();
                listaEstado = await GenericMetodos.GetAll<EstadoCLS>(obtenerURLGetEstado);
                oSeleccionarTorneoModel.listaEstadoModel = listaEstado.Select(p => p.nombre).ToList();

                oSeleccionarTorneoModel.listaMunicipioModel = null;
                oSeleccionarTorneoModel.listaLigaModel = null;
                oSeleccionarTorneoModel.listaTorneoModel = null;
            }



            oSeleccionarTorneoModel.IsLoadingModelSeleccionarTorneo = false;
        }

        private async void pickerEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!primeravez)
            {
                string itemSeleccionado = oSeleccionarTorneoModel.nombreEstadoModel;
                int idestado = listaEstado.Find(p => p.nombre == itemSeleccionado).idestado;

                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                string obtenerURLGetMunicipio = App.Current.Resources["GetMunicipio"].ToString();
                listaMunicipio = await GenericMetodos.GetAll<MunicipioCLS>(obtenerURLGetMunicipio + "/?idestado=" + idestado);
                oSeleccionarTorneoModel.listaMunicipioModel = listaMunicipio.Select(p => p.nombre).ToList();


                oSeleccionarTorneoModel.listaLigaModel = null;
                oSeleccionarTorneoModel.listaTorneoModel = null;
                Settings.IdTorneo = 0;

                //if (Settings.IdTorneo == 0)
                //{
                //    oSeleccionarTorneoModel.listaLigaModel = null;
                //    oSeleccionarTorneoModel.listaTorneoModel = null;
                //}
            }



        }

        private async void pickerMunicipio_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!primeravez)
            {
                string itemSeleccionado = oSeleccionarTorneoModel.nombreMunicipioModel;
                if (itemSeleccionado != null)
                {
                    int idmunicipio = listaMunicipio.Find(p => p.nombre == itemSeleccionado).idmunicipio;

                    // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                    string obtenerURLGetLiga = App.Current.Resources["GetLiga"].ToString();
                    listaLiga = await GenericMetodos.GetAll<LigaCLS>(obtenerURLGetLiga + "/?idmunicipio=" + idmunicipio);
                    oSeleccionarTorneoModel.listaLigaModel = listaLiga.Select(p => p.nombre).ToList();


                    oSeleccionarTorneoModel.listaTorneoModel = null;
                    Settings.IdTorneo = 0;

                    //if (Settings.IdTorneo == 0)
                    //{
                    //    oSeleccionarTorneoModel.listaTorneoModel = null;
                    //}
                }
            }


        }

        private async void pickerLiga_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!primeravez) 
            {
                string itemSeleccionado = oSeleccionarTorneoModel.nombreLigaModel;
                if (itemSeleccionado != null)
                {
                    int idliga = listaLiga.Find(p => p.nombre == itemSeleccionado).idliga;

                    // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                    string obtenerURLGetTorneo = App.Current.Resources["GetTorneo"].ToString();
                    listaTorneo = await GenericMetodos.GetAll<TorneoCLS>(obtenerURLGetTorneo + "/?idliga=" + idliga);
                    oSeleccionarTorneoModel.listaTorneoModel = listaTorneo.Select(p => p.nombre).ToList();

                    Settings.IdTorneo = 0;
                }
            }

        }

        private void pickerTorneo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!primeravez)
            {
                string itemSeleccionado = oSeleccionarTorneoModel.nombreTorneoModel;
                if (itemSeleccionado != null)
                {
                    Settings.IdTorneo = listaTorneo.Find(p => p.nombre == itemSeleccionado).idtorneo;
                    Settings.NombreTorneo = oSeleccionarTorneoModel.nombreTorneoModel;
                }
                else
                {
                    Settings.IdTorneo = 0;
                }
            }


            //DisplayAlert("Torneo", Settings.IdTorneo.ToString(), "Salir");
        }

        private async void btnVerTorneo_Clicked(object sender, EventArgs e)
        {
            if (Settings.IdTorneo != 0)
            {
                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                string obtenerURLGetTorneo = App.Current.Resources["GetTorneo"].ToString();

                // ESTA LLAMADA ES PARA SUMARLE UNA VISITA MAS AL USUARIO QUE SE CONECTO
                int rptaSumarVisita = await GenericMetodos.GetSumaVisitaTorneoCelular(obtenerURLGetTorneo + "/?idtorneo=" + Settings.IdTorneo, Settings.IdTipoUsuario);

                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                string obtenerURLGetUsuario = App.Current.Resources["GetUsuario"].ToString();

                // ESTA LLAMADA ES PARA SUMARLE UNA VISITA MAS AL USUARIO QUE SE CONECTO
                 rptaSumarVisita = await GenericMetodos.GetSumaVisitaCelular(obtenerURLGetUsuario + "/" + Settings.IdUsuario, Settings.IdTipoUsuario);

                // ESTE NO PONE LA FLECHITA PARA ATRAS 
                Application.Current.MainPage = new MaestroDetalle();
            }
            else
            {
               await DisplayAlert("Error", "La Seleccion de opciones NO esta completa", "Aceptar");
            }

        }
    }
}
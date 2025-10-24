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
    public partial class Goleadores : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static Goleadores instance;

        public JugadorModel oJugadorModel { get; set; }

        private List<EquipoCLS> listaEquipo;

        private List<JugadorCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static Goleadores GetInstance()
        {
            if (instance == null)
            {
                return new Goleadores();
            }
            else
            {
                return instance;
            }
        }
        public Goleadores()
        {
            InitializeComponent();

            oJugadorModel = new JugadorModel();
            oJugadorModel.listaJugadorModel = new List<JugadorCLS>();
            tituloPagina = "GOLEADORES";
            BindingContext = this;
            listarGoleador();

            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstGoleador.Command = new Command(() =>
            {
                // PARA QUE APAREZCA EL LOADING
                oJugadorModel.IsLoadingJugadorModel = true;
                //listarGoleador();     // AQUI NO QUIERO QUE ME REFRESQUE JUGADORES PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
                oJugadorModel.IsLoadingJugadorModel = false;
            });
        }

        public async void listarGoleador()
        {
            // PARA QUE APAREZCA EL LOADING
            oJugadorModel.IsLoadingJugadorModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetGoleador = App.Current.Resources["GetGoleador"].ToString();
            listaApi = await GenericMetodos.GetAll<JugadorCLS>(obtenerURLGetGoleador + "/?idtorneo=" + Settings.IdTorneo);

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetEquipo = App.Current.Resources["GetEquipo"].ToString();
            //listaEquipo = await GenericMetodos.GetAll<EquipoCLS>(obtenerURLGetEquipo + "/?idtorneo=" + Settings.IdTorneo);
            listaEquipo = await GenericMetodos.GetAll<EquipoCLS>(obtenerURLGetEquipo + "/?idtorneo=" + Settings.IdTorneo + "&num=" + 1);
            listaEquipo.Insert(0, new EquipoCLS { idequipo = 0, nombre = "TODOS" });

            oJugadorModel.listaEquipoModel = listaEquipo.Select(p => p.nombre).ToList();

            oJugadorModel.listaJugadorModel = listaApi;          
            listaApi = oJugadorModel.listaJugadorModel;
            oJugadorModel.IsLoadingJugadorModel = false;
        }

        private void pickerEquipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string itemSeleccionado = oJugadorModel.nombreequipoModel;
            if (itemSeleccionado == "TODOS")
            {
                oJugadorModel.listaJugadorModel = listaApi;
            }
            else
            {
                oJugadorModel.listaJugadorModel = listaApi.Where(p => p.equipo == itemSeleccionado).ToList();
            }
        }

        private void btnVerMas_Clicked(object sender, EventArgs e)
        {
            Button oButton = sender as Button;
            JugadorCLS oJugadorCLS = oButton.BindingContext as JugadorCLS;
            //DisplayAlert("IdJuego + Equipo1", oJuegosdelEquipoCLS.idjuego.ToString() + " / " + oJuegosdelEquipoCLS.equipo1, "Cancelar");
            App.ParaNavegar.PushAsync(new Dondefueronlosgoles(oJugadorCLS.idjugador, oJugadorCLS.nombreyappaterno));
        }
    }
}
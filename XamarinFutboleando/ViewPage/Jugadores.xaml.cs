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
    public partial class Jugadores : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static Jugadores instance;
        public JugadorModel oJugadorModel { get; set; }

        private List<EquipoCLS> listaEquipo;

        private List<JugadorCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static Jugadores GetInstance()
        {
            if (instance == null)
            {
                return new Jugadores();
            }
            else
            {
                return instance;
            }
        }

        public Jugadores()
        {
            InitializeComponent();

            oJugadorModel = new JugadorModel();
            oJugadorModel.listaJugadorModel = new List<JugadorCLS>();
            tituloPagina = "JUGADORES";
            BindingContext = this;
            listarJugador();

            //AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstJugador.Command = new Command(() =>
            {

                // PARA QUE APAREZCA EL LOADING
                oJugadorModel.IsLoadingJugadorModel = true;
                //listarJugador();     // AQUI NO QUIERO QUE ME REFRESQUE JUGADORES PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
                oJugadorModel.IsLoadingJugadorModel = false;
            });

        }


        public async void listarJugador()
        {
            // PARA QUE APAREZCA EL LOADING
            oJugadorModel.IsLoadingJugadorModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetJugador = App.Current.Resources["GetJugador"].ToString();
            listaApi = await GenericMetodos.GetAll<JugadorCLS>(obtenerURLGetJugador + "/?idtorneo=" + Settings.IdTorneo);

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
                int cont = 0;
                foreach (JugadorCLS item in oJugadorModel.listaJugadorModel)
                {
                    cont = cont + 1;
                    item.posicion = cont;
                }
            }
            else
            {
                oJugadorModel.listaJugadorModel = listaApi.Where(p => p.equipo == itemSeleccionado).ToList();
                int cont = 0;
                foreach(JugadorCLS item in oJugadorModel.listaJugadorModel)
                {
                    cont = cont + 1;
                    item.posicion = cont;
                }
               
            }
        }
    }
}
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
    public partial class ListaJugadoresPorAño : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static ListaJugadoresPorAño instance;

        public TorneoModel oTorneoModel { get; set; }
        public List<EquipoCLS> listaEquipos { get; set; }
        public List<JugadoresPorAñoCLS> listaJugadoresPorAño { get; set; }

        string obtenerURLGetJugadoresPorAño, obtenerURLGetEquipo;

        private List<JugadoresPorAñoCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static ListaJugadoresPorAño GetInstance()
        {
            if (instance == null)
            {
                return new ListaJugadoresPorAño();
            }
            else
            {
                return instance;
            }
        }

        public ListaJugadoresPorAño()
        {
            InitializeComponent();

            oTorneoModel = new TorneoModel();
            oTorneoModel.listaJugadoresPorAño = new List<JugadoresPorAñoCLS>();
            BindingContext = this;
            tituloPagina = "JUGADORES POR AÑO DE NACIMIENTO";
            listarJugadoresPorAño();

            //AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstJugadoresPorAño.Command = new Command(() =>
            {
                // listarVisitas();     // AQUI NO QUIERO QUE ME REFRESQUE LISTAR VISITAS PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
                // PARA QUE APAREZCA EL LOADING
                oTorneoModel.IsLoading = true;

                oTorneoModel.IsLoading = false;
            });
        }

        public async void listarJugadoresPorAño()
        {
            // PARA QUE APAREZCA EL LOADING
            oTorneoModel.IsLoading = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            obtenerURLGetJugadoresPorAño = App.Current.Resources["GetJugadoresPorAño"].ToString();
            listaApi = await GenericMetodos.GetAll<JugadoresPorAñoCLS>(obtenerURLGetJugadoresPorAño + "/?idtorneo=" + Settings.IdTorneo + "&num=" + 1);
            oTorneoModel.TotalJugadores = listaApi.Sum(x => x.total);
            //listaApi = await GenericMetodos.GetAll<JugadorCLS>(obtenerURLGetJugador + "/?idtorneo=" + Settings.IdTorneo);

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            obtenerURLGetEquipo = App.Current.Resources["GetEquipo"].ToString();
            listaEquipos = await GenericMetodos.GetAll<EquipoCLS>(obtenerURLGetEquipo + "/?idtorneo=" + Settings.IdTorneo + "&num=" + 1);
            listaEquipos.Insert(0, new EquipoCLS { idequipo = 0, nombre = "TODOS" });

            oTorneoModel.listaEquipos = listaEquipos.Select(p => p.nombre).ToList();

            oTorneoModel.listaJugadoresPorAño = listaApi;
            oTorneoModel.IsLoading = false;
            listaApi = oTorneoModel.listaJugadoresPorAño;
        }

        private async void pickerEquipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string itemSeleccionado = oTorneoModel.nombreEquipoModel;
            if (itemSeleccionado == "TODOS")
            {
                listaApi = await GenericMetodos.GetAll<JugadoresPorAñoCLS>(obtenerURLGetJugadoresPorAño + "/?idtorneo=" + Settings.IdTorneo + "&num=" + 1);
                oTorneoModel.listaJugadoresPorAño = listaApi;
                oTorneoModel.TotalJugadores = listaApi.Sum(x => x.total);
            }
            else
            {
                var equiposeleccionado = listaEquipos.Where(x => x.nombre == itemSeleccionado).First().idequipo;
                listaApi = await GenericMetodos.GetAll<JugadoresPorAñoCLS>(obtenerURLGetJugadoresPorAño + "/?idtorneo=" + equiposeleccionado + "&num=" + 2);
                oTorneoModel.listaJugadoresPorAño = listaApi;
                oTorneoModel.TotalJugadores = listaApi.Sum(x => x.total);
            }
        }
    }
}
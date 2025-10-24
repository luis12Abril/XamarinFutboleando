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
    public partial class Posiciones : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static Jugadores instance;

        public EquipoModel oEquipoModel { get; set; }

        //private List<EquipoCLS> listaEquipo;      aqui ira JornadasCLS

        private List<EquipoCLS> listaApi;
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


        public Posiciones()
        {
            InitializeComponent();

            oEquipoModel = new EquipoModel();
            oEquipoModel.listaEquipoModel = new List<EquipoCLS>();
            tituloPagina = "TABLA DE POSICIONES";
            BindingContext = this;
            listarPosiciones();

            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstEquipo.Command = new Command(() =>
            {              
                // PARA QUE APAREZCA EL LOADING
                oEquipoModel.IsLoadingEquipoModel = true;
                listarPosiciones();     // AQUI NO QUIERO QUE ME REFRESQUE JUGADORES PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
                oEquipoModel.IsLoadingEquipoModel = false;
            });
        }

        public async void listarPosiciones()
        {
            // PARA QUE APAREZCA EL LOADING
            oEquipoModel.IsLoadingEquipoModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetEquipo = App.Current.Resources["GetEquipo"].ToString();
            listaApi = await GenericMetodos.GetAll<EquipoCLS>(obtenerURLGetEquipo + "/?idtorneo=" + Settings.IdTorneo + "&num=" + 2);
            //Get<UsuarioCLS>(obtenerURLGetUsuario + "/?usuario=" + usuario + "&contra=" + contracifrada);

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS (pendiente aqui va las jornadas
            //string obtenerURLGetEquipo = App.Current.Resources["GetEquipo"].ToString();
            //listaEquipo = await GenericMetodos.GetAll<EquipoCLS>(obtenerURLGetEquipo + "/?idtorneo=" + Settings.IdTorneo);
            //listaEquipo.Insert(0, new EquipoCLS { idequipo = 0, nombre = "TODOS" });

            //oEquipoModel.listaEquipoModel = listaEquipo.Select(p => p.nombre).ToList();

            oEquipoModel.listaEquipoModel = listaApi;
            listaApi = oEquipoModel.listaEquipoModel;
            oEquipoModel.IsLoadingEquipoModel = false;
        }

    }
}
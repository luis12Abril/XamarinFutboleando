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
    public partial class VerMasEquipos : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static VerMasEquipos instance;

        public EquipoModel oEquipoModel { get; set; }

        private List<JuegosdelEquipoCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static VerMasEquipos GetInstance()
        {
            if (instance == null)
            {
                return new VerMasEquipos(1,"");
            }
            else
            {
                return instance;
            }
        }

        public VerMasEquipos(int idequipo, string nombre)
        {
            InitializeComponent();

            oEquipoModel = new EquipoModel();
            oEquipoModel.listaJuegosdelEquipoModel = new List<JuegosdelEquipoCLS>();
            tituloPagina = nombre;
            BindingContext = this;
            listarJuegosEquipo(idequipo);

            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstJuegosEquipo.Command = new Command(() =>
            {
                // listarVisitas();     // AQUI NO QUIERO QUE ME REFRESQUE JUGADORES PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
                // PARA QUE APAREZCA EL LOADING
                oEquipoModel.IsLoadingEquipoModel = true;

                oEquipoModel.IsLoadingEquipoModel = false;
            });
        }

        public async void listarJuegosEquipo(int idequipo)
        {
            // PARA QUE APAREZCA EL LOADING
            oEquipoModel.IsLoadingEquipoModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetJuegosEquipo = App.Current.Resources["GetJuegosdelEquipo"].ToString();
            listaApi = await GenericMetodos.GetAll<JuegosdelEquipoCLS>(obtenerURLGetJuegosEquipo + "/?idtorneo=" + Settings.IdTorneo + "&idequipo=" + idequipo);

            oEquipoModel.listaJuegosdelEquipoModel = listaApi;
            oEquipoModel.IsLoadingEquipoModel = false;
            listaApi = oEquipoModel.listaJuegosdelEquipoModel;


        }
    }
}
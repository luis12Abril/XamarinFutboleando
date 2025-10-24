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
    public partial class ListaVisitaTorneo : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static ListaVisitaTorneo instance;

        public TorneoModel oTorneoModel { get; set; }
        public List<TorneoCLS> listaTorneo { get; set; }
        public List<TorneoCLS> listaVisitas { get; set; }


        private List<TorneoCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static ListaVisitaTorneo GetInstance()
        {
            if (instance == null)
            {
                return new ListaVisitaTorneo();
            }
            else
            {
                return instance;
            }
        }

        public ListaVisitaTorneo()
        {
            InitializeComponent();

            oTorneoModel = new TorneoModel();
            oTorneoModel.listaTorneo = new List<TorneoCLS>();
            BindingContext = this;
            tituloPagina = "VISITAS A TORNEOS EN WEB Y APP";
            listarVisitasTorneo();

            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstTorneo.Command = new Command(() =>
            {
                // listarVisitas();     // AQUI NO QUIERO QUE ME REFRESQUE LISTAR VISITAS PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
                // PARA QUE APAREZCA EL LOADING
                oTorneoModel.IsLoading = true;

                oTorneoModel.IsLoading = false;
            });

        }


        public async void listarVisitasTorneo()
        {
            // PARA QUE APAREZCA EL LOADING
            oTorneoModel.IsLoading = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetTorneo = App.Current.Resources["GetTorneo"].ToString();
            listaApi = await GenericMetodos.GetAll<TorneoCLS>(obtenerURLGetTorneo);


            oTorneoModel.TotalVisitasTorneoWeb = listaApi.Select(p => p.visitasweb).Sum();
            oTorneoModel.TotalVisitasTorneoApp = listaApi.Select(p => p.visitasapp).Sum();

            oTorneoModel.listaTorneo = listaApi;
            oTorneoModel.IsLoading = false;
            listaApi = oTorneoModel.listaTorneo;
        }


    }
}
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
    public partial class Comunicados : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static Comunicados instance;

        public ComunicadoModel oComunicadoModel { get; set; }

        //private List<ComunicadoCLS> listaEquipo;

        private List<ComunicadoCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static Comunicados GetInstance()
        {
            if (instance == null)
            {
                return new Comunicados();
            }
            else
            {
                return instance;
            }
        }

        public Comunicados()
        {
            InitializeComponent();

            oComunicadoModel = new ComunicadoModel();
            oComunicadoModel.listaComunicadoModel = new List<ComunicadoCLS>();
            tituloPagina = "COMUNICADOS";
            BindingContext = this;
            listarComunicado();

            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstComunicado.Command = new Command(() =>
            {               
                // PARA QUE APAREZCA EL LOADING
                oComunicadoModel.IsLoadingComunicadosModel = true;
                listarComunicado();     // AQUI NO QUIERO QUE ME REFRESQUE JUGADORES PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
                oComunicadoModel.IsLoadingComunicadosModel = false;
            });

        }

        public async void listarComunicado()
        {
            // PARA QUE APAREZCA EL LOADING
            oComunicadoModel.IsLoadingComunicadosModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetComunicado = App.Current.Resources["GetComunicado"].ToString();
            listaApi = await GenericMetodos.GetAll<ComunicadoCLS>(obtenerURLGetComunicado + "/?idtorneo=" + Settings.IdTorneo);


            oComunicadoModel.listaComunicadoModel = listaApi;
            listaApi = oComunicadoModel.listaComunicadoModel;
            oComunicadoModel.IsLoadingComunicadosModel = false;
        }

        private void btnVerMasComunicado_Clicked(object sender, EventArgs e)
        {

        }
    }
}
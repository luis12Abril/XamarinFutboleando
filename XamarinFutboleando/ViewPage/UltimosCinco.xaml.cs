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
    public partial class UltimosCinco : ContentPage
    {
        public UltimosCincoModel oUltimosCincoModel { get; set; }
        public string tituloPagina { get; set; }
        private List<UltimosCincoCLS> listaApi;

        public UltimosCinco()
        {
            InitializeComponent();

            oUltimosCincoModel = new UltimosCincoModel();
            oUltimosCincoModel.listaUltimosCincoModel = new List<UltimosCincoCLS>();
            tituloPagina = "ULTIMOS CINCO JUEGOS";

            listarUltimosCincoPagina();
            BindingContext = this;

            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstUltimosCinco.Command = new Command(() =>
            {
                // PARA QUE APAREZCA EL LOADING
                oUltimosCincoModel.IsLoadingUltimosCincoModel = true;
                listarUltimosCincoPagina();     // AQUI NO QUIERO QUE ME REFRESQUE JUGADORES PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
                oUltimosCincoModel.IsLoadingUltimosCincoModel = false;
            });

        }

        public async void listarUltimosCincoPagina()
        {
            // PARA QUE APAREZCA EL LOADING
            oUltimosCincoModel.IsLoadingUltimosCincoModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetUltimosCinco = App.Current.Resources["GetUltimosCinco"].ToString();
            listaApi = await GenericMetodos.GetAll<UltimosCincoCLS>(obtenerURLGetUltimosCinco + "/?idtorneo=" + Settings.IdTorneo);

            oUltimosCincoModel.listaUltimosCincoModel = listaApi;
            listaApi = oUltimosCincoModel.listaUltimosCincoModel;

            // PARA QUITAR EL LOADING
            oUltimosCincoModel.IsLoadingUltimosCincoModel = false;
        }


    }
}
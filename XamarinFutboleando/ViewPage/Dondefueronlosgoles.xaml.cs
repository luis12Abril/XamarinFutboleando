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
    public partial class Dondefueronlosgoles : ContentPage
    {

        public DondefueronlosgolesModel oDondefueronlosgolesModel { get; set; }

        private List<DondefueronlosgolesCLS> listaApi;
        public string tituloPagina { get; set; }

        public Dondefueronlosgoles(int idjugador, string nombre)
        {
            InitializeComponent();

            oDondefueronlosgolesModel = new DondefueronlosgolesModel();
            oDondefueronlosgolesModel.listaDondefueronlosgolesModel = new List<DondefueronlosgolesCLS>();
            tituloPagina = nombre;
            BindingContext = this;
            listarDondefueronlosgoles(idjugador);


            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstDondefueronlosgoles.Command = new Command(() =>
            {
                // PARA QUE APAREZCA EL LOADING
                oDondefueronlosgolesModel.IsLoadingDondefueronlosgolesModel = true;
                //listarDondefueronlosgoles(int idjugador);     // AQUI NO QUIERO QUE ME REFRESQUE DONDEFUERONLOSGOLES 
                oDondefueronlosgolesModel.IsLoadingDondefueronlosgolesModel = false;
            });

        }

        public async void listarDondefueronlosgoles(int idjugador)
        {
            // PARA QUE APAREZCA EL LOADING
            oDondefueronlosgolesModel.IsLoadingDondefueronlosgolesModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetDondefueronlosgoles = App.Current.Resources["GetDondefueronlosgoles"].ToString();
            listaApi = await GenericMetodos.GetAll<DondefueronlosgolesCLS>(obtenerURLGetDondefueronlosgoles + "/?idjugador=" + idjugador);

            oDondefueronlosgolesModel.listaDondefueronlosgolesModel = listaApi;
            oDondefueronlosgolesModel.IsLoadingDondefueronlosgolesModel = false;
            listaApi = oDondefueronlosgolesModel.listaDondefueronlosgolesModel;


        }


    }
}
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
    public partial class Detalle : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static Detalle instance;
        public PublicidadModel oPublicidadModel { get; set; }

        private List<PublicidadCLS> listaApi;

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static Detalle GetInstance()
        {
            if (instance == null)
            {
                return new Detalle();
            }
            else
            {
                return instance;
            }
        }

        public Detalle()
        {
            InitializeComponent();

            oPublicidadModel = new PublicidadModel();
            oPublicidadModel.listaPublicidadModel = new List<PublicidadCLS>();
            //tituloPagina = "EQUIPOS";
            BindingContext = this;
            listarPublicidad();

            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstPublicidad.Command = new Command(() =>
            {
                // listarVisitas();     // AQUI NO QUIERO QUE ME REFRESQUE JUGADORES PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
                // PARA QUE APAREZCA EL LOADING
                oPublicidadModel.IsLoadingModel = true;

                oPublicidadModel.IsLoadingModel = false;
            });
        }

        public async void listarPublicidad()
        {
            // PARA QUE APAREZCA EL LOADING
            oPublicidadModel.IsLoadingModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetPublicidad = App.Current.Resources["GetPublicidad"].ToString();
            listaApi = await GenericMetodos.GetAll<PublicidadCLS>(obtenerURLGetPublicidad + "/?idtorneo=" + Settings.IdTorneo );


            // EN LISTAAPI LE PONGO A TODOS LA PROPIEDAD FOTOLISTVIEW EL NOFOTO.PNG, ESTO ES PARA DE ENTRADA TODOS TENGAN EL NOFOTO
            foreach (PublicidadCLS item in listaApi)
            {
                item.fotopublicidad = ImageSource.FromFile("futboleando.png");
            }

            // Y AQUI AL QUE EN LA PROPIEDAD FOTO, TENGA ALGUN VALOR LE ASIGNO A LA PROPIEDAD FOTOLISTVIEW EL VALOR DE LA FOTO A MOSTRAR
            foreach (PublicidadCLS item in listaApi.Where(p => p.foto != ""))
            {
                string convertFoto = item.foto.Replace("data:image/jpeg;base64,", string.Empty);
                convertFoto = convertFoto.Replace("data:image/jpg;base64,", string.Empty);
                convertFoto = convertFoto.Replace("data:image/png;base64,", string.Empty);
                item.fotopublicidad = GenericMetodos.convertirBase64AImageSource(convertFoto);
                //await DisplayAlert("foto", item.fotequipo, "cancel");
            }


            oPublicidadModel.listaPublicidadModel = listaApi;
            oPublicidadModel.IsLoadingModel = false;
            listaApi = oPublicidadModel.listaPublicidadModel;


        }

    }
}
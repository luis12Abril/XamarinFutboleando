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
using Plugin.Media;
using Plugin.Media.Abstractions;

namespace XamarinFutboleando.ViewPage
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GrabarFoto : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static GrabarFoto instance;

        public MediaFile oMediaFile;
        public FotoEquipoCLS oFotoEquipoCLS { get; set; } = new FotoEquipoCLS();
        public FotoEquipoModel oFotoEquipoModel { get; set; } = new FotoEquipoModel();

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static GrabarFoto GetInstance()
        {
            if (instance == null)
            {
                return new GrabarFoto();
            }
            else
            {
                return instance;
            }
        }

        public GrabarFoto()
        {
            InitializeComponent();
            oFotoEquipoModel.Imagen = null;
            BindingContext = this;
        }

        private async void btnGuardarFoto_Clicked(object sender, EventArgs e)
        {
            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetGrabarFoto = App.Current.Resources["GetFotoEquipo"].ToString();



            if (oMediaFile != null)
            {
                oFotoEquipoCLS.foto = GenericMetodos.convertirMediaFileAImageABase64(oMediaFile);
                oFotoEquipoCLS.idequipo = int.Parse(lblIdEquipo.Text);

            }

            int rpta = await GenericMetodos.Post<FotoEquipoCLS>(obtenerURLGetGrabarFoto, oFotoEquipoCLS);

            if (rpta == 0)
            {
                await DisplayAlert("Error", "Ocurrio un error en la BD", "Aceptar");
            }
            else
            {
                await DisplayAlert("Aviso", "OK, FOTO GUARDADA", "Aceptar");
            }


        }

        private async void tabPreviewImage_Tapped(object sender, EventArgs e)
        {
            // INICIALIZO LA CAMARA
            await CrossMedia.Current.Initialize();

            string opcionSeleccionada = await DisplayActionSheet("Seleccione una opción", "Cerrar", null, "Galeria", "Camara");

            switch (opcionSeleccionada)
            {
                // EN EL CASO DE QUE ELIJO UNA FOTO DE LA GALERIA
                case "Galeria":
                    oMediaFile = await CrossMedia.Current.PickPhotoAsync();
                    break;
                // EN EL CASO DE QUE ME TOMO UNA FOTO Y LA SUBO
                case "Camara":
                    await CrossMedia.Current.TakePhotoAsync(new StoreCameraMediaOptions
                    {
                        Directory = "Pictures",
                        Name = "FotoXamarin.jpg",
                        PhotoSize = PhotoSize.Small
                    });
                    break;
                // ESTO ES EN EL CASO DE QUE NO SELECCIONE NINGUNA OPCION
                default:
                    oMediaFile = null;
                    break;
            }

            if (oMediaFile != null)
            {
                oFotoEquipoModel.Imagen = GenericMetodos.convertirMediaFileAImageSource(oMediaFile);
            }


            //await DisplayAlert("Alerta", opcionSeleccionada, "Cancelar");
        }
    }
}
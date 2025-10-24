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
    public partial class Equipos : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static Equipos instance;

        public EquipoModel oEquipoModel { get; set; }

        private List<EquipoCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static Equipos GetInstance()
        {
            if (instance == null)
            {
                return new Equipos();
            }
            else
            {
                return instance;
            }
        }

        public Equipos()
        {
            //InitializeComponent();

            oEquipoModel = new EquipoModel();
            oEquipoModel.listaEquipoModel = new List<EquipoCLS>();
            tituloPagina = "EQUIPOS";

            listarEquiposPagina();
            BindingContext = this;
                    
            InitializeComponent();

            //AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            refreshEquipo.Command = new Command(() =>
            {
                // PARA QUE APAREZCA EL LOADING
                oEquipoModel.IsLoadingEquipoPralModel = true;
                //listarEquiposPagina();     // AQUI NO QUIERO QUE ME REFRESQUE JUGADORES PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO

                // PARA QUE DESAPAREZCA EL LOADING
                oEquipoModel.IsLoadingEquipoPralModel = false;
            });
        }

        public async void listarEquiposPagina()
        {
            // PARA QUE APAREZCA EL LOADING
            oEquipoModel.IsLoadingEquipoPralModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetEquipo = App.Current.Resources["GetEquipo"].ToString();
            listaApi = await GenericMetodos.GetAll<EquipoCLS>(obtenerURLGetEquipo + "/?idtorneo=" + Settings.IdTorneo + "&num=" + 3);

            // EN LISTAAPI LE PONGO A TODOS LA PROPIEDAD FOTOLISTVIEW EL NOFOTO.PNG, ESTO ES PARA DE ENTRADA TODOS TENGAN EL NOFOTO
            foreach (EquipoCLS item in listaApi)
            {
                item.fotolistview = ImageSource.FromFile("futbol.png");
            }

            // Y AQUI AL QUE EN LA PROPIEDAD FOTO, TENGA ALGUN VALOR LE ASIGNO A LA PROPIEDAD FOTOLISTVIEW EL VALOR DE LA FOTO A MOSTRAR
            foreach (EquipoCLS item in listaApi.Where(p => p.fotequipo != ""))
            {
                string convertFoto = item.fotequipo.Replace("data:image/jpeg;base64,", string.Empty);
                convertFoto = convertFoto.Replace("data:image/jpg;base64,", string.Empty);
                convertFoto = convertFoto.Replace("data:image/png;base64,", string.Empty);
                convertFoto = convertFoto.Replace("data:image/gif;base64,", string.Empty);

                item.fotolistview = GenericMetodos.convertirBase64AImageSource(convertFoto);
                //await DisplayAlert("foto", item.fotequipo, "cancel");
            }


            oEquipoModel.listaEquipoModel = listaApi;         
            listaApi = oEquipoModel.listaEquipoModel;

            // PARA QUITAR EL LOADING
            oEquipoModel.IsLoadingEquipoPralModel = false;
        }

        private void btnVerMas_Clicked(object sender, EventArgs e)
        {
            Button oButton = sender as Button;
            EquipoCLS oEquipoCLS = oButton.BindingContext as EquipoCLS;
            //DisplayAlert("IdEquipo + Nombre", oEquipoCLS.idequipo.ToString() + " / " + oEquipoCLS.nombre, "Cancelar");
            App.ParaNavegar.PushAsync(new VerMasEquipos(oEquipoCLS.idequipo, oEquipoCLS.nombre));
        }
    }
}
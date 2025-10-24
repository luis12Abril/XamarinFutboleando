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
    public partial class Juegos : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static Juegos instance;

        public JuegosModel oJuegosModel { get; set; }

        private List<JornadaCLS> listaJornada;

        private List<JuegosdelEquipoCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static Juegos GetInstance()
        {
            if (instance == null)
            {
                return new Juegos();
            }
            else
            {
                return instance;
            }
        }

        public Juegos()
        {
            InitializeComponent();

            oJuegosModel = new JuegosModel();
            oJuegosModel.listaJuegosdelTorneoModel = new List<JuegosdelEquipoCLS>();
            tituloPagina = "JUEGOS DEL TORNEO";
            BindingContext = this;
            listarJuegos();

            //// AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstJuegos.Command = new Command(() =>
            {
                // PARA QUE APAREZCA EL LOADING
                oJuegosModel.IsLoadingJuegosModel = true;

                //listarJuegos();     // AQUI SI QUIERO QUE ME REFRESQUE EL JUEGO SOLO POR EL TEMA DE QUE HAY COMENTARIOS NUEVOS

                oJuegosModel.IsLoadingJuegosModel = false;
            });
        }

        public async void listarJuegos()
        {
            // PARA QUE APAREZCA EL LOADING
            oJuegosModel.IsLoadingJuegosModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetJuegosdelEquipo = App.Current.Resources["GetJuegosdelEquipo"].ToString();
            listaApi = await GenericMetodos.GetAll<JuegosdelEquipoCLS>(obtenerURLGetJuegosdelEquipo + "/?idtorneo=" + Settings.IdTorneo);

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetJornada = App.Current.Resources["GetJornada"].ToString();
            listaJornada = await GenericMetodos.GetAll<JornadaCLS>(obtenerURLGetJornada + "/?idtorneo=" + Settings.IdTorneo);
            listaJornada.Insert(0, new JornadaCLS { idjornada = 0, nombre = "TODOS" });

            oJuegosModel.listaJornadaModel = listaJornada.Select(p => p.nombre).ToList();

            oJuegosModel.listaJuegosdelTorneoModel = listaApi;
            listaApi = oJuegosModel.listaJuegosdelTorneoModel;
            oJuegosModel.IsLoadingJuegosModel = false;
        }

        private void pickerJornada_SelectedIndexChanged(object sender, EventArgs e)
        {
            string itemSeleccionado = oJuegosModel.nombreJornadaModel;
            if (itemSeleccionado == "TODOS")
            {
                oJuegosModel.listaJuegosdelTorneoModel = listaApi;
            }
            else
            {
                oJuegosModel.listaJuegosdelTorneoModel = listaApi.Where(p => p.nombrejornada == itemSeleccionado).ToList();
            }

        }

        private void btnVerMas_Clicked(object sender, EventArgs e)
        {
            {
                Button oButton = sender as Button;
                JuegosdelEquipoCLS oJuegosdelEquipoCLS = oButton.BindingContext as JuegosdelEquipoCLS;
                //DisplayAlert("IdJuego + Equipo1", oJuegosdelEquipoCLS.idjuego.ToString() + " / " + oJuegosdelEquipoCLS.equipo1, "Cancelar");
                App.ParaNavegar.PushAsync(new JuegoDetalle(oJuegosdelEquipoCLS));
            }
        }
    }
}
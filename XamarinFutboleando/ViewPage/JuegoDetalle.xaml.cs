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
    public partial class JuegoDetalle : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static JuegoDetalle instance;
        public JuegoDetalleModel oJuegoDetalleModel { get; set; }
        private List<GolesdelJuegoCLS> listaApi;
        private ComentarioCLS oComentarioCLS { get; set; }
        private int idjuego = 0;

        private List<ComentarioCLS> listaComentario;

        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static JuegoDetalle GetInstance()
        {
            if (instance == null)
            {
                return new JuegoDetalle(new JuegosdelEquipoCLS());
            }
            else
            {
                return instance;
            }
        }

        public JuegoDetalle(JuegosdelEquipoCLS oJuegosdelEquipoCLS)
        {
            InitializeComponent();
           

            oJuegoDetalleModel = new JuegoDetalleModel();
            //oEquipoModel.listaJuegosdelEquipoModel = new List<JuegosdelEquipoCLS>();

            oComentarioCLS = new ComentarioCLS();
            oComentarioCLS.idjuego = oJuegosdelEquipoCLS.idjuego;
            oComentarioCLS.idusuario = Settings.IdUsuario;


            oJuegoDetalleModel.partidoDetalleModel = oJuegosdelEquipoCLS;
            tituloPagina = oJuegosdelEquipoCLS.equipo1 + " vs " + oJuegosdelEquipoCLS.equipo2;

            listarJuegoDetalle();
            BindingContext = this;


            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstJuegoDetalle.Command = new Command(() =>
            {
                // PARA QUE APAREZCA EL LOADING
                oJuegoDetalleModel.IsLoadingJuegoDetalleModel = true;
                listarJuegoDetalle();     // AQUI SI QUIERO QUE ME REFRESQUE EL JUEGO SOLO POR EL TEMA DE QUE HAY COMENTARIOS NUEVOS
                oJuegoDetalleModel.IsLoadingJuegoDetalleModel = false;
            });

        }

        public async void listarJuegoDetalle()
        {
            // PARA QUE APAREZCA EL LOADING
            oJuegoDetalleModel.IsLoadingJuegoDetalleModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetGolesdelJuego = App.Current.Resources["GetGolesdelJuego"].ToString();
            idjuego = oJuegoDetalleModel.partidoDetalleModel.idjuego;
            int idequipo = oJuegoDetalleModel.partidoDetalleModel.idequipo01;
            listaApi = await GenericMetodos.GetAll<GolesdelJuegoCLS>(obtenerURLGetGolesdelJuego + "/?idjuego=" + idjuego + "&idequipo=" + idequipo);
            oJuegoDetalleModel.listaGolesdelJuegoE01Model = listaApi;

            idequipo = oJuegoDetalleModel.partidoDetalleModel.idequipo02;
            listaApi = await GenericMetodos.GetAll<GolesdelJuegoCLS>(obtenerURLGetGolesdelJuego + "/?idjuego=" + idjuego + "&idequipo=" + idequipo);
            oJuegoDetalleModel.listaGolesdelJuegoE02Model = listaApi;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetComentario = App.Current.Resources["GetComentario"].ToString();
            //listaEquipo = await GenericMetodos.GetAll<EquipoCLS>(obtenerURLGetEquipo + "/?idtorneo=" + Settings.IdTorneo);
            // num = 1 SOLO SIRVE PARA INDICAR QUE EL GET ME REGRESE UNA LISTA, ES PARA DIFERENCIAR EL GET EN EL CONTROLLER DE LA API
            listaComentario = await GenericMetodos.GetAll<ComentarioCLS>(obtenerURLGetComentario + "/?idjuego=" + idjuego  + "&num=" + 1);
            oJuegoDetalleModel.listaComentarioModel = listaComentario;
            // listaEquipo.Insert(0, new EquipoCLS { idequipo = 0, nombre = "TODOS" });

            oJuegoDetalleModel.IsLoadingJuegoDetalleModel = false;
            //listaApi = oJuegoDetalleModel.listaGolesdelJuegoE01Model;      //  NO SE PARA QUE LO REGRESO, VOY A INVESTIGAR
          
        }

        private async void btnEnviar_Clicked(object sender, EventArgs e)
        {

            if (oJuegoDetalleModel.comentarioModel.Trim() != string.Empty)
            {
                oComentarioCLS.comentario = oJuegoDetalleModel.comentarioModel;

                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                string obtenerURLGetComentario = App.Current.Resources["GetComentario"].ToString();

                int rpta = await GenericMetodos.Get<int>(obtenerURLGetComentario + "/?idjuego=" + idjuego);

                if (rpta >= 50)
                {
                    await DisplayAlert("Aviso", "Este juego ya tiene el máximo de comentarios permitidos", "Aceptar");                  
                }
                else
                {
                    rpta = await GenericMetodos.Post<ComentarioCLS>(obtenerURLGetComentario, oComentarioCLS);
                    if (rpta == 0)
                    {
                        await DisplayAlert("Error", "Ocurrio un error en la BD", "Aceptar");                    
                    }

                    oJuegoDetalleModel.comentarioModel = "";
                    // num = 1 SOLO SIRVE PARA INDICAR QUE EL GET ME REGRESE UNA LISTA, ES PARA DIFERENCIAR EL GET EN EL CONTROLLER DE LA API
                    listaComentario = await GenericMetodos.GetAll<ComentarioCLS>(obtenerURLGetComentario + "/?idjuego=" + idjuego + "&num=" + 1);
                    oJuegoDetalleModel.listaComentarioModel = listaComentario;
                }

            }

        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;
using XamarinFutboleando.ViewPage;

namespace XamarinFutboleando
{
    public partial class MainPage : ContentPage
    {
        public UsuarioCLS oUsuarioCLS { get; set; } = new UsuarioCLS();
        public bool recordarcontra { get; set; } = true;
        public MainPage()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private void btnRegistrarse_Clicked(object sender, EventArgs e)
        {
            // PROBAR CON LA OTRA FORMA DE NAVEGAR Y REGREGAR CON EL BOTON VOLVER
            //Navigation.PushAsync(new RegistrarUsuario());
            Application.Current.MainPage = new RegistrarUsuario();
        }

        private async void btnIngresar_Clicked(object sender, EventArgs e)
        {
            ErrorCLS oErrorCLS = GenericMetodos.validarObligatoriosenGrid(contenedorLogin);
            if (oErrorCLS.exito == false)
            {
                await DisplayAlert("Aviso", oErrorCLS.mensaje, "Aceptar");
                return;
            }


            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetUsuario = App.Current.Resources["GetUsuario"].ToString();

            string usuario = oUsuarioCLS.nombreusuario;
            string contra = oUsuarioCLS.contra;
            string contracifrada = GenericMetodos.cifrarCadena(contra);

            // ESTA LLAMADA ES PARA VER SI EL USUARIO y LA CONTRASEÑA SE CORRESPONDEN
            string url = obtenerURLGetUsuario + "/?usuario=" + usuario + "&contra=" + contracifrada + "&num=" + 1;
           
            UsuarioCLS oUsu = await GenericMetodos.Get<UsuarioCLS>(obtenerURLGetUsuario + "/?usuario=" + usuario + "&contra=" + contracifrada + "&num=" + 1);
             
            
            if (oUsu.idusuario != 0)
            {
                // AQUI ESTOY DANDOLE VALOR A LAS VARIABLES GLOBALES O LAS QUE QUEDARAN EN LA MEMORIA DEL TELEFONO
                Settings.IdUsuario = oUsu.idusuario;
                Settings.IdTipoUsuario = oUsu.idtipousuario;
                //Settings.IdTorneo = 9;      // ESTE VALOR LO VOY A SACAR DE UN COMBO DESPUES
                //Settings.NombreTorneo = "MASTER ORO DE LA LIGA DE LOS MIERCOLES";      // ESTE VALOR LO VOY A SACAR DE UN COMBO DESPUES
                Settings.RecordarContra = recordarcontra;
                Settings.NombreUsuario = usuario;
                // ESTA VARIABLE LA VOY A USAR PARA LA OPCION DE PROGRAMACION DE ARBITROS
                Settings.Idarbitrocolegio = oUsu.idarbitrocolegio;

                // ESTE NO PONE LA FLECHITA PARA ATRAS 
                // Application.Current.MainPage = new MaestroDetalle();     AL LOGUEARME IRE A SELECCIONAR EL TORNEO QUE QUIERO VER
                Application.Current.MainPage = new SeleccionarTorneo();

                // SI ES 5 ES UN PRESIDENTE Y DEBO SABER EL IDCOLEGIO
                if(Settings.IdTipoUsuario == 5)
                {
                    Settings.IdColegio = oUsu.idarbitrocolegio;     // AQUI SE GUARDA EL ID DEL COLEGIO QUE ADMINISTRA ESTE USUARIO PRESIDENTE
                }               
            }
            else
            {
                Settings.IdUsuario = 0;
                Settings.IdTipoUsuario = 0;
                Settings.RecordarContra = false;
                Settings.NombreUsuario = "";
                Settings.Idarbitrocolegio = 0;
                Settings.IdColegio = 0;

                await DisplayAlert("Error", "El usuario y/o contraseña especificados son incorrectos", "Aceptar");
            }

        }
    }
}

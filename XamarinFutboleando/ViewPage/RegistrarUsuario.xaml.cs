using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.ViewPage
{
    [XamlCompilation(XamlCompilationOptions.Compile)]


    public partial class RegistrarUsuario : ContentPage
    {
        public string nombreusuarionuevo { get; set; }
        public string contraseña { get; set; }
        public bool recordarcontra { get; set; } = true;

        public UsuarioCLS oUsuarioCLS = new UsuarioCLS();
        public RegistrarUsuario()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private async void registrarUsuario_Clicked(object sender, EventArgs e)
        {
            ErrorCLS oErrorCLS = GenericMetodos.validarObligatoriosenGrid(contenedorRegistrarUsuario);
            if (oErrorCLS.exito == false)
            {
                await DisplayAlert("Aviso", oErrorCLS.mensaje, "Aceptar");
                return;
            }

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetUsuario = App.Current.Resources["GetUsuario"].ToString();

            string usuario = nombreusuarionuevo;
            string contra = contraseña;
            string contracifrada = GenericMetodos.cifrarCadena(contra);

            // ESTA LLAMADA ES PARA VER SI EL USUARIO ESTA O NO DADO DE ALTA
            int rpta = await GenericMetodos.GetExisteUsuario<int>(obtenerURLGetUsuario + "/?usuario=" + usuario );

            if (rpta == 0)  // SI ES 0, QUIERE DECIR QUE NO ESTA Y SE PUEDE DAR DE ALTA
            {              
                oUsuarioCLS.nombreusuario = usuario;
                oUsuarioCLS.contra = GenericMetodos.cifrarCadena(contra);

                int idUsuarioautogenerado = await GenericMetodos.Post(obtenerURLGetUsuario, oUsuarioCLS);
                if(idUsuarioautogenerado != 0)
                {
                    // AQUI ESTOY DANDOLE VALOR A LAS VARIABLES GLOBALES O LAS QUE QUEDARAN EN LA MEMORIA DEL TELEFONO
                    Settings.IdUsuario = idUsuarioautogenerado;
                    Settings.NombreUsuario = usuario;
                    Settings.IdTipoUsuario = 2;
                    Settings.IdTorneo = 0;
                    Settings.RecordarContra = recordarcontra;  

                    //ESTE NO PONE LA FLECHITA PARA ATRAS 
                    Application.Current.MainPage = new SeleccionarTorneo();
                }
                else
                {
                    await DisplayAlert("Error", "El usuario NO se pudo agregar", "Aceptar");
                }             
            }
            else
            {
                Settings.IdUsuario = 0;
                Settings.IdTipoUsuario = 0;
                Settings.RecordarContra = false;

                await DisplayAlert("Aviso", "El usuario YA esta dado de alta", "Aceptar");
            }

        }

        private void btnVolverLogin_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new MainPage();          
        }
    }
}
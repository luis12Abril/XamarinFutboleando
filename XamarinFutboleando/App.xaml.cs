using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using XamarinFutboleando.Generic;
using XamarinFutboleando.ViewPage;

namespace XamarinFutboleando
{
    public partial class App : Application
    {
        public static NavigationPage ParaNavegar { get; internal set; }
        public static MaestroDetalle CerrarMenu { get; internal set; }
        public App()
        {
            InitializeComponent();

            // AQUI LE INDICO QUE PAGINA ES LA QUE VA HA ARRANCAR (IMPORTANTE PONER EL new NavigationPage)
            //Settings.RecordarContra = false;       // ESTO LO VOY A QUITAR, ES TEMPORAL, SOLO ES PARA UNA PRUEBA


            if (Settings.RecordarContra == true)
            {
                // Application.Current.MainPage = new MaestroDetalle();     A DONDE VOY A IR PRIMERO ES A SELECCIONAR EL TORNEO QUE QUIERO VER
                Application.Current.MainPage = new SeleccionarTorneo();
            }
            else
            {
                // App.Current.MainPage = new MainPage();
                Application.Current.MainPage = new MainPage();              // SI ES FALSO ME VOY A MainPage() QUE ES LA PAGINA DEL LOGIN
            }
           
        }

        protected override void OnStart()
        {
            ////string nomusu = Settings.NombreUsuario;
            //if (Settings.RecordarContra == true)
            //{
            //    // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            //    string obtenerURLGetUsuario = App.Current.Resources["GetUsuario"].ToString();

            //    // ESTA LLAMADA ES PARA SUMARLE UNA VISITA MAS AL USUARIO QUE SE CONECTO
            //    int rptaSumarVisita = await GenericMetodos.GetSumaVisitaCelular(obtenerURLGetUsuario + "/" + Settings.IdUsuario);

            //}
        }

        protected override void OnSleep()
        {
        }

        protected override void OnResume()
        {
        }
    }
}

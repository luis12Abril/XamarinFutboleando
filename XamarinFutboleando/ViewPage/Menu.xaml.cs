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
    public partial class Menu : ContentPage
    {
        public List<MenuCLS> listaMenu { get; set; }
        public string nombreTorneo { get; set; }
        public Menu()
        {
            InitializeComponent();
            listaMenu = new List<MenuCLS>();
            listaMenu.Add(new MenuCLS { nombreicono = "ic_seleccionatorneo", nombreitem = "SELECCIONA EL TORNEO" });
            listaMenu.Add(new MenuCLS { nombreicono = "ic_losequipos", nombreitem = "EQUIPOS" });
            listaMenu.Add(new MenuCLS { nombreicono = "ic_losjugadores", nombreitem = "JUGADORES" });
            listaMenu.Add(new MenuCLS { nombreicono = "ic_juegossilbato", nombreitem = "JUEGOS" });
            listaMenu.Add(new MenuCLS { nombreicono = "ic_tabladeposiciones", nombreitem = "POSICIONES" });
            listaMenu.Add(new MenuCLS { nombreicono = "ic_tabladeposiciones", nombreitem = "ULTIMOS CINCO JUEGOS" });
            listaMenu.Add(new MenuCLS { nombreicono = "ic_copa", nombreitem = "GOLEADORES" });
            listaMenu.Add(new MenuCLS { nombreicono = "ic_comunicado2", nombreitem = "COMUNICADOS" });
            listaMenu.Add(new MenuCLS { nombreicono = "ic_pastel", nombreitem = "PROX. CUMPLEAÑEROS" });                            

            if (Settings.IdTipoUsuario == 1)
            {
                listaMenu.Add(new MenuCLS { nombreicono = "ic_ojo", nombreitem = "VISITAS A FUTBOLEANDO" });
                listaMenu.Add(new MenuCLS { nombreicono = "ic_ojo", nombreitem = "VISITAS A TORNEOS" });
            }

            listaMenu.Add(new MenuCLS { nombreicono = "ic_comunicado2", nombreitem = "JUGADORES POR AÑO" });
            listaMenu.Add(new MenuCLS { nombreicono = "ic_salirloguin", nombreitem = "VOLVER A LOGIN" });            

            if (Settings.IdTipoUsuario == 4 || Settings.IdTipoUsuario == 5)
            {
                listaMenu.Add(new MenuCLS { nombreicono = "", nombreitem = " " });
                listaMenu.Add(new MenuCLS { nombreicono = "ic_tabladeposiciones", nombreitem = "PROGRAMACION ARBITROS." });               
            }

            if (Settings.IdTipoUsuario == 1 || Settings.IdTipoUsuario == 2 || Settings.IdTipoUsuario == 3)
            {
                listaMenu.Add(new MenuCLS { nombreicono = "", nombreitem = " " });
                listaMenu.Add(new MenuCLS { nombreicono = "ic_tabladeposiciones", nombreitem = "PROGRAMACION ARBITROS" });
            }

            nombreTorneo = Settings.NombreTorneo;
           
            BindingContext = this;
        }

        private void lstMenu_ItemTapped(object sender, ItemTappedEventArgs e)
        {
            //  YA TENGO EN LA VARIABLE oMenuCLS TODO EL OBJETO DE LA FILA SELECCIONADA
            MenuCLS oMenuCLS = (MenuCLS)e.Item;
            //DisplayAlert("Aviso", oMenuCLS.nombreitem, "Cancelar");

            switch (oMenuCLS.nombreitem)
            {
                case "SELECCIONA EL TORNEO":
                    Application.Current.MainPage = new SeleccionarTorneo();
                    break;
                case "EQUIPOS":
                    App.ParaNavegar.PushAsync(new Equipos());
                    break;
                case "JUGADORES":
                    App.ParaNavegar.PushAsync(new Jugadores());
                    break;
                case "JUEGOS":
                    App.ParaNavegar.PushAsync(new Juegos());
                    break;
                case "POSICIONES":
                    App.ParaNavegar.PushAsync(new TabbedPagePosiciones());
                    break;
                case "ULTIMOS CINCO JUEGOS":
                    App.ParaNavegar.PushAsync(new UltimosCinco());
                    break;
                case "GOLEADORES":
                    App.ParaNavegar.PushAsync(new Goleadores());
                    break;
                case "COMUNICADOS":
                    App.ParaNavegar.PushAsync(new Comunicados());
                    break;
                case "PROX. CUMPLEAÑEROS":
                    App.ParaNavegar.PushAsync(new Cumpleañeros());
                    break;
                case "VISITAS A FUTBOLEANDO":
                    App.ParaNavegar.PushAsync(new ListaVisitas());
                    break;
                case "VISITAS A TORNEOS":
                    App.ParaNavegar.PushAsync(new ListaVisitaTorneo());
                    break;
                case "FOTO EQUIPO":
                    App.ParaNavegar.PushAsync(new GrabarFoto());
                    break;
                case "PROGRAMACION ARBITROS.":
                    App.ParaNavegar.PushAsync(new ProgramacionColegio());
                    break;
                case "PROGRAMACION ARBITROS":
                    App.ParaNavegar.PushAsync(new ProgramacionColegio123());
                    break;
                case "VOLVER A LOGIN":
                    App.Current.MainPage = new MainPage();
                    Settings.RecordarContra = false;
                    break;
                case "JUGADORES POR AÑO":
                    App.ParaNavegar.PushAsync(new ListaJugadoresPorAño());
                    break;
            }

            // CIERRA EL MENU
            App.CerrarMenu.IsPresented = false;
        }

        //private void CollectionMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    //  YA TENGO EN LA VARIABLE oMenuCLS TODO EL OBJETO DE LA FILA SELECCIONADA
        //    MenuCLS oMenuCLS = e.CurrentSelection[0] as MenuCLS;        //     (MenuCLS)e.Item;
        //    //DisplayAlert("Aviso", oMenuCLS.nombreitem, "Cancelar");

        //    switch (oMenuCLS.nombreitem)
        //    {
        //        case "SELECCIONA EL TORNEO":
        //            Application.Current.MainPage = new SeleccionarTorneo();
        //            break;
        //        case "EQUIPOS":
        //            App.ParaNavegar.PushAsync(new Equipos());
        //            break;
        //        case "JUGADORES":
        //            App.ParaNavegar.PushAsync(new Jugadores());
        //            break;
        //        case "JUEGOS":
        //            App.ParaNavegar.PushAsync(new Juegos());
        //            break;
        //        case "POSICIONES":
        //            App.ParaNavegar.PushAsync(new Posiciones());
        //            break;
        //        case "GOLEADORES":
        //            App.ParaNavegar.PushAsync(new Goleadores());
        //            break;
        //        case "COMUNICADOS":
        //            App.ParaNavegar.PushAsync(new Comunicados());
        //            break;
        //        case "PROX. CUMPLEAÑEROS":
        //            App.ParaNavegar.PushAsync(new Cumpleañeros());
        //            break;
        //        case "VISITAS A FUTBOLEANDO":
        //            App.ParaNavegar.PushAsync(new ListaVisitas());
        //            break;
        //        case "VISITAS A TORNEOS":
        //            App.ParaNavegar.PushAsync(new ListaVisitaTorneo());
        //            break;
        //        case "FOTO EQUIPO":
        //            App.ParaNavegar.PushAsync(new GrabarFoto());
        //            break;
        //        case "VOLVER A LOGIN":
        //            App.Current.MainPage = new MainPage();
        //            Settings.RecordarContra = false;
        //            break;
        //    }

        //    // CIERRA EL MENU
        //    App.CerrarMenu.IsPresented = false;
        //}
    }
}
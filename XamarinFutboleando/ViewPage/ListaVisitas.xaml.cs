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
    public partial class ListaVisitas : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static ListaVisitas instance;

        public UsuarioModel oUsuarioModel { get; set; }
        public List<UsuarioCLS> listaUsuario { get; set; }
        public List<UsuarioCLS> listaVisitas { get; set; }

        private List<TipoUsuarioCLS> listaTipoUsuario;

        private List<UsuarioCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static ListaVisitas GetInstance()
        {
            if (instance == null)
            {
                return new ListaVisitas();
            }
            else
            {
                return instance;
            }
        }



        public ListaVisitas()
        {
            InitializeComponent();

            oUsuarioModel = new UsuarioModel();
            oUsuarioModel.listaUsuario = new List<UsuarioCLS>();
            BindingContext = this;
            tituloPagina = "VISITAS A WEB Y APP";
            listarVisitas();

            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstUsuario.Command = new Command(() =>
            {
                // listarVisitas();     // AQUI NO QUIERO QUE ME REFRESQUE LISTAR VISITAS PORQUE SI HAY ALGO SELECCIONADO ME LO VUELVE A PONER COMO NUEVO
                // PARA QUE APAREZCA EL LOADING
                oUsuarioModel.IsLoading = true;

                oUsuarioModel.IsLoading = false;
            });
        }


        public async void listarVisitas()
        {
            // PARA QUE APAREZCA EL LOADING
            oUsuarioModel.IsLoading = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetUsuario = App.Current.Resources["GetUsuario"].ToString();
            listaApi = await GenericMetodos.GetAll<UsuarioCLS>(obtenerURLGetUsuario);

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetTipoUsuario = App.Current.Resources["GetTipoUsuario"].ToString();
            listaTipoUsuario = await GenericMetodos.GetAll<TipoUsuarioCLS>(obtenerURLGetTipoUsuario);
            listaTipoUsuario.Insert(0, new TipoUsuarioCLS { idtipousuario = 0, nombretipousuario = "TODOS" });

            oUsuarioModel.listaTipoUsuarioModel = listaTipoUsuario.Select(p => p.nombretipousuario).ToList();

            // EL WHERE LO TENGO POR NOMBRE PORQUE LA API NO REGRESA EL IDTIPOUSUARIO, LO PUEDOPONER PERO POR AHORA ASI ESTA BIEN
            oUsuarioModel.totalVisitasPc = listaApi.Where(p=> p.nombretipousuario != " Administrador Total").Select(p => p.visitaspc).Sum();
            oUsuarioModel.totalVisitasCel = listaApi.Where(p => p.nombretipousuario != " Administrador Total").Select(p => p.visitascel).Sum();

            //oUsuarioModel.totalVisitasPc = listaApi.Select(p => p.visitaspc).Sum();
            //oUsuarioModel.totalVisitasCel = listaApi.Select(p => p.visitascel).Sum();

            oUsuarioModel.listaUsuario = listaApi;
            oUsuarioModel.IsLoading = false;
            listaApi = oUsuarioModel.listaUsuario;
        }

        private void pickerTipoUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            string itemSeleccionado = oUsuarioModel.nombretipousuario;
            if (itemSeleccionado == "TODOS")
            {
                oUsuarioModel.listaUsuario = listaApi;

                oUsuarioModel.totalVisitasPc = listaApi.Where(p => p.nombretipousuario != " Administrador Total").Select(p => p.visitaspc).Sum();
                oUsuarioModel.totalVisitasCel = listaApi.Where(p => p.nombretipousuario != " Administrador Total").Select(p => p.visitascel).Sum();

                //oUsuarioModel.totalVisitasPc = listaApi.Select(p => p.visitaspc).Sum();
                //oUsuarioModel.totalVisitasCel = listaApi.Select(p => p.visitascel).Sum();
            }
            else
            {
                oUsuarioModel.listaUsuario = listaApi.Where(p => p.nombretipousuario == itemSeleccionado).ToList();
                oUsuarioModel.totalVisitasPc = oUsuarioModel.listaUsuario.Select(p => p.visitaspc).Sum();
                oUsuarioModel.totalVisitasCel = oUsuarioModel.listaUsuario.Select(p => p.visitascel).Sum();
            }
        }
    }
}
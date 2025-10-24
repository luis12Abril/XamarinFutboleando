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
    public partial class ProgramacionColegio : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static ProgramacionColegio instance;

        private List<ArbitroColegioCLS> listaArbitroColegio;       //lista de arbitros

        public ProgramacionColegioModel oProgramacionColegioModel { get; set; }

        private List<ProgramacionColegioCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static ProgramacionColegio GetInstance()
        {
            if (instance == null)
            {
                return new ProgramacionColegio();
            }
            else
            {
                return instance;
            }
        }


        public ProgramacionColegio()
        {
            InitializeComponent();
            instance = this;

            oProgramacionColegioModel = new ProgramacionColegioModel();
            oProgramacionColegioModel.listaProgramacionColegioModel = new List<ProgramacionColegioCLS>();
            tituloPagina = "PROGRAMACION DE ARBITROS";
            BindingContext = this;
            listarProgramacionColegio();

            // AQUI LE DIGO QUE ES LO QUE QUIERO REFRESCAR
            lstProgramacionColegio1.Command = new Command(() =>
            {
                // PARA QUE APAREZCA EL LOADING
                oProgramacionColegioModel.IsLoadingProgramacionColegioModel = true;

                //listarProgramacionColegio();     // AQUI SI QUIERO QUE ME REFRESQUE EL JUEGO SOLO POR EL TEMA DE QUE HAY COMENTARIOS NUEVOS

                oProgramacionColegioModel.IsLoadingProgramacionColegioModel = false;
            });

        }


        public async void listarProgramacionColegio()
        {
            // PARA QUE APAREZCA EL LOADING
            oProgramacionColegioModel.IsLoadingProgramacionColegioModel = true;

            // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
            string obtenerURLGetProgramacionColegio = App.Current.Resources["GetProgramacionColegio"].ToString();

            int idctipousuario = Settings.IdTipoUsuario;
            if (idctipousuario == 5)
            {               
                // SI ES UN PRESIDENTE LOS JUEGOS DE TODOS LOS ARBITROS QUE PERTENECEN A ESE COLEGIO
                listaApi = await GenericMetodos.GetAll<ProgramacionColegioCLS>(obtenerURLGetProgramacionColegio + "/?idarbitro=" + Settings.IdColegio + "&num=" + 1);
                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS           
                string obtenerURLGetArbitroColegio = App.Current.Resources["GetArbitroColegio"].ToString();
                listaArbitroColegio = await GenericMetodos.GetAll<ArbitroColegioCLS>(obtenerURLGetArbitroColegio + "/?id=" + Settings.Idarbitrocolegio + "&num=" + 1);
                listaArbitroColegio.Insert(0, new ArbitroColegioCLS { idarbitrocolegio = 0, nombreappaterno = "TODOS" });
            }
            else if (idctipousuario == 4)
            {
                // LA LISTA DEBE SER, SI ES 4 ARBITRO, TODOS LOS JUEGOS DE ESE ARBITRO
                listaApi = await GenericMetodos.GetAll<ProgramacionColegioCLS>(obtenerURLGetProgramacionColegio + "/?idarbitro=" + Settings.Idarbitrocolegio + "&num=" + 2);

                // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS           
                string obtenerURLGetArbitroColegio = App.Current.Resources["GetArbitroColegio"].ToString();
                listaArbitroColegio = await GenericMetodos.GetAll<ArbitroColegioCLS>(obtenerURLGetArbitroColegio + "/?id=" + Settings.Idarbitrocolegio + "&num=" + 2);
                listaArbitroColegio.Insert(0, new ArbitroColegioCLS { idarbitrocolegio = 0, nombreappaterno = "TODOS" });
            }                      

            oProgramacionColegioModel.listaArbitroModel = listaArbitroColegio.Select(p => p.nombreappaterno).ToList();

            oProgramacionColegioModel.listaProgramacionColegioModel = listaApi;
            listaApi = oProgramacionColegioModel.listaProgramacionColegioModel;
            oProgramacionColegioModel.IsLoadingProgramacionColegioModel = false;
        }

        private void pickerArbitro_SelectedIndexChanged(object sender, EventArgs e)
        {
            string itemSeleccionado = oProgramacionColegioModel.nombreArbitroModel;
            if (itemSeleccionado == "TODOS")
            {
                oProgramacionColegioModel.listaProgramacionColegioModel = listaApi;
            }
            else
            {
                oProgramacionColegioModel.listaProgramacionColegioModel = listaApi.Where(p => p.nombreappaterno == itemSeleccionado).ToList();
            }
        }

        private void Cedula_Clicked(object sender, EventArgs e)
        {
            Button oButton = sender as Button;
            ProgramacionColegioCLS oProgramacionColegioCLS = oButton.BindingContext as ProgramacionColegioCLS;
            //var idusuario = Settings.IdTipoUsuario;
            // ESTA CEDULA LA PUEDE EDITAR, EL ARBITRO DEL JUEGO, EL PRESIDENTE O EL ADMINISTRADOR TOTAL
            if (oProgramacionColegioCLS.idarbitrocolegio == Settings.Idarbitrocolegio || Settings.IdTipoUsuario == 1 || Settings.IdTipoUsuario == 5)
            {               
                App.ParaNavegar.PushAsync(new FrmProgramacionColegioCedula(oProgramacionColegioCLS));
            }
            else
            {
                //DisplayAlert("AVISO", "NO PUEDE MODIFICAR", "Cancelar");
            }
            //App.ParaNavegar.PushAsync(new VerMasEquipos(oEquipoCLS.idequipo, oEquipoCLS.nombre));
        }
    }
}
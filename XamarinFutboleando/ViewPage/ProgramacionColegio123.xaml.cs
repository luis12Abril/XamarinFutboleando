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
    public partial class ProgramacionColegio123 : ContentPage
    {
        // CREO PROPIEDAD STATICA DE CLASE Y LA VOY A LLAMAR instance ESTO ES PARA EL PATRON SINGLETON
        public static ProgramacionColegio123 instance;

        private List<ColegioCLS> listaColegio;       //lista de colegios

        public ProgramacionColegioModel oProgramacionColegioModel { get; set; }

        private List<ProgramacionColegioCLS> listaApi;
        public string tituloPagina { get; set; }

        // CREO UN METODO QUE ME DEVUELVE LA INSTANCIA
        public static ProgramacionColegio123 GetInstance()
        {
            if (instance == null)
            {
                return new ProgramacionColegio123();
            }
            else
            {
                return instance;
            }
        }
        public ProgramacionColegio123()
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
            string obtenerURLGetColegio = App.Current.Resources["GetColegio"].ToString();
            listaApi = await GenericMetodos.GetAll<ProgramacionColegioCLS>(obtenerURLGetProgramacionColegio);
            //listaApi = (List<ProgramacionColegioCLS>) listaApi.OrderBy(X => X.fjuegocolegio);
            listaColegio = await GenericMetodos.GetAll<ColegioCLS>(obtenerURLGetColegio);
            listaColegio.Insert(0, new ColegioCLS { idcolegio = 0, nombre = "TODOS" });

            oProgramacionColegioModel.listaColegioModel = listaColegio.Select(p => p.nombre).ToList();

            oProgramacionColegioModel.listaProgramacionColegioModel = listaApi;
            listaApi = oProgramacionColegioModel.listaProgramacionColegioModel;
            oProgramacionColegioModel.IsLoadingProgramacionColegioModel = false;
        }

        private void Cedula_Clicked(object sender, EventArgs e)
        {
            Button oButton = sender as Button;
            ProgramacionColegioCLS oProgramacionColegioCLS = oButton.BindingContext as ProgramacionColegioCLS;

            App.ParaNavegar.PushAsync(new ProgramacionColegioCedulaInvitado(oProgramacionColegioCLS));
        }

        private void pickerColegio_SelectedIndexChanged(object sender, EventArgs e)
        {
            string itemSeleccionado = oProgramacionColegioModel.nombreColegioModel;
            if (itemSeleccionado == "TODOS")
            {
                oProgramacionColegioModel.listaProgramacionColegioModel = listaApi;
            }
            else
            {
                oProgramacionColegioModel.listaProgramacionColegioModel = listaApi.Where(p => p.colegioarbitro == itemSeleccionado).ToList();
            }
        }
    }
}
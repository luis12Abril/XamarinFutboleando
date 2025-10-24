using System;
using System.Collections.Generic;
using Newtonsoft.Json;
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
    public partial class ProgramacionColegioCedulaInvitado : ContentPage
    {
        public string titulo { get; set; }
        public ProgramacionColegioModel oProgramacionColegioModel { get; set; }
        private string comentario = "";
        public ProgramacionColegioCedulaInvitado(ProgramacionColegioCLS oProgramacionColegioCLS)
        {
            InitializeComponent();

            oProgramacionColegioModel = new ProgramacionColegioModel();
            oProgramacionColegioModel.oProgramacionColegioCLS = oProgramacionColegioCLS;
            comentario = oProgramacionColegioModel.oProgramacionColegioCLS.comentario;

            titulo = "Cedula Arbitral";
            BindingContext = this;
        }

        private void btnRegresar_Clicked(object sender, EventArgs e)
        {
            oProgramacionColegioModel.oProgramacionColegioCLS.comentario = comentario;
            Navigation.PopAsync();
        }
    }
}
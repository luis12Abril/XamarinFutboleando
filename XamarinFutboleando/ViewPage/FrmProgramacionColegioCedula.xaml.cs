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
	public partial class FrmProgramacionColegioCedula : ContentPage
	{
		public string titulo { get; set; }
		public ProgramacionColegioModel oProgramacionColegioModel { get; set; }
        private string comentario = "";

		public FrmProgramacionColegioCedula (ProgramacionColegioCLS oProgramacionColegioCLS)
		{
			InitializeComponent ();
			oProgramacionColegioModel = new ProgramacionColegioModel();

			oProgramacionColegioModel.oProgramacionColegioCLS = oProgramacionColegioCLS;

            comentario = oProgramacionColegioModel.oProgramacionColegioCLS.comentario;
            titulo = "Editar Cedula Arbitral";
			BindingContext = this;
		}


        private void btnRegresar_Clicked(object sender, EventArgs e)
        {
            oProgramacionColegioModel.oProgramacionColegioCLS.comentario = comentario;
            Navigation.PopAsync();
        }

        private async void btnGuardar_Clicked(object sender, EventArgs e)
        {
            ProgramacionColegio obj = ProgramacionColegio.GetInstance();
            if (oProgramacionColegioModel.oProgramacionColegioCLS.comentario.Trim() != string.Empty)
            {
                if (oProgramacionColegioModel.oProgramacionColegioCLS.comentario.Trim().Length > 1000)
                {
                    var numCaracteres = oProgramacionColegioModel.oProgramacionColegioCLS.comentario.Trim().Length;
                    await DisplayAlert("Error", "La cedula no puede exceder de mas de 1000 caracteres, tiene " + numCaracteres, "Aceptar");
                }
                else
                {

                    //oProgramacionColegioCLS.comentario = oJuegoDetalleModel.comentarioModel;

                    // OBTENGO LA VARIABLE DEL DICCIONARIO DE RECURSOS
                    string obtenerURLGetProgramacionColegio = App.Current.Resources["GetProgramacionColegio"].ToString();

                    int rpta = await GenericMetodos.Post<ProgramacionColegioCLS>(obtenerURLGetProgramacionColegio, oProgramacionColegioModel.oProgramacionColegioCLS);

                    if (rpta == 0)
                    {
                        await DisplayAlert("Error", "Ocurrio un error en la BD", "Aceptar");
                    }
                    else
                    {
                        comentario = oProgramacionColegioModel.oProgramacionColegioCLS.comentario;
                        await Navigation.PopAsync();                      
                        obj.listarProgramacionColegio();
                    }
                }
            }
        }
    }
}
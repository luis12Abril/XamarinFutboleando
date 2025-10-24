using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace XamarinFutboleando.ViewPage
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MaestroDetalle : FlyoutPage
    {
        public MaestroDetalle()
        {
            InitializeComponent();
            // ParaNavegar ES EL NOMBRE DE LA PROPIEDAD DE LA APP, PUDE HABERLE PUESTO CUALQUIER NOMBRE
            App.ParaNavegar = Navegando;
            App.CerrarMenu = this;
        }
    }
}
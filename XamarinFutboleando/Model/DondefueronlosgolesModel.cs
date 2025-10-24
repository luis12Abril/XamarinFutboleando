using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class DondefueronlosgolesModel : BaseBinding
    {

        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingDondefueronlosgolesModel;
        public bool IsLoadingDondefueronlosgolesModel
        {
            get { return _IsLoadingDondefueronlosgolesModel; }
            set { SetValue(ref _IsLoadingDondefueronlosgolesModel, value); }
        }


        // UNA LISTA DE JUGADOR
        private List<DondefueronlosgolesCLS> _listaDondefueronlosgolesModel;
        public List<DondefueronlosgolesCLS> listaDondefueronlosgolesModel
        {
            get { return _listaDondefueronlosgolesModel; }
            set { SetValue(ref _listaDondefueronlosgolesModel, value); }
        }

    }
}

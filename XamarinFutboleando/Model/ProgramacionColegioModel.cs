using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class ProgramacionColegioModel : BaseBinding
    {
        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingProgramacionColegioModel;
        public bool IsLoadingProgramacionColegioModel
        {
            get { return _IsLoadingProgramacionColegioModel; }
            set { SetValue(ref _IsLoadingProgramacionColegioModel, value); }
        }

        // UNA LISTA DE JUGADOR
        private List<ProgramacionColegioCLS> _listaProgramacionColegioModel;
        public List<ProgramacionColegioCLS> listaProgramacionColegioModel
        {
            get { return _listaProgramacionColegioModel; }
            set { SetValue(ref _listaProgramacionColegioModel, value); }
        }


        // UNA LISTA DE arbitros, SE USA PARA LLENAR EL PICKER
        private List<string> _listaArbitroModel;
        public List<string> listaArbitroModel
        {
            get { return _listaArbitroModel; }
            set { SetValue(ref _listaArbitroModel, value); }
        }

        // UNA LISTA DE colegios, SE USA PARA LLENAR EL PICKER
        private List<string> _listaColegioModel;
        public List<string> listaColegioModel
        {
            get { return _listaColegioModel; }
            set { SetValue(ref _listaColegioModel, value); }
        }

        private ProgramacionColegioCLS _oProgramacionColegioCLS;
        public ProgramacionColegioCLS oProgramacionColegioCLS
        {
            get { return _oProgramacionColegioCLS; }
            set { SetValue(ref _oProgramacionColegioCLS, value); }
        }

        // SE OCUPA CUANDO SE HACE EL FILTRO POR ARBITRO
        private string _nombreArbitroModel;
        public string nombreArbitroModel
        {
            get { return _nombreArbitroModel; }
            set { SetValue(ref _nombreArbitroModel, value); }
        }

        // SE OCUPA CUANDO SE HACE EL FILTRO POR ARBITRO
        private string _nombreColegioModel;
        public string nombreColegioModel
        {
            get { return _nombreColegioModel; }
            set { SetValue(ref _nombreColegioModel, value); }
        }

    }
}

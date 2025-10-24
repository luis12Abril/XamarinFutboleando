using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class UsuarioModel : BaseBinding
    {
       
        private UsuarioCLS _oUsuarioCLS;
        public UsuarioCLS oUsuarioCLS
        {
            get { return _oUsuarioCLS; }
            set { SetValue(ref _oUsuarioCLS, value); }
        }

        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoading;
        public bool IsLoading
        {
            get { return _IsLoading; }
            set { SetValue(ref _IsLoading, value); }
        }

        // UNA LISTA DE USUARIOS
        private List<UsuarioCLS> _listaUsuario;
        public List<UsuarioCLS> listaUsuario
        {
            get { return _listaUsuario; }
            set { SetValue(ref _listaUsuario, value); }
        }


        // UNA LISTA DE TIPO USUARIOS
        private List<string> _listaTipoUsuarioModel;
        public List<string> listaTipoUsuarioModel
        {
            get { return _listaTipoUsuarioModel; }
            set { SetValue(ref _listaTipoUsuarioModel, value); }
        }

        // NOMBRE TIPO USUARIO
        private string _nombretipousuario;
        public string nombretipousuario
        {
            get { return _nombretipousuario; }
            set { SetValue(ref _nombretipousuario, value); }
        }

        // TOTAL DE VISITAS PC
        private int _totalVisitasPc;
        public int totalVisitasPc
        {
            get { return _totalVisitasPc; }
            set { SetValue(ref _totalVisitasPc, value); }
        }

        // TOTAL DE VISITAS CELULAR
        private int _totalVisitasCel;
        public int totalVisitasCel
        {
            get { return _totalVisitasCel; }
            set { SetValue(ref _totalVisitasCel, value); }
        }

    }
}

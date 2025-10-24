using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using XamarinFutboleando.Clases;
using XamarinFutboleando.Generic;

namespace XamarinFutboleando.Model
{
    public class JuegoDetalleModel : BaseBinding
    {
        // ESTA PROIPIEDAD ES PARA EL REFRESH
        private bool _IsLoadingJuegoDetalleModel;
        public bool IsLoadingJuegoDetalleModel
        {
            get { return _IsLoadingJuegoDetalleModel; }
            set { SetValue(ref _IsLoadingJuegoDetalleModel, value); }
        }


        // UN SOLO ELEMENTO DE JUEGOSDELEQUIPOCLS (ESTE ES EL PRINCIPAL)
        private JuegosdelEquipoCLS _partidoDetalleModel;
        public JuegosdelEquipoCLS partidoDetalleModel
        {
            get { return _partidoDetalleModel; }
            set { SetValue(ref _partidoDetalleModel, value); }
        }

        // UNA LISTA DE GOLESDELJUEGO
        private List<GolesdelJuegoCLS> _listaGolesdelJuegoE01Model;
        public List<GolesdelJuegoCLS> listaGolesdelJuegoE01Model
        {
            get { return _listaGolesdelJuegoE01Model; }
            set { SetValue(ref _listaGolesdelJuegoE01Model, value); }
        }

        // UNA LISTA DE GOLESDELJUEGO
        private List<GolesdelJuegoCLS> _listaGolesdelJuegoE02Model;
        public List<GolesdelJuegoCLS> listaGolesdelJuegoE02Model
        {
            get { return _listaGolesdelJuegoE02Model; }
            set { SetValue(ref _listaGolesdelJuegoE02Model, value); }
        }

        // UNA LISTA DE COMENTARIOS
        private List<ComentarioCLS> _listaComentarioModel;
        public List<ComentarioCLS> listaComentarioModel
        {
            get { return _listaComentarioModel; }
            set { SetValue(ref _listaComentarioModel, value); }
        }


        // COMENTARIO
        private string _comentarioModel;
        public string comentarioModel
        {
            get { return _comentarioModel; }
            set { SetValue(ref _comentarioModel, value); }
        }
    }
}

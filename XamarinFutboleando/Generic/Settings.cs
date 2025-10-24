using Plugin.Settings;
using Plugin.Settings.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace XamarinFutboleando.Generic
{
    public static class Settings
    {
        private static ISettings AppSettings
        {
            get
            {
                return CrossSettings.Current;
            }
        }


        //private const string SettingsKeyIdUsuario = "idusuario";
        //private static readonly int SettingsDefaultIdUsuario = 0;

        //// idtipousuario
        //private const string SettingsKeyIdTipoUsuario = "idtipousuario";
        //private static readonly int SettingsDefaultIdUsuarioIdTipoUsuario = 0;

        //// idtorneo
        //private const string SettingsKeyIdTorneo = "idtorneo";
        //private static readonly int SettingsDefaultIdUsuarioIdTorneo = 0;

        // recordar Contraseña
        //private const string SettingsKeyRecordarContra = "recordarcontra";
        //private static readonly bool SettingsDefaultRecordarContra = false;




        #region Setting Constants

        // idtorneo
        private const string SettingsKeyIdTorneo = "idtorneo";
        private static readonly int SettingsDefaultIdTorneo = 0;

        // nombretorneo
        private const string SettingsKeyNombreTorneo = "nombretorneo";
        private static readonly string SettingsDefaultNombreTorneo = "";

        // idusuario
        private const string SettingsKeyIdUsuario = "idusuario";
        private static readonly int SettingsDefaultIdUsuario = 0;

        // nombreusuario
        private const string SettingsKeyNombreUsuario = "nombreusuario";
        private static readonly string SettingsDefaultNombreUsuario = "";

        // idtipousuario
        private const string SettingsKeyIdTipoUsuario = "idtipousuario";
        private static readonly int SettingsDefaultIdUsuarioIdTipoUsuario = 0;

        // recordar Contraseña
        private const string SettingsKeyRecordarContra = "recordarcontra";
        private static readonly bool SettingsDefaultRecordarContra = false;

        // recordar Contraseña
        private const string SettingsKeyIdarbitrocolegio = "idarbitrocolegio";
        private static readonly int SettingsDefaultIdarbitrocolegio = 0;

        // idcolegio
        private const string SettingsKeyIdColegio = "idcolegio";
        private static readonly int SettingsDefaultIdColegio = 0;
        #endregion

        // idtorneo
        public static int IdTorneo
        {
            get
            {
                return AppSettings.GetValueOrDefault(SettingsKeyIdTorneo, SettingsDefaultIdTorneo);
            }
            set
            {
                AppSettings.AddOrUpdateValue(SettingsKeyIdTorneo, value);
            }
        }


        // nombretorneo
        public static string NombreTorneo
        {
            get
            {
                return AppSettings.GetValueOrDefault(SettingsKeyNombreTorneo, SettingsDefaultNombreTorneo);
            }
            set
            {
                AppSettings.AddOrUpdateValue(SettingsKeyNombreTorneo, value);
            }
        }


        // idusuario
        public static int IdUsuario
        {
            get
            {
                return AppSettings.GetValueOrDefault(SettingsKeyIdUsuario, SettingsDefaultIdUsuario);
            }
            set
            {
                AppSettings.AddOrUpdateValue(SettingsKeyIdUsuario, value);
            }
        }


        // nombreusuario
        public static string NombreUsuario
        {
            get
            {
                return AppSettings.GetValueOrDefault(SettingsKeyNombreUsuario, SettingsDefaultNombreUsuario);
            }
            set
            {
                AppSettings.AddOrUpdateValue(SettingsKeyNombreUsuario, value);
            }
        }



        // idtipousuario
        public static int IdTipoUsuario
        {
            get
            {
                return AppSettings.GetValueOrDefault(SettingsKeyIdTipoUsuario, SettingsDefaultIdUsuarioIdTipoUsuario);
            }
            set
            {
                AppSettings.AddOrUpdateValue(SettingsKeyIdTipoUsuario, value);
            }
        }


        // recordar Contraseña
        public static bool RecordarContra
        {
            get
            {
                return AppSettings.GetValueOrDefault(SettingsKeyRecordarContra, SettingsDefaultRecordarContra);
            }
            set
            {
                AppSettings.AddOrUpdateValue(SettingsKeyRecordarContra, value);
            }
        }

        // Idarbitrocolegio
        public static int Idarbitrocolegio
        {
            get
            {
                return AppSettings.GetValueOrDefault(SettingsKeyIdarbitrocolegio, SettingsDefaultIdarbitrocolegio);
            }
            set
            {
                AppSettings.AddOrUpdateValue(SettingsKeyIdarbitrocolegio, value);
            }
        }

        // IdColegio
        public static int IdColegio
        {
            get
            {
                return AppSettings.GetValueOrDefault(SettingsKeyIdColegio, SettingsDefaultIdColegio);
            }
            set
            {
                AppSettings.AddOrUpdateValue(SettingsKeyIdColegio, value);
            }
        }

    }
}

using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using XamarinFutboleando.Clases;
using System.Security.Cryptography;
using Xamarin.Forms;
using System.Text.RegularExpressions;
using Plugin.Media.Abstractions;
using System.IO;
using System.Linq;

namespace XamarinFutboleando.Generic
{
    public class GenericMetodos
    {
        public static async Task<int> Post<T>(string url, T obj)
        {
            HttpClient cliente = new HttpClient();
            var cadena = JsonConvert.SerializeObject(obj);
            var body = new StringContent(cadena, Encoding.UTF8, "application/json");
            var respuesta = await cliente.PostAsync(url, body);
            if (respuesta.IsSuccessStatusCode)
            {
                var respuestaEntero = int.Parse(await respuesta.Content.ReadAsStringAsync());
                return respuestaEntero;
            }
            else
            {
                return 0;
            }
        }


        // ESTE METODO RETORNA UN ENTERO 1 = CORRECTO Y 0 = ERROR
        public static async Task<int> Delete(string url)
        {
            HttpClient client = new HttpClient();
            var rpta = await client.DeleteAsync(url);
            if (rpta.IsSuccessStatusCode)
            {
                // rpta PUEDE SER 1 O 0
                var result = await rpta.Content.ReadAsStringAsync();
                return int.Parse(result);
            }
            else
            {
                return 0;
            }
        }


        // ESTE METODO TIENE COMO OBJETIVO RETORNAR LA DATA
        public static async Task<List<T>> GetAll<T>(string url)
        {
            try
            {
                HttpClient client = new HttpClient();

                // ANTES TENIA VAR
                HttpResponseMessage rpta = await client.GetAsync(url);      // AQUI ES DONDE LLAMO A LA API O CONSUMO EL RECURSO, ESTA API SE CREO EN EL PROYECTO WEB API
                if (rpta.IsSuccessStatusCode)
                {
                    // SI RPTA TIENE DATOS
                    var result = await rpta.Content.ReadAsStringAsync();
                    List<T> lista = JsonConvert.DeserializeObject<List<T>>(result);
                    return lista;
                }
                else
                {
                    // SI RPTA ES VACIA
                    return new List<T>();
                }
            }
            catch (Exception ex)
            {
                return new List<T>();
            }

        }


        // ESTE METODO TIENE COMO OBJETIVO RETORNAR LA DATA
        public static async Task<T> Get<T>(string url)
        {
            HttpClient client = new HttpClient();

            // ANTES TENIA VAR
            HttpResponseMessage rpta = await client.GetAsync(url);      // AQUI ES DONDE LLAMO A LA API O CONSUMO EL RECURSO, ESTA API SE CREO EN EL PROYECTO WEB API

            // SI RPTA TIENE DATOS
            var result = await rpta.Content.ReadAsStringAsync();
            T objT = JsonConvert.DeserializeObject<T>(result);
            return objT;
        }

        // ESTE METODO TIENE COMO OBJETIVO RETORNAR SI EL USUARIO EXISTE O NO
        public static async Task<int> GetExisteUsuario<T>(string url)
        {
            HttpClient client = new HttpClient();

            // ANTES TENIA VAR
            var rpta = await client.GetAsync(url);      // AQUI ES DONDE LLAMO A LA API O CONSUMO EL RECURSO, ESTA API SE CREO EN EL PROYECTO WEB API

            // SI RPTA TIENE DATOS
            var result = await rpta.Content.ReadAsStringAsync();
            int vecesrepetido = JsonConvert.DeserializeObject<int>(result);
            return vecesrepetido;
        }


        public static async Task<int> GetTorneoHabilitado<T>(string url)
        {
            HttpClient client = new HttpClient();

            // ANTES TENIA VAR
            var rpta = await client.GetAsync(url);      // AQUI ES DONDE LLAMO A LA API O CONSUMO EL RECURSO, ESTA API SE CREO EN EL PROYECTO WEB API

            if (rpta.IsSuccessStatusCode)
            {
                // rpta PUEDE SER 1 O 0
                var result = await rpta.Content.ReadAsStringAsync();
                return int.Parse(result);
            }
            else
            {
                return 0;
            }
        }

        // ESTE METODO TIENE COMO OBJETIVO SUMAR UNA VISITA AL CAMPO VISITACELULAR DEL USUARIO QUE SE CONECTO
        public static async Task<int> GetSumaVisitaCelular(string url, int tipousuario)
        {
            HttpClient client = new HttpClient();

            // ANTES TENIA VAR
            var rpta = await client.GetAsync(url);      // AQUI ES DONDE LLAMO A LA API O CONSUMO EL RECURSO, ESTA API SE CREO EN EL PROYECTO WEB API

            if (rpta.IsSuccessStatusCode)
            {
                // rpta PUEDE SER 1 O 0
                var result = await rpta.Content.ReadAsStringAsync();
                return int.Parse(result);
            }
            else
            {
                return 0;
            }


            //if (tipousuario != 1)
            //{

            //}
            //else
            //{
            //    return 0;
            //}

        }

        // ESTE METODO TIENE COMO OBJETIVO SUMAR UNA VISITA AL CAMPO VISITACELULAR DEL TORNEO QUE SE CONECTO
        public static async Task<int> GetSumaVisitaTorneoCelular(string url, int tipousuario)
        {
            if (tipousuario != 1)
            {
                HttpClient client = new HttpClient();

                // ANTES TENIA VAR
                var rpta = await client.GetAsync(url);      // AQUI ES DONDE LLAMO A LA API O CONSUMO EL RECURSO, ESTA API SE CREO EN EL PROYECTO WEB API

                if (rpta.IsSuccessStatusCode)
                {
                    // rpta PUEDE SER 1 O 0
                    var result = await rpta.Content.ReadAsStringAsync();
                    return int.Parse(result);
                }
                else
                {
                    return 0;
                }
            }
            else
            {
                return 0;
            }

        }

        public static async Task<int> Delete2(string url)
        {
            HttpClient client = new HttpClient();
            var rpta = await client.DeleteAsync(url);
            if (rpta.IsSuccessStatusCode)
            {
                // rpta PUEDE SER 1 O 0
                var result = await rpta.Content.ReadAsStringAsync();
                return int.Parse(result);
            }
            else
            {
                return 0;
            }
        }


        public static string cifrarCadena(string cadena)
        {
            SHA256Managed sha = new SHA256Managed();

            //BYTES
            byte[] bytecadena = Encoding.Default.GetBytes(cadena);
            byte[] bytecifrado = sha.ComputeHash(bytecadena);
            return BitConverter.ToString(bytecifrado).Replace("-", "");
        }

        public static void limpiarStackLayout(StackLayout oStackLayout, string claseId = "limpiar")
        {
            string nombre;
            foreach (View oView in oStackLayout.Children)
            {
                if (oView.ClassId != null && oView.ClassId.Contains(claseId))
                {
                    nombre = oView.GetType().Name;
                    if (nombre.Equals("Entry"))
                    {
                        ((Entry)oView).Text = "";
                    }
                    else if (nombre.Equals("Editor"))
                    {
                        ((Editor)oView).Text = "";
                    }
                    else if (nombre.Equals("Picker"))
                    {
                        ((Picker)oView).SelectedIndex = 0;
                    }
                }
            }
        }


        public static ErrorCLS validarObligatoriosenGrid(Grid oGrid, string claseId = "obligatorio")
        {
            ErrorCLS oErrorCLS = new ErrorCLS();
            oErrorCLS.exito = true;
            oErrorCLS.mensaje = null;
            string nombre;
            string valor = "";
            string nombreclass = "";
            foreach (View oView in oGrid.Children)
            {

                if (oView.ClassId != null && oView.ClassId.Contains(claseId))
                {

                    // AQUI CHECO SI ES UN ENTRY O UN EDITOR, PARA SACAR EL VALOR Y EL NOMBRE DE LA CLASE
                    nombre = oView.GetType().Name;
                    if (nombre.Equals("Entry"))
                    {
                        valor = ((Entry)oView).Text;
                        nombreclass = ((Entry)oView).@class == null ? "" : ((Entry)oView).@class[0];
                    }
                    else if (nombre.Equals("Editor"))
                    {
                        valor = ((Editor)oView).Text;
                        nombreclass = ((Editor)oView).@class == null ? "" : ((Editor)oView).@class[0];
                    }



                    if (nombre.Equals("Entry") || nombre.Equals("Editor"))
                    {
                        if (valor == null || valor == "")
                        {
                            oErrorCLS.mensaje = "Debe ingresar " + nombreclass;
                            oErrorCLS.exito = false;
                            break;
                        }
                        else
                        {
                            if (oView.ClassId.Contains("sololetras"))
                            {
                                // FALTA VER COMO ENTRAN LAS ñÑ
                                if (!Regex.Match(valor, "^[a-zA-ZñÑ]+$").Success)
                                {
                                    oErrorCLS.mensaje = "Solo debe ingresar letras en el campo " + nombreclass;
                                    oErrorCLS.exito = false;
                                    break;
                                }
                            }
                            else if (oView.ClassId.Contains("letrasyespacios"))
                            {
                                if (!Regex.Match(valor, "^[a-zA-ZñÑ ]+$").Success)
                                {
                                    oErrorCLS.mensaje = "Solo debe ingresar letras o espacios en el campo " + nombreclass;
                                    oErrorCLS.exito = false;
                                    break;
                                }
                            }
                            else if (oView.ClassId.Contains("solonumeros"))
                            {
                                if (!Regex.Match(valor, "^[0-9]+$").Success)
                                {
                                    oErrorCLS.mensaje = "Solo debe ingresar números en el campo " + nombreclass;
                                    oErrorCLS.exito = false;
                                    break;
                                }
                            }
                        }
                    }
                    else if (nombre.Equals("Picker"))
                    {
                        if (((Picker)oView).SelectedIndex == 0)
                        {
                            oErrorCLS.mensaje = "Debe seleccionar " + ((Picker)oView).@class[0];
                            oErrorCLS.exito = false;
                            break;
                        }
                    }
                }
            }
            return oErrorCLS;
        }


        public static ErrorCLS validarObligatorios(StackLayout oStackLayout, string claseId = "obligatorio")
        {
            ErrorCLS oErrorCLS = new ErrorCLS();
            oErrorCLS.exito = true;
            oErrorCLS.mensaje = null;
            string nombre;
            string valor = "";
            string nombreclass = "";
            foreach (View oView in oStackLayout.Children)
            {

                if (oView.ClassId != null && oView.ClassId.Contains(claseId))
                {

                    // AQUI CHECO SI ES UN ENTRY O UN EDITOR, PARA SACAR EL VALOR Y EL NOMBRE DE LA CLASE
                    nombre = oView.GetType().Name;
                    if (nombre.Equals("Entry"))
                    {
                        valor = ((Entry)oView).Text;
                        nombreclass = ((Entry)oView).@class == null ? "" : ((Entry)oView).@class[0];
                    }
                    else if (nombre.Equals("Editor"))
                    {
                        valor = ((Editor)oView).Text;
                        nombreclass = ((Editor)oView).@class == null ? "" : ((Editor)oView).@class[0];
                    }



                    if (nombre.Equals("Entry") || nombre.Equals("Editor"))
                    {
                        if (valor == null || valor == "")
                        {
                            oErrorCLS.mensaje = "Debe ingresar " + nombreclass;
                            oErrorCLS.exito = false;
                            break;
                        }
                        else
                        {
                            if (oView.ClassId.Contains("sololetras"))
                            {
                                // FALTA VER COMO ENTRAN LAS ñÑ
                                if (!Regex.Match(valor, "^[a-zA-ZñÑ]+$").Success)
                                {
                                    oErrorCLS.mensaje = "Solo debe ingresar letras en el campo " + nombreclass;
                                    oErrorCLS.exito = false;
                                    break;
                                }
                            }
                            else if (oView.ClassId.Contains("letrasyespacios"))
                            {
                                if (!Regex.Match(valor, "^[a-zA-ZñÑ ]+$").Success)
                                {
                                    oErrorCLS.mensaje = "Solo debe ingresar letras o espacios en el campo " + nombreclass;
                                    oErrorCLS.exito = false;
                                    break;
                                }
                            }
                            else if (oView.ClassId.Contains("solonumeros"))
                            {
                                if (!Regex.Match(valor, "^[0-9]+$").Success)
                                {
                                    oErrorCLS.mensaje = "Solo debe ingresar números en el campo " + nombreclass;
                                    oErrorCLS.exito = false;
                                    break;
                                }
                            }
                        }
                    }
                    else if (nombre.Equals("Picker"))
                    {
                        if (((Picker)oView).SelectedIndex == 0)
                        {
                            oErrorCLS.mensaje = "Debe seleccionar " + ((Picker)oView).@class[0];
                            oErrorCLS.exito = false;
                            break;
                        }
                    }
                }
            }
            return oErrorCLS;
        }


        public static ImageSource convertirMediaFileAImageSource(MediaFile media)
        {
            return ImageSource.FromStream(() =>
            {
                return media.GetStream();
            });
        }

        public static string convertirMediaFileAImageABase64(MediaFile media)
        {
            Stream s = media.GetStream();
            using (MemoryStream ms = new MemoryStream())
            {
                s.CopyTo(ms);
                byte[] buffer = ms.ToArray();
                return Convert.ToBase64String(buffer);
            }
        }

        public static ImageSource convertirBase64AImageSource(string base64)
        {
            byte[] buffer = Convert.FromBase64String(base64);
            //MemoryStream ms = new MemoryStream(buffer);
            

            return ImageSource.FromStream(() => new MemoryStream(buffer));
        }

        public static ImageSource convertirArraybyteAImageSource(byte[] arraybyte)
        {
            //MemoryStream ms = new MemoryStream(arraybyte);
            return ImageSource.FromStream(() => new MemoryStream(arraybyte));
        }

        public static byte[] convertirMediaFileAArrayBytes(MediaFile media)
        {
            Stream s = media.GetStream();
            using (MemoryStream ms = new MemoryStream())
            {
                s.CopyTo(ms);
                byte[] buffer = ms.ToArray();
                return buffer;
            }
        }

        public static View buscarHermano(View ocontrol, string classId)
        {

            StackLayout Cont = (StackLayout)ocontrol.Parent;
            List<View> list = Cont.Children.ToList();
            foreach (View item in list)
            {
                if (item.ClassId == classId)
                {
                    return item;
                }
            }
            return null;
        }

    }
}

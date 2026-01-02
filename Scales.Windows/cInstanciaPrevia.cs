//using Microsoft.VisualBasic;
//using Microsoft.VisualBasic.CompilerServices;
using Scales.Helper;
using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace Scales.Windows
{
    public class cInstanciaPrevia
    {
        private static Mutex _mutex;

        #region "API Windows"
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern Int32 ShowWindow(IntPtr hWnd, int nCmdShow);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern Int32 SetForegroundWindow(IntPtr hWnd);

        private const Int32 SW_SHOWMAXIMIZED = 3;
        private const Int32 SW_SHOWNORMAL = 1;
        #endregion
        /// <summary>
        /// Enumerador para inicar el tipo de bloqueo
        /// </summary>
        public enum eTipo
        {
            POR_SESION = 0,
            GLOBAL= 1
        }
        /// <summary>
        /// Función que devuelve TRUE si ya existe una instancia previa del programa corriendo
        /// Abre un mutex de nombre de único y si éste ya fue creado anteriormente retorna FALSE
        /// En caso de que la aplicación estuviera corriendo, intenta darle foco a la ventana principal
        /// y si no lo consigue, muestra un mensaje indicando que la aplicación ya está corriendo 
        /// </summary>
        /// <param name="Tipo">Tipo del bloqueo. Por usuario o global.</param>
        /// <returns>Devuelve TRUE si ya existe una instancia previa del programa corriendo de lo contrario devuelve FALSE</returns>
        public static bool InstanciaPrevia(eTipo Tipo)
        {
            //Obtengo el nombre del ensamblado donde se encuentra ésta función
            String NombreAssembly = System.Reflection.Assembly.GetExecutingAssembly().GetName().Name;
            //Nombre del mutex según Tipo (visibilidad)
            String mutexName = (Tipo == eTipo.GLOBAL ? "Global\\" : "Local\\") + NombreAssembly;
            //Nombre del mutex según Tipo (visibilidad)
            bool newMutexCreated;
            try
            {
                //Abro/Creo mutex con nombre único
                 _mutex =new Mutex(false, mutexName,out newMutexCreated);
                 if (newMutexCreated)
                     //Se creó el mutex, NO existe instancia previa
                     return false;
                 else
                {   //El mutex ya existía, Libero el mutex                     
                    _mutex.Close();
                    //Intento otorgar el foco al programa ya abierto anteriormente
                    if (!MostrarVentanaPPalProceso())
                    {
                        //No se encontró la ventana principal
                        cBase.MostrarMensaje("EL PROGRAMA YA SE ESTA EJECUTANDO.", cBase.TipMensaje.Question);
                    }
                    return true;
                }         
            }
            catch (Exception ex)
            {
                cBase.MostrarMensaje(ex.Message, cBase.TipMensaje.Question);
                ElasticInstance.LogException(ex);
                return false;
            }
        }
        /// <summary>
        /// Intenta mostrar la ventana principal de los procesos con mi mismo nombre
        /// </summary>
        /// <returns>True si la encontró y la mostró</returns>
         private static bool MostrarVentanaPPalProceso()
        {
            
            string sProcessName = Process.GetCurrentProcess().ProcessName;
             //Apuntador a la ventana ppal del proceso con nombre sProcessName
            IntPtr mainhWnd = (
                from p in Process.GetProcessesByName(sProcessName)
                where !p.MainWindowHandle.Equals(IntPtr.Zero)
                select p.MainWindowHandle).FirstOrDefault<IntPtr>();

            if (!mainhWnd.Equals(IntPtr.Zero))
            {
                //Le indico al SO que será la vantana Foreground
                SetForegroundWindow(mainhWnd);
                //Muestro la ventana
                ShowWindow(mainhWnd, SW_SHOWNORMAL);
                return true;
            }
            else
                return false;
        }
         public static void MostrarFrente()
         {
             string sProcessName = Process.GetCurrentProcess().ProcessName;
             //Apuntador a la ventana ppal del proceso con nombre sProcessName
             IntPtr mainhWnd = (
                 from p in Process.GetProcessesByName(sProcessName)
                 where !p.MainWindowHandle.Equals(IntPtr.Zero)
                 select p.MainWindowHandle).FirstOrDefault<IntPtr>();

             if (!mainhWnd.Equals(IntPtr.Zero))
             {
                 //Le indico al SO que será la vantana Foreground
                 SetForegroundWindow(mainhWnd);
                 //Muestro la ventana
                 ShowWindow(mainhWnd, SW_SHOWNORMAL);
               
             }
             
         }
        
    }

}

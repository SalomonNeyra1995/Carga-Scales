using System;
using System.Windows.Forms;
using System.Configuration;
using System.Threading;
//using Elastic.Apm;
//using Elastic.Apm.Elasticsearch;
//using Elastic.Apm.DiagnosticSource;
using System.Net;
using Scales.Helper;
using System.Collections.Generic;
using System.Linq;

namespace Scales.Windows
{
    static class Program
    {

        #region Manejo de Errores
        // Global exceptions in Non User Interfarce(other thread) antipicated error
        private static void CurrentDomainOnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var AppSettings = ConfigurationManager.AppSettings.ToDictionary();
            ElasticInstance.LogException((Exception)e.ExceptionObject, AppSettings);
            cBase.MostrarMensaje(((Exception)e.ExceptionObject).Message, cBase.TipMensaje.Error);
        }

        // Global exceptions in User Interfarce antipicated error
        private static void ApplicationThreadException(object sender, ThreadExceptionEventArgs e)
        {
            var AppSettings = ConfigurationManager.AppSettings.ToDictionary();
            ElasticInstance.LogException(e.Exception, AppSettings);
            cBase.MostrarMensaje(e.Exception.Message, cBase.TipMensaje.Error);
        }
        #endregion

        [STAThread]
        static void Main()
        {
            
            if(cInstanciaPrevia.InstanciaPrevia(cInstanciaPrevia.eTipo.POR_SESION)==false)
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                /*Inicio Agregando Manejo de Errores*/
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += ApplicationThreadException;
                AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;
                ElasticInstance.Init();
               
                //Scales.windows.exe 20180001346013@72915097821@@MIA@\\TLMBATCHSRV01\Hermes4Share\HL\Scales\@2734064.scl@0001@DASH SOLUTIONS@@COM1@0
                //00000000000@14505973170@14505973170@LIM@\\taprcprd\Hermes4Share\HL\Scales\@hermes.scl@0001@GENERAL ELECTRIC INTERNATIONAL INC@2015-16093@COM4@0
                string Inicio = ConfigurationManager.AppSettings["WindowsIni"];
                if (Inicio.ToUpper() == "CAPTURA")
                {
                    string[] cmdLineParams = Environment.GetCommandLineArgs();

                    if (cmdLineParams.Length >= 2)
                    {
                        Application.Run(new frmPrintScales());
                    }
                    else
                    {
                        //Application.Run(new RadForm1());
                        Application.Run(new frmMenu());
                    }
                }
                else
                {
                    Application.Run(new frmMenu());
                }
            }
            
        }
    }
}
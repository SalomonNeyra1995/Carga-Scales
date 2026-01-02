using System;
using System.Windows.Forms;
using System.Configuration;
using System.Diagnostics;
using Scales.Helper;
using System.Collections.Generic;

namespace Scales.Windows
{
    public partial class frmMenu : Telerik.WinControls.UI.RadRibbonForm
    {
        public frmMenu()
        {
            InitializeComponent();
            
        }
        public string CO_EMPR;
        public string CO_USER_LOGIN;
        private void frmMenu_Load(object sender, EventArgs e)
        {
           
            frmLogin frm = new frmLogin();
            frm.MdiParent=this;
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.FormularioValidate = frmLogin.formulario.LoginPrincipal;
            frm.Show();

            SCALES_WCF.SCALES_WCFClient _Ejecutar = new SCALES_WCF.SCALES_WCFClient();
            SCALES_WCF.DbResult _Resultado = new SCALES_WCF.DbResult();

            cBase.CO_EMPR = ConfigurationManager.AppSettings["CO_EMPR"].ToString();

            /*##### WCF #####*/
            ElasticInstance.LogStartTransaction("TimeClose",
                new Dictionary<string, string> { { "CO_EMPR", cBase.CO_EMPR } }
            );
            _Resultado = _Ejecutar.TimeClose(cBase.CO_EMPR);
            ElasticInstance.LogEndTransaction();

            String[] tempResult = _Resultado.Message.Split('|');

            if (tempResult[3] != cBase.AssemblyVersion)
            {
                cBase.MostrarMensaje("ALERTA.\n" +
                    "Su Sistema esta Desactualizado,\n" +
                    "Puede que esto traiga algún problema de compatibilidad.\n" +
                    "favor de actualizar su sistema.\n" +
                    "Versión Instalada: " + cBase.AssemblyVersion.ToString() + "\n" +
                    "Versión publicada: " + tempResult[3].ToString()+ "\n" +
                    "Para mayor detalle comuníquese con Soporte Técnico."
                    , cBase.TipMensaje.Exclamation);
            }

            this.Text = "MODULO DE BALANZA - IMPRESIONES : " + ConfigurationManager.AppSettings["Negocio"].ToString();
            string version = "";
            if (System.Deployment.Application.ApplicationDeployment.IsNetworkDeployed)
            {
                Version myVersion = System.Deployment.Application.ApplicationDeployment.CurrentDeployment.CurrentVersion;
                version = myVersion.ToString();
            }
            else
            {
                System.Reflection.Assembly assembly = System.Reflection.Assembly.GetExecutingAssembly();
                version = FileVersionInfo.GetVersionInfo(assembly.Location).FileVersion;
            }

            this.Text = this.Text + " V : " + version;
        }
        public bool CerrarTodos()
        {
            for (int i = 0; i < this.MdiChildren.Length; i++)
            {
                if (MdiChildren[i].Text == "INICIO SESSION")
                {
                    if (MdiChildren[i].Visible==true)
                        return false;
                 
                }
                this.MdiChildren[i].Close();

               
            }
            return true;
        }

        private void mAbout_Click(object sender, EventArgs e)
        {

            if (cBase.CO_NEGO == "EXP")
            {

                //CAPTURADOR || SE CAMBIO POR (66 BALANZA)||
                if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_CAP"].ToString())
                {
                    cBase.MostrarMensaje("No Tiene Permiso para esta Opción", cBase.TipMensaje.Error);
                    return;
                }
                //BALANZA  || SE CAMBIO POR SUPERVISOR || 
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_BAL"].ToString())
                {
                    cBase.MostrarMensaje("No Tiene Permiso para esta Opción", cBase.TipMensaje.Error);
                    return;
                }
                //ADMIN
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_ADM"].ToString())
                {
                    frmAbout frm = new frmAbout();
                    frm.MdiParent = this;
                    frm.Show();
                    frm.StartPosition = FormStartPosition.CenterScreen;
                }
                else
                {
                    cBase.MostrarMensaje("El Usuario " + cBase.CO_USER_LOGIN + "  No Tiene Rol Para este Proceso.", cBase.TipMensaje.Error);
                    return;
                }
            }
            else if ((cBase.CO_NEGO == "IMP"))
            {

                if (CerrarTodos() == false)
                {
                    cBase.MostrarMensaje("Se requiere iniciar Session.", cBase.TipMensaje.Error);
                    return;
                }

                frmAbout frm = new frmAbout();
                frm.MdiParent = this;
                frm.Show();
                frm.StartPosition = FormStartPosition.CenterScreen;
            }
            
        }
      

        private void mImpresion_Click(object sender, EventArgs e)
        {

            if (cBase.CO_NEGO == "EXP")
            {

                //CAPTURADOR || SE CAMBIO POR (66 BALANZA)||
                if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_CAP"].ToString())
                {
                    Windows.frmReImpresion frm = new Windows.frmReImpresion();
                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();

                }
                //BALANZA  || SE CAMBIO POR SUPERVISOR ||  
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_BAL"].ToString())
                {
                    Windows.frmReImpresion frm = new Windows.frmReImpresion();
                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();
                }
                //ADMIN
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_ADM"].ToString())
                {
                    Windows.frmReImpresion frm = new Windows.frmReImpresion();
                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();
                }
                else
                {
                    cBase.MostrarMensaje("El Usuario " + cBase.CO_USER_LOGIN + "  No Tiene Rol Para este Proceso.", cBase.TipMensaje.Error);
                    return;
                }

                //if (CerrarTodos() == false)
                //{
                //    cBase.MostrarMensaje("Se requiere iniciar Session.", cBase.TipMensaje.Error);
                //    return;
                //}

            }

            else if ((cBase.CO_NEGO == "IMP"))

            {
                if (CerrarTodos() == false)
                {
                    cBase.MostrarMensaje("Se requiere iniciar Session.", cBase.TipMensaje.Error);
                    return;
                }

                Windows.frmReImpresion frm = new Windows.frmReImpresion();

                frm.MdiParent = this;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }
  
        }


        private void mBusquedas_Click(object sender, EventArgs e)
        {

            if (cBase.CO_NEGO == "EXP")
            {

                //CAPTURADOR || SE CAMBIO POR (66 BALANZA)||
                if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_CAP"].ToString())
                {
                    Windows.frmBusquedas frm = new Windows.frmBusquedas();

                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();

                }
                //BALANZA  || SE CAMBIO POR SUPERVISOR ||
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_BAL"].ToString())
                {
                    Windows.frmBusquedas frm = new Windows.frmBusquedas();

                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();
                }
                //ADMIN
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_ADM"].ToString())
                {
                    Windows.frmBusquedas frm = new Windows.frmBusquedas();

                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();
                }
                else
                {
                    cBase.MostrarMensaje("El Usuario " + cBase.CO_USER_LOGIN + "  No Tiene Rol Para este Proceso.", cBase.TipMensaje.Error);
                    return;
                }
            }
            else if ((cBase.CO_NEGO == "IMP"))
            {
                if (CerrarTodos() == false)
                {
                    cBase.MostrarMensaje("Se requiere iniciar Session.", cBase.TipMensaje.Error);
                    return;
                }

                Windows.frmBusquedas frm = new Windows.frmBusquedas();

                frm.MdiParent = this;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }



          
        }

        private void mGenerarGroup_Click(object sender, EventArgs e)
        {


            if (cBase.CO_NEGO == "EXP")
            {
                //CAPTURADOR || SE CAMBIO POR (66 BALANZA)||
                if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_CAP"].ToString())
                {
                    Windows.frmNewGroup frm = new Windows.frmNewGroup();
                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();

                }
                //BALANZA  || SE CAMBIO POR SUPERVISOR ||
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_BAL"].ToString())
                {
                    Windows.frmNewGroup frm = new Windows.frmNewGroup();

                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();
                }
                //admin
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_ADM"].ToString())
                {
                    Windows.frmNewGroup frm = new Windows.frmNewGroup();

                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();
                }
                else
                {
                    cBase.MostrarMensaje("El Usuario " + cBase.CO_USER_LOGIN + "  No Tiene Rol Para este Proceso.", cBase.TipMensaje.Error);
                    return;
                }

            }
            else if ((cBase.CO_NEGO == "IMP"))
            {
                if (CerrarTodos() == false)
                {
                    cBase.MostrarMensaje("Se requiere iniciar Session.", cBase.TipMensaje.Error);
                    return;
                }
                Windows.frmNewGroup frm = new Windows.frmNewGroup();

                frm.MdiParent = this;
                frm.StartPosition = FormStartPosition.CenterScreen;
                frm.Show();
            }




           
        }

        private void mHistorial_Click(object sender, EventArgs e)
        {

            if (cBase.CO_NEGO == "EXP")
            {

                //CAPTURADOR || SE CAMBIO POR (66 BALANZA)||
                if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_CAP"].ToString())
                {
                    cBase.MostrarMensaje("No Tiene Permiso para esta Opción", cBase.TipMensaje.Error);
                    return;

                }
                //BALANZA  || SE CAMBIO POR SUPERVISOR ||
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_BAL"].ToString())
                {
                    cBase.MostrarMensaje("No Tiene Permiso para esta Opción", cBase.TipMensaje.Error);
                    return;
                }
                //ADMIN
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_ADM"].ToString())
                {
                    if (CerrarTodos() == false)
                    {
                        cBase.MostrarMensaje("Se requiere iniciar Session.", cBase.TipMensaje.Error);
                        return;
                    }
                }
                else
                {
                    cBase.MostrarMensaje("El Usuario " + cBase.CO_USER_LOGIN + "  No Tiene Rol Para este Proceso.", cBase.TipMensaje.Error);
                    return;
                }







            }
            else if ((cBase.CO_NEGO == "IMP"))
            {
                if (CerrarTodos() == false)
                {
                    cBase.MostrarMensaje("Se requiere iniciar Session.", cBase.TipMensaje.Error);
                    return;
                }

            }





            
        }

        private void mExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void radRibbonBar1_Click(object sender, EventArgs e)
        {

        }

        private void mControlApp_Click(object sender, EventArgs e)
        {

            if (cBase.CO_NEGO == "EXP")
            {
                //CAPTURADOR || SE CAMBIO POR (66 BALANZA)||
                if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_CAP"].ToString())
                {
                    cBase.MostrarMensaje("No Tiene Permiso para esta Opción", cBase.TipMensaje.Error);
                    return;

                }
                //BALANZA  || SE CAMBIO POR SUPERVISOR ||
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_BAL"].ToString())
                {
                    cBase.MostrarMensaje("No Tiene Permiso para esta Opción", cBase.TipMensaje.Error);
                    return;
                }
                //Admin
                else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_ADM"].ToString())
                {
                    frmConfiguracion frm = new frmConfiguracion();
                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();
                }
                else
                {
                    cBase.MostrarMensaje("El Usuario " + cBase.CO_USER_LOGIN + "  No Tiene Rol Para este Proceso.", cBase.TipMensaje.Error);
                    return;
                }


            }
            else if ((cBase.CO_NEGO == "IMP"))
            {
                if (CerrarTodos() == false)
                {
                    cBase.MostrarMensaje("Se requiere iniciar Session.", cBase.TipMensaje.Error);
                    return;
                }

                frmLogin frm1 = new frmLogin();
                frm1.FormularioValidate = frmLogin.formulario.Configuracion;
                frm1.StartPosition = FormStartPosition.CenterScreen;
                frm1.getLogin = false;
                frm1.ShowDialog();

                if (frm1.AccesFrom == true)
                {
                    frmConfiguracion frm = new frmConfiguracion();
                    frm.MdiParent = this;
                    frm.StartPosition = FormStartPosition.CenterScreen;
                    frm.Show();
                }
            }












           
           


           
        }

     

      

     
    }
}

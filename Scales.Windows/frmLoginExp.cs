using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Configuration;
using System.Linq;
using Scales.Helper;
using Newtonsoft.Json;

namespace Scales.Windows
{
    public partial class frmLoginExp : Telerik.WinControls.UI.RadForm
    {
        //private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public frmLoginExp()
        {
            InitializeComponent();
        }

        public void InicioHilo()
        {
            Cursor.Current = Cursors.WaitCursor;
            Cursor.Show();
          

        }
        public enum formulario
        {
            LoginPrincipal=1,
            CambioPeso=2,
            Configuracion= 3,
            SupervisorImpresion = 4,
            SinEtiquetaHouse = 5 //REQ Simplificacion de Transmisiones 4 - RASC
        }
        public bool getLogin=true;
        public bool AccesFrom=false;
        public formulario FormularioValidate;
        
        private void btnIniciar_Click(object sender, EventArgs e)
        {

            if (cBase.CO_NEGO == "EXP")
            {

                Cursor.Current = Cursors.WaitCursor;
                Cursor.Show();

                SEGURIDAD.IsrvSeguridadClient _Eject = new SEGURIDAD.IsrvSeguridadClient();
                SEGURIDAD.beTM_USUARIO _Usuario = new SEGURIDAD.beTM_USUARIO();
 
                String Mensaje;

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("metValidar_Usuario",
                    new Dictionary<string, string> { { "txtUsuario", txtUsuario.Text }, { "txtPassword", txtPassword.Text } }
                );

                bool _Resp = _Eject.metValidar_Usuario(out _Usuario, out Mensaje, txtUsuario.Text, txtPassword.Text);
                ElasticInstance.LogEndTransaction();

                if (_Resp == true)
                {

                    cBase.CO_EMPR = ConfigurationManager.AppSettings["CO_EMPR"].ToString();
                    cBase.CO_USER_LOGIN = _Usuario.AL_USUA;
                    SEGURIDAD.beTM_OPCION_Consulta _consult = new SEGURIDAD.beTM_OPCION_Consulta();

                    SEGURIDAD.beTM_APLICACION TM_APLICACION = new SEGURIDAD.beTM_APLICACION();
                    SEGURIDAD.beTM_USUARIO TM_USUARIO = new SEGURIDAD.beTM_USUARIO();

                    TM_USUARIO.CO_USUA = _Usuario.CO_USUA;
                    TM_APLICACION.CO_APLICACION = Convert.ToInt32(ConfigurationManager.AppSettings["IDAplicacion"]);

                    _consult.TM_APLICACION = TM_APLICACION;
                    _consult.TM_USUARIO = TM_USUARIO;

                    //OBTENER DE SRV SEGURIDAD LOS ROLES
                    var _result = _Eject.metListar_OpcionesxCO_USUA(out Mensaje, _consult);

                    if (_result.Length > 0)
                    {
                        //validacion por roles
                        SCALES_WCF.BE_USER _Roles = new SCALES_WCF.BE_USER();

                        
                        SCALES_WCF.SCALES_WCFClient _ScaleRole1 = new SCALES_WCF.SCALES_WCFClient();
                        SCALES_WCF.BE_USER _UsuarioScale1 = new SCALES_WCF.BE_USER();
                        _UsuarioScale1.CO_EMPR = cBase.CO_EMPR;
                        _UsuarioScale1.CO_TERM = ConfigurationManager.AppSettings["CO_TERM"].ToString();
                        _UsuarioScale1.CO_APLI = ConfigurationManager.AppSettings["IDAplicacion"];
                        _UsuarioScale1.CO_USER = txtUsuario.Text.Trim();

                        //OBTENER LOS ROLES DEL SRV DE SCALES

                        /*##### WCF #####*/
                        ElasticInstance.LogStartTransaction("Get_Rol_User",
                            new Dictionary<string, string> { { "_UsuarioScale1", JsonConvert.SerializeObject(_UsuarioScale1) } }
                        );
                        _Roles = _ScaleRole1.Get_Rol_User(_UsuarioScale1);
                        ElasticInstance.LogEndTransaction();

                        //OBTENER LOS ROLES EN
                        List<SCALES_WCF.BE_ROL> roles = _Roles.ROLES.ToList();

                        if (roles.Count == 1)
                        {
                            cBase.CO_ROL = (roles[0]).CO_ROL;
                            //cBase.BALANZA = (Validate1.ToList()[1]).CO_ROL;
                            //cBase.ADMINISTRADOR = (Validate1.ToList()[2]).CO_ROL;
                        }
                        else if(roles.Count > 1)
                        {//VALIDAR SI TIENE MAS DE UN ROL, ELIMINAR EL QUE NO LE DA ACCESOS
                            for (int i=0; i < roles.Count; i++)
                            {
                                if (!(roles[i]).CO_ROL.Equals(ConfigurationManager.AppSettings["ROL_CAP"].ToString()))
                                {
                                    cBase.CO_ROL = (roles[i]).CO_ROL;
                                    break;
                                }
                            }                            
                        }

                        cBase.CO_USER_LOGIN= txtUsuario.Text.Trim();

                        //ROL_CAP = BALANZA || SE CAMBIO POR (66 BALANZA)||
                        if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_CAP"].ToString())
                        {
                            cBase.MostrarMensaje("No Tiene Permiso para esta Opción", cBase.TipMensaje.Error);
                            return;
                        }
                        //BALANZA  || SE CAMBIO POR SUPERVISOR || 
                        else if (cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_BAL"].ToString()
                            || cBase.CO_ROL == ConfigurationManager.AppSettings["ROL_ADM"].ToString() )
                        {
                            AccesFrom = true;
                            this.Hide();
                            return;
                        }
                        else
                        {
                            cBase.MostrarMensaje("El Usuario " + cBase.CO_USER_LOGIN + "No Tiene Rol Para este Proceso.", cBase.TipMensaje.Error);
                            return;
                        }

                    }
                    else
                        cBase.MostrarMensaje("Usuario no tiene acceso a la aplicacion", cBase.TipMensaje.Error);
                }
                else
                {
                    if (Mensaje.Length == 0)
                        cBase.MostrarMensaje("El usuario o contraseña no Coinciden", cBase.TipMensaje.Error);
                    else
                        cBase.MostrarMensaje(Mensaje, cBase.TipMensaje.Error);
                }
            }


            else if (cBase.CO_NEGO == "IMP")
            {
                Cursor.Current = Cursors.WaitCursor;
                Cursor.Show();

                SEGURIDAD.IsrvSeguridadClient _Eject = new SEGURIDAD.IsrvSeguridadClient();
                SEGURIDAD.beTM_USUARIO _Usuario = new SEGURIDAD.beTM_USUARIO();
                

                //SEGURIDAD.I
                String Mensaje;

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("metValidar_Usuario",
                    new Dictionary<string, string> { { "Usuario", txtUsuario.Text }, { "Password", txtPassword.Text } }
                );
                bool _Resp = _Eject.metValidar_Usuario(out _Usuario, out Mensaje, txtUsuario.Text, txtPassword.Text);
                ElasticInstance.LogEndTransaction();

                if (_Resp == true)
                {
                    cBase.CO_EMPR = ConfigurationManager.AppSettings["CO_EMPR"].ToString();
                    cBase.CO_USER_LOGIN = _Usuario.AL_USUA;
                    SEGURIDAD.beTM_OPCION_Consulta _consult = new SEGURIDAD.beTM_OPCION_Consulta();

                    SEGURIDAD.beTM_APLICACION TM_APLICACION = new SEGURIDAD.beTM_APLICACION();
                    SEGURIDAD.beTM_USUARIO TM_USUARIO = new SEGURIDAD.beTM_USUARIO();

                    TM_USUARIO.CO_USUA = _Usuario.CO_USUA;
                    TM_APLICACION.CO_APLICACION = Convert.ToInt32(ConfigurationManager.AppSettings["IDAplicacion"]);

                    _consult.TM_APLICACION = TM_APLICACION;
                    _consult.TM_USUARIO = TM_USUARIO;

                    var _result = _Eject.metListar_OpcionesxCO_USUA(out Mensaje, _consult);

                    if (_result.Length > 0)
                    {
                        //validacion por roles
                        SCALES_WCF.BE_USER _Roles = new SCALES_WCF.BE_USER();
                        if (FormularioValidate != formulario.LoginPrincipal)
                        {
                            if (FormularioValidate == formulario.SupervisorImpresion)
                            {
                                var Validate = from _rol in _Roles.ROLES
                                               where _rol.CO_ROL == "65"
                                               select _rol;

                                if (Validate.ToList().Count > 0)
                                {
                                    AccesFrom = true;
                                    this.Hide(); return;
                                }
                                else
                                {
                                    AccesFrom = false;
                                    cBase.MostrarMensaje("Usuario no tiene el ROL Para esta funcionalidad", cBase.TipMensaje.Exclamation);
                                    this.Hide(); return;
                                }
                            }
                            else
                            {
                                AccesFrom = true;
                                this.Hide();
                                return;
                            }
                        }
                        else
                        {
                            //traemmos mlos roles del usaurio 
                            SCALES_WCF.SCALES_WCFClient _ScaleRole = new SCALES_WCF.SCALES_WCFClient();
                            SCALES_WCF.BE_USER _UsuarioScale = new SCALES_WCF.BE_USER();
                            _UsuarioScale.CO_EMPR = cBase.CO_EMPR;
                            _UsuarioScale.CO_TERM = ConfigurationManager.AppSettings["CO_TERM"].ToString();
                            _UsuarioScale.CO_APLI = ConfigurationManager.AppSettings["IDAplicacion"];
                            _UsuarioScale.CO_USER = txtUsuario.Text.Trim();

                            /*##### WCF #####*/
                            ElasticInstance.LogStartTransaction("Get_Rol_User",
                                new Dictionary<string, string> { { "_UsuarioScale", JsonConvert.SerializeObject(_UsuarioScale) } }
                            );
                            _Roles = _ScaleRole.Get_Rol_User(_UsuarioScale);
                            ElasticInstance.LogEndTransaction();

                            var Validate = from _rol in _Roles.ROLES
                                           where _rol.CO_ROL == "64"
                                           select _rol;

                            if (Validate.ToList().Count > 0)
                            {
                                AccesFrom = true;
                                this.Hide();
                                return;
                            }

                        }
                        if (FormularioValidate == formulario.CambioPeso)
                        {
                            //roles administrador y Capturador
                            var Validate = from _rol in _Roles.ROLES
                                           where _rol.CO_ROL == "66"
                                           select _rol;

                            if (Validate.ToList().Count > 0)
                            {
                                AccesFrom = true;
                                this.Hide();
                                return;
                            }
                            else
                            {
                                AccesFrom = false;
                                cBase.MostrarMensaje("Usuario no tiene el ROL Para esta funcionalidad", cBase.TipMensaje.Exclamation);
                                this.Hide();
                                return;
                            }
                        }
                        if (FormularioValidate == formulario.Configuracion)
                        {  //roles administrador y Balanza
                            var Validate = from _rol in _Roles.ROLES
                                           where _rol.CO_ROL == "65"
                                           select _rol;

                            if (Validate.ToList().Count > 0)
                            {
                                AccesFrom = true;
                                this.Hide(); return;
                            }
                            else
                            {
                                AccesFrom = false;
                                cBase.MostrarMensaje("Usuario no tiene el ROL Para esta funcionalidad", cBase.TipMensaje.Exclamation);
                                this.Hide(); return;
                            }

                        }
                        else
                        {
                            AccesFrom = false;
                            cBase.MostrarMensaje("Usuario no tiene el ROL Para esta funcionalidad", cBase.TipMensaje.Exclamation);
                            this.Hide(); return;
                        }
                    }
                    else
                        cBase.MostrarMensaje("Usuario no tiene acceso a la aplicacion", cBase.TipMensaje.Error);
                }
                else
                {
                    if (Mensaje.Length == 0)
                        cBase.MostrarMensaje("El usuario o contraseña no Coinciden", cBase.TipMensaje.Error);
                    else
                        cBase.MostrarMensaje(Mensaje, cBase.TipMensaje.Error);
                }
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }

        private void txtUsuario_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {                
                txtPassword.Focus();
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnIniciar_Click(null, null);
            }
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
           
        }

        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
         
            if (getLogin == true)
            {
                Application.Exit();
            }
            else
            {
                this.Close();
                AccesFrom = false;
            }
            
        }

    }
}

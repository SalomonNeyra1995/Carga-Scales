using Scales.Helper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;

namespace Scales.Windows.Popup
{
    public partial class frmValidaImpresion : Telerik.WinControls.UI.RadForm
    {
        public bool Acceso = false;
        public string MotivoImpresion = "";
        public int CantImpresiones = 0;
        public int CantCopias = 1;
        //private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public frmValidaImpresion()
        {
            InitializeComponent();
        }
        private void frmValidaImpresion_Load(object sender, EventArgs e)
        {
            rddMotivo.SelectedIndex = 0;
            rddlNumCopias.SelectedIndex = 0;
            rLblMensaje.Text = string.Format(rLblMensaje.Text, CantImpresiones);
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            //Validar
            var mensajeError = "";
            if (txtUsuario.Text.Trim().Length == 0 || txtPassword.Text.Trim().Length == 0)
                mensajeError = "Ingrese usuario y/o password de autorización";
            if (rddMotivo.SelectedIndex == 0)
                mensajeError = "Seleccione un motivo";
            if (mensajeError.Length > 0)
            {
                cBase.MostrarMensaje(mensajeError, cBase.TipMensaje.Error);
                return;
            }

            //Valida Sesion

            Cursor.Current = Cursors.WaitCursor;
            Cursor.Show();
            var _Eject = new SEGURIDAD.IsrvSeguridadClient();
            var _Usuario = new SEGURIDAD.beTM_USUARIO();


            /*##### WCF #####*/
            ElasticInstance.LogStartTransaction("metValidar_Usuario",
                new Dictionary<string, string> {
                        { "txtUsuario", txtUsuario.Text } , { "txtPassword", txtPassword.Text } 
                }
            );
            bool _Resp = _Eject.metValidar_Usuario(out _Usuario, out mensajeError, txtUsuario.Text, txtPassword.Text);
            ElasticInstance.LogEndTransaction();

            if (!_Resp)
            {
                cBase.MostrarMensaje(mensajeError.Length == 0 ? "El usuario o contraseña no Coinciden" : mensajeError, cBase.TipMensaje.Error);
            }
            else
            {
                var _consult = new SEGURIDAD.beTM_OPCION_Consulta();
                _consult.TM_APLICACION = new SEGURIDAD.beTM_APLICACION { CO_APLICACION = Convert.ToInt32(ConfigurationManager.AppSettings["IDAplicacion"]) };
                _consult.TM_USUARIO = new SEGURIDAD.beTM_USUARIO { CO_USUA = _Usuario.CO_USUA };

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("metListar_OpcionesxCO_USUA",
                    new Dictionary<string, string> {
                        { "txtUsuario", txtUsuario.Text } , { "txtPassword", txtPassword.Text }
                    }
                );
                var _result = _Eject.metListar_OpcionesxCO_USUA(out mensajeError, _consult);
                ElasticInstance.LogEndTransaction();

                if (_result.Length <= 0)
                {
                    cBase.MostrarMensaje("Usuario no tiene acceso a la aplicacion", cBase.TipMensaje.Error);
                }
                else
                {
                    var _ScaleRole = new SCALES_WCF.SCALES_WCFClient();
                    var _UsuarioScale = new SCALES_WCF.BE_USER();
                    _UsuarioScale.CO_EMPR = cBase.CO_EMPR;
                    _UsuarioScale.CO_TERM = ConfigurationManager.AppSettings["CO_TERM"].ToString();
                    _UsuarioScale.CO_APLI = ConfigurationManager.AppSettings["IDAplicacion"];
                    _UsuarioScale.CO_USER = txtUsuario.Text.Trim();

                    /*##### WCF #####*/
                    ElasticInstance.LogStartTransaction("Get_Rol_User",
                        new Dictionary<string, string> {
                            { "_UsuarioScale", JsonConvert.SerializeObject(_UsuarioScale) }
                        }
                    );
                    var _Roles = _ScaleRole.Get_Rol_User(_UsuarioScale);
                    ElasticInstance.LogEndTransaction();

                    var Validate = from _rol in _Roles.ROLES
                                   where (_rol.CO_ROL == ConfigurationManager.AppSettings["ROL_BAL"].ToString() || //supervisor
                                          _rol.CO_ROL == ConfigurationManager.AppSettings["ROL_ADM"].ToString())   //administrador 
                                   select _rol;

                    if (Validate.ToList().Count > 0)
                    {
                        /*Here*/
                        //logger.Info("#### frmValidaImpresion.btnIniciar_Click 88 ####");
                        cBase.CO_USER_LOGIN = txtUsuario.Text.Trim();

                        Acceso = true;
                        MotivoImpresion = rddMotivo.Items[rddMotivo.SelectedIndex].Text;
                        CantCopias = int.Parse(rddlNumCopias.Items[rddlNumCopias.SelectedIndex].Text);
                        this.Hide();
                        return;
                    }
                    else
                    {
                        cBase.MostrarMensaje("Usuario no tiene el ROL Para esta funcionalidad", cBase.TipMensaje.Exclamation);
                    }
                }
            }


        }

    }
}

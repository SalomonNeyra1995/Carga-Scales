using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;
using System.IO;
using System.Data;
using System.Configuration;

namespace Scales.Bussines.Logic.Comun
{
    public class EnvioMails
    {
        public static void EnviaMail(MailMessage correo)
        {
            using (correo)
            {
                var smtp = new SmtpClient();
                smtp.Host = ConfigurationManager.AppSettings["SMTP"].ToString();
                smtp.Send(correo);
            }
        }
        public static string CuerpoMail<T>(string nombrePlantilla, T objetoDato)
        {
            string carpetaBase = ConfigurationManager.AppSettings["Path_Mails"].ToString();
            var rutaPlantilla = Path.Combine(carpetaBase, "plantillaMails", nombrePlantilla);
            var cuerpo = File.ReadAllText(rutaPlantilla);
            var cuerpoMail = ReemplazaDatos(objetoDato, cuerpo);

            return cuerpoMail;
        }
        public static MailMessage GeneraCorreo<T>(string nombrePlantilla, T objetoDato, string asunto, DataTable correos,
                                                  Dictionary<DataTable, List<Tuple<string, string, string>>> tablasConf = null,
                                                  string archivoAdjunto = "")
        {

            string carpetaBase = ConfigurationManager.AppSettings["Path_Seida_GHA"].ToString();

            var mEnviador = new MailAddress(ConfigurationManager.AppSettings["MailSender"].ToString(),
                                            ConfigurationManager.AppSettings["Sender"].ToString(),
                                            Encoding.UTF8);

            var rutaPlantilla = Path.Combine(carpetaBase, "plantillaMails", nombrePlantilla);
            var cuerpo = File.ReadAllText(rutaPlantilla);

            var cuerpoMail = ReemplazaDatos(objetoDato, cuerpo);

            if (tablasConf != null)//tablas dinamicas que se mostraran en el correo
            {
                int i = 0;
                foreach (var conData in tablasConf)
                {
                    var confTabla = conData.Value;
                    var tabla = conData.Key;
                    var tablaHtml = ConstruyeTabla(confTabla, tabla);
                    if (tabla.Rows.Count > 0)
                    {
                        cuerpoMail = cuerpoMail.Replace("{VISIBLE_" + i.ToString() + "}", "block");//si hay datos en tabla se muesta 
                        var campoTabla = "{TABLADATOS_" + i.ToString() + "}";
                        cuerpoMail = cuerpoMail.Replace(campoTabla, tablaHtml);
                    }
                    else
                        cuerpoMail = cuerpoMail.Replace("{VISIBLE_" + i.ToString() + "}", "none");//si no hay datos en tabla se oculta

                    i++;
                }
            }

            var correo = new MailMessage();
            correo.Sender = mEnviador;
            correo.From = mEnviador;

            correo.Subject = asunto;
            correo.IsBodyHtml = true;

            foreach (DataRow drMail in correos.Rows)
            {
                if (drMail["DE_EMAIL"] != null)
                    if (!string.IsNullOrEmpty(drMail["DE_EMAIL"].ToString()))
                        correo.To.Add(drMail["DE_EMAIL"].ToString());
            }
            if (!string.IsNullOrEmpty(archivoAdjunto))
            {
                var atch = new Attachment(archivoAdjunto);
                correo.Attachments.Add(atch);
            }
            correo.BodyEncoding = Encoding.UTF8;
            correo.Body = cuerpoMail;
            correo.Priority = MailPriority.Normal;

            return correo;
        }
        private static string ReemplazaDatos(object objBase, string cuerpoMail)
        {
            var props = objBase.GetType().GetProperties();
            foreach (var propertyInfo in props)
            {
                var valorAtr = propertyInfo.GetValue(objBase, null);
                cuerpoMail = cuerpoMail.Replace("{" + propertyInfo.Name.ToUpper() + "}", (valorAtr ?? "").ToString().Replace("\n", "<br>"));
            }
            return cuerpoMail;
        }

        private static string ConstruyeTabla(List<Tuple<string, string, string>> columnFila, DataTable data)
        {
            var strTabla = new StringBuilder();

            strTabla.Append("<tr>");
            foreach (var conf in columnFila)
            {
                strTabla.Append("<th>");
                strTabla.Append(conf.Item2);
                strTabla.Append("</th>");
            }
            strTabla.Append("</tr>");

            foreach (DataRow dr in data.Rows)
            {
                strTabla.Append("<tr>");
                foreach (var conf in columnFila)
                {
                    if (string.IsNullOrEmpty(conf.Item3))
                        strTabla.Append("<td>");
                    else
                    {
                        if (dr.Table.Columns.Contains(conf.Item3))
                            strTabla.Append(string.Format("<td class='{0}'>", dr[conf.Item3]));
                        else
                            strTabla.Append("<td>");
                    }
                    strTabla.Append(dr[conf.Item1]);
                    strTabla.Append("</td>");
                }
                strTabla.Append("</tr>");
            }

            return strTabla.ToString();
        }
    }
}

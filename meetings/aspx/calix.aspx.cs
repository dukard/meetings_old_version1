using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;


namespace meetings.aspx
{
    public partial class calix : System.Web.UI.Page
    {
        string error_sender;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                /*string elmensaje = @"<html>
                          <body>
                          <head><title></title></head>
                          <center>
                          <table style='background-color:#0C7FA8;color:#FFFFFF' border='0' width='550' height='300'>
                            <tr>
                              <td  valign = 'top'>
                                  <font face = 'arial' size = '3'>
                                   Por medio de la presente se le invita a la Junta de: (departamento) <br/><br/>
                                   Que se llevará acabo el día: (fecha) a las(hora) horas.<br/><br/>
                                   Recuerde presentar éste código QR para registrar la asistencia.</font>
                                   <br/><br/><br/><br/>
                                 <img src=cid:myImageID>
                              </td>
                          </tr>
                          </table>
                          </center>
                          </body>
                          </html>";*/

                string departamento = "AUTOS NUEVOS";
                string fecha = "31/05/2022";
                string hora="09:00";

                         string elmensaje = "<html>" +
                                            "<body>" +
                                            "<head><title></title></head>" +
                                            "<center>" +
                                            "<table style='background-color:#0C7FA8;color:#FFFFFF' border='0' width='550' height='300'>" +
                                             "<tr>" +
                                             "<td valign = 'top'>" +
                                             "<font face = 'arial' size = '3'>" +
                                             "Por medio de la presente se le invita a la Junta de: " + departamento + " <br/><br/>" +
                                             "Que se llevará acabo el día: " + fecha + " a las " + hora + " horas.<br/><br/>" +
                                             "Recuerde presentar éste código QR para registrar la asistencia.</font>" +
                                             "<br/><br/><br/><br/>" +
                                             "<img src=cid:myImageID>" +
                                             "</td>" +
                                             "</tr>" +
                                             "</table>" +
                                             "</center>" +
                                             "</body>" +
                                             "</html>";


                if (sendero("caronemsg@carone.com.mx","jorantes@carone.com.mx,caronesite@gmail.com","" ,"","prueba","",elmensaje,"ansinaes"))
                {
                    //
                }
                else
                {
                    //
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
            }
        }

        private bool sendero(String from, String to, String cc, String bcc, String subject, String text, String html, String pass)
        {
            try
            {
                int i;
                MailMessage correo1 = new MailMessage();
                SmtpClient smtp1 = new SmtpClient();
                if (from == "") return false;
                else correo1.From = new MailAddress(from);
                if (to == "") return false;
                else
                {
                    string[] para = Regex.Split(to, ",");
                    for (i = 0; i < para.Length; i++)
                    {
                        if (para[i].ToString() != "") correo1.To.Add(para[i]);
                    }
                }
                if (cc != "")
                {
                    string[] copias = Regex.Split(cc, ",");
                    for (i = 0; i < copias.Length; i++)
                    {
                        if (copias[i] != "") correo1.CC.Add(copias[i]);
                    }
                }
                if (bcc != "")
                {
                    string[] hiden_copias = Regex.Split(bcc, ",");
                    for (i = 0; i < hiden_copias.Length; i++)
                    {
                        if (hiden_copias[i] != "") correo1.Bcc.Add(hiden_copias[i]);
                    }
                }

                //Add Image
                LinkedResource theEmailImage = new LinkedResource(base.Server.MapPath("~/qrs/16_24.png"));
                theEmailImage.ContentId = "myImageID";

                correo1.Subject = subject;
                AlternateView item = AlternateView.CreateAlternateViewFromString(text, null, "text/plain");
                AlternateView view2 = AlternateView.CreateAlternateViewFromString(html, null, "text/html");
                view2.LinkedResources.Add(theEmailImage);
                correo1.Body = "";
                correo1.IsBodyHtml = true;
                correo1.AlternateViews.Add(item);
                correo1.AlternateViews.Add(view2);
                correo1.Priority = MailPriority.Normal;

                smtp1.Host = "192.168.11.97";
                smtp1.Port = 25;

                smtp1.Credentials = new NetworkCredential(from, pass);
                smtp1.Send(correo1);
                correo1 = null;
                smtp1 = null;
                item = null;
                view2 = null;
                return true;
            }
            catch (Exception er)
            {
                error_sender = er.ToString();
                return false;
            }
        }








    }
}
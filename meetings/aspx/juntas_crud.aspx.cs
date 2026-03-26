using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using intra_library;
using Gma.QrCodeNet.Encoding;
using Gma.QrCodeNet.Encoding.Windows.Render;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;
using System.Text.RegularExpressions;
using System.Net;
using System.Net.Mail;
using Newtonsoft.Json;
using System.Text;

namespace meetings.aspx
{
    public partial class juntas_crud : System.Web.UI.Page
    {
        string error;
        public DataTable dt;
        string cadenota, error_sender;

        protected void Page_Load(object sender, EventArgs e)
        {
            int i;
            string cad="";

            try
            {
                funciones obj = new funciones();

                //postback
                if (Page.IsPostBack)
                {
                    if (cmd.Value == "nuevo") nuevo();
                    //if (cmd.Value == "editar") editar();
                }
                else
                {
                    if ((Request.QueryString["cmd"] != null) || (Request.QueryString["cmd"] != ""))
                    {
                        cmd.Value = Request.QueryString["cmd"];

                        if (cmd.Value == "nuevo")
                        {
                            if ((Request.QueryString["idadmin"] != null) || (Request.QueryString["idadmin"] != ""))
                            {
                                idadmin.Value = Request.QueryString["idadmin"];
                                if (obj.conexion("cons", "select * from Tadministradores where id=" + idadmin.Value))
                                {
                                    if (obj.dt.Rows.Count < 1 || obj.dt.Rows.Count > 1)
                                    {
                                        Response.Write(obj.error);
                                        obj.dt.Dispose();
                                    }
                                    else
                                    {
                                        id_.Value = obj.dt.Rows[0][0] + "," + obj.dt.Rows[0][1] + "," + obj.dt.Rows[0][2] + "," + obj.dt.Rows[0][3] + "," + obj.dt.Rows[0][4] + "," + obj.dt.Rows[0][5] + "," + obj.dt.Rows[0][6] + "," + obj.dt.Rows[0][7] + "," + obj.dt.Rows[0][8] + "," + obj.dt.Rows[0][9];
                                        marca.Value = obj.dt.Rows[0][1].ToString();
                                        agencia.Value = obj.dt.Rows[0][2].ToString();
                                        obj.dt.Dispose();

                                        //show objetivos
                                        if (obj.conexion("cons", "select * from Tobjetivos where idadmin='" + Request.QueryString["idadmin"] + "'"))
                                        {
                                            if (obj.dt.Rows.Count < 1)
                                            {
                                                Response.Write(obj.error);
                                                obj.dt.Dispose();
                                            }
                                            else
                                            {
                                                cad = "<table id='tablaobj' border='0' cellspacing='0' cellpadding='0'>";

                                                for (i = 0; i < obj.dt.Rows.Count; i++)
                                                {
                                                    cad += "\n<tr><td><input type='checkbox'' value='" + i + "'>&nbsp;&nbsp;<font size='2'><span id='o" + i + "'>-&nbsp;" + obj.dt.Rows[i][1] + "</span></font><br/><br/></td></tr>";
                                                }

                                                cad += "</table>";

                                                losobjetivos.Controls.Add(new LiteralControl(cad));
                                                obj.dt.Dispose();
                                            }
                                        }
                                        else
                                        {
                                            Response.Write(obj.error);
                                        }

                                        if (obj.conexion("cons", "select distinct departamento from Tparticipantes with (nolock) where idadmin='" + idadmin.Value + "' order by departamento"))
                                        {
                                            ddl1.DataSource = obj.dt;
                                            obj.dt.Dispose();
                                            ddl1.DataValueField = "departamento";
                                            ddl1.DataTextField = "departamento";
                                            ddl1.DataBind();
                                        }
                                        else
                                        {
                                            Response.Write("<center>" + obj.error + "</center>");
                                            obj.dt.Dispose();
                                        }
                                    }
                                }
                                else
                                {
                                    Response.Write(obj.error);
                                }
                            }
                        }
                        else if (cmd.Value == "editar")
                        {
                            if ((Request.QueryString["idcrud"] != null) || (Request.QueryString["idcrud"] != ""))
                            {
                                idcrud.Value = Request.QueryString["idcrud"];
                            }
                        }
                    }
                }  //end no postback
            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
            }
        }  // end load

        
        protected void nuevo()
        {
            try
            {
                int i,k;
                laberror.Text = "";
                cadenota = "";
                laberror.Visible = false;
                string elmensaje;

                funciones obj = new funciones();

                //participantes                
                if (obj.conexion("cons", "select * from Tparticipantes where idadmin='" + idadmin.Value + "' and departamento='" + ddl1.Text + "'"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        Response.Write(obj.error);
                        obj.dt.Dispose();
                    }
                    else
                    {
                        for (i = 0; i < obj.dt.Rows.Count; i++)
                        {
                            cadenota += obj.dt.Rows[i][0] + "%|" + obj.dt.Rows[i][5] + "%|" + obj.dt.Rows[i][6] + "%|" + obj.dt.Rows[i][7] + obj.dt.Rows[i][9] + "%|" + obj.dt.Rows[i][10] + "%|" + obj.dt.Rows[i][11] + "%|" + obj.dt.Rows[i][12] + "$#";
                        }

                        if (cadenota != "") participantes.Value = cadenota.Substring(0, (cadenota.Length - 2));

                        if (objetivos.Value != "") objetivos.Value = objetivos.Value.Substring(0, (objetivos.Value.Length - 2));

                        obj.dt.Dispose();
                    }
                }
                else
                {
                    Response.Write(obj.error);
                }

                if (!insert_junta())
                {
                    Response.Write(error);
                    return;
                }

                snuevo.Visible = false;
                Response.Write("<center>Junta Agendada...</center>");

                //extraer idjunta
                if (obj.conexion("cons", "select max(id) as idjunta from tjuntas where idadmin='" + idadmin.Value + "' and departamento='" + ddl1.Text + "'"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        Response.Write(obj.error);
                        obj.dt.Dispose();
                    }
                    else
                    {
                        string[] pedazos1, pedazos2;
                        string idjuntita = obj.dt.Rows[0][0].ToString();
                        obj.dt.Dispose();
                        pedazos1 = Regex.Split(participantes.Value, "\\$\\#");

                        for (i = 0; i < pedazos1.Length; i++)
                        {
                            pedazos2 = Regex.Split(pedazos1[i],"\\%\\|");
                            //Response.Write("idjunta: " + idjuntita + " idparticipante:" + pedazos2[0] + "<br/>");
                            
                            QrEncoder QRencode = new QrEncoder(ErrorCorrectionLevel.H);
                            QrCode QRCode = new QrCode();
                            QRencode.TryEncode("http://prospectos.carone.com.mx:8880/meetings/asistencia.aspx?ticket=" + idjuntita + ":" + pedazos2[0], out QRCode);
                            GraphicsRenderer renderer = new GraphicsRenderer(new FixedCodeSize(400, QuietZoneModules.Zero), Brushes.Black, Brushes.White);
                            MemoryStream ms = new MemoryStream();
                            renderer.WriteToStream(QRCode.Matrix, ImageFormat.Png, ms);
                            var ImgTemp = new Bitmap(ms);
                            var imagen = new Bitmap(ImgTemp, new Size(new Point(200, 200)));

                            if (!Directory.Exists(base.Server.MapPath("~/qrs/")))
                            {
                                Directory.CreateDirectory(Server.MapPath("~/qrs/"));
                            }

                            if (!existe_archivo(idjuntita + "_" + pedazos2[0] + ".png"))
                            {
                                imagen.Save(base.Server.MapPath("~/qrs/" + idjuntita + "_" + pedazos2[0] + ".png"), ImageFormat.Png);
                                //Response.Write("qr generado...");
                                
                                
                                
                                elmensaje = "<html>" +
                                            "<body>" +
                                            "<head><title></title></head>" +
                                            "<center>" +
                                            "<table style='background-color:#0C7FA8;color:#FFFFFF' border='0' width='550' height='300'>" +
                                             "<tr>" +
                                             "<td valign = 'top'>" +
                                             "<font face = 'arial' size = '3'>" +
                                             "Por medio de la presente se le invita a la Junta de: " + ddl1.Text + "<br/><br/>" +
                                             "Que se llevará acabo el día: " + fecha1.Value + " a las " + horas.Value + " horas.<br/><br/>" +
                                             "Recuerde presentar éste código QR para registrar la asistencia.</font>" +
                                             "<br/><br/><br/><br/>" +
                                             "<img src=cid:myImageID>" +
                                             "</td>" +
                                             "</tr>" +
                                             "</table>" +
                                             "</center>" +
                                             "</body>" +
                                             "</html>";

                                if (sendero("caronemsg@carone.com.mx", pedazos2[2].ToString(), "", "", "Meeting: " + idjuntita, "", elmensaje, "ansinaes", idjuntita + "_" + pedazos2[0] + ".png"))
                                {
                                    Response.Write("<br/><br/><center>Correo Enviado a:&nbsp;&nbsp;&nbsp;" + pedazos2[1] + "&nbsp;&nbsp;&nbsp;" + pedazos2[2] + "</center>");
                                }
                                else
                                {
                                    Response.Write("<br/><br/><center>No se pudo enviar correo a:&nbsp;&nbsp;&nbsp;" + pedazos2[1] + "&nbsp;&nbsp;&nbsp;" + pedazos2[2] + "</center>");
                                }


                                //NOTIFICACIONES
                                string iostoken = "", androidtoken = "";

                                if (pedazos2[6].ToString() == "ios")
                                {
                                    iostoken = pedazos2[7].ToString();
                                }
                                else if (pedazos2[6].ToString() == "android")
                                {
                                    androidtoken = pedazos2[7].ToString();
                                }


                                RN_function4(iostoken,androidtoken);

                            }
                            else
                            {
                                Response.Write(idjuntita + "_" + pedazos2[0] + ".png" + "ya existe...");
                            }
                        }
                    }
                }
                else
                {
                    Response.Write(obj.error);
                }


            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private void RN_function4(String iostoken, String androidtoken)
        {
            int i;

            if (iostoken.Trim() != "")
            {
                String[] arr_tokens = Regex.Split(iostoken, ",");

                for (i = 0; i < arr_tokens.Length; i++)
                {
                    if (arr_tokens[i].Trim() != "")
                    {
                        rn_ios4(arr_tokens[i].Trim());
                        System.Threading.Thread.Sleep(5000);
                    }
                }
            }

            if (androidtoken.Trim() != "")
            {
                String[] device_tokens = Regex.Split(androidtoken, ",");

                for (i = 0; i < device_tokens.Length; i++)
                {
                    if (device_tokens[i].Trim() != "")
                    {
                        rn_android4(device_tokens[i].Trim());
                        System.Threading.Thread.Sleep(5000);
                    }
                }
            }
        }

        public void rn_ios4(String tokendevice)
        {
            try
            {
                using (var wc = new MyWebClient { Encoding = System.Text.Encoding.UTF8 })
                {
                    ServicePointManager.Expect100Continue = true;
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3;
                    String baseurl = "https://192.168.11.171:8010/api/main/Sender?token=" + tokendevice;
                    ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                    String respuesta = wc.DownloadString(baseurl).ToString();
                }
            }
            catch (Exception er)
            {
                String elerror = "Error: " + er.ToString();
            }
        }

        public static bool AcceptAllCertifications(object sender, System.Security.Cryptography.X509Certificates.X509Certificate certification, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

        class MyWebClient : WebClient
        {
            protected override WebRequest GetWebRequest(Uri address)
            {
                HttpWebRequest request = base.GetWebRequest(address) as HttpWebRequest;
                return request;
            }
        }

        public void rn_android4(String tokendevice)
        {
            try
            {
                WebRequest tRequest = WebRequest.Create("https://fcm.googleapis.com/fcm/send");
                tRequest.Method = "post";
                //serverKey - Key from Firebase cloud messaging server  
                tRequest.Headers.Add(string.Format("Authorization: key={0}", "AAAAfQta6BI:APA91bG9e4I3s3Sflt-V8o3VVr5jAU8BUctt93H8imrth9UcmvvLKz-3zil4CziKuyRcXodYXM9MUqlxpylZjinQ4HrmBlROOZAwMmoSI1OP6xz4894MFfuT8S5j2IrIUs8hVXw5eKVr"));
                //Sender Id - From firebase project setting  
                tRequest.Headers.Add(string.Format("Sender: id={0}", "537061419026"));
                tRequest.ContentType = "application/json";
                var payload = new
                {
                    to = tokendevice,
                    priority = "high",
                    content_available = true,
                    /*notification = new
                    {
                        body = "Tienes Junta",
                        title = "CarOneMeetings",
                        badge = 1
                    },*/
                    data = new
                    {
                        key1 = "CarOneMeetings",
                        key2 = "Junta"
                    }

                };

                string postbody = JsonConvert.SerializeObject(payload).ToString();
                Byte[] byteArray = Encoding.UTF8.GetBytes(postbody);
                tRequest.ContentLength = byteArray.Length;
                using (Stream dataStream = tRequest.GetRequestStream())
                {
                    dataStream.Write(byteArray, 0, byteArray.Length);
                    using (WebResponse tResponse = tRequest.GetResponse())
                    {
                        using (Stream dataStreamResponse = tResponse.GetResponseStream())
                        {
                            if (dataStreamResponse != null) using (StreamReader tReader = new StreamReader(dataStreamResponse))
                                {
                                    String sResponseFromServer = tReader.ReadToEnd();
                                    //result.Response = sResponseFromServer;
                                }
                        }
                    }
                }
            }
            catch (Exception er)
            {
                //laescritura += "noti: " + er.ToString() + "\n";

            }
        }

        /*protected void editar()
        {
            try
            {
                laberror.Visible = false;
                if (!editar_participantes(ids.Value, t1.Text.Trim(), t2.Text.Trim(), t3.Text.Trim()))
                {
                    Response.Write(error);
                }

                pan3.Visible = true;
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }*/

        public bool insert_junta()
        {
            funciones obj = new funciones();

            DateTime hoy= DateTime.Now;

            if (obj.conexion("mod", "insert into Tjuntas values('" + idadmin.Value + "','" + marca.Value + "','" + agencia.Value + "','" + ddl1.Text + "','" + participantes.Value + "','" + objetivos.Value + "','" + fecha1.Value + "','" + horas.Value + "','','" + (hoy.ToString("dd") + "/" + hoy.ToString("MM") + "/" + hoy.ToString("yyyy")) + "','" + (hoy.ToString("HH") + ":" + hoy.ToString("mm")) + "')"))
            {
                obj = null;
                return true;
            }
            else
            {
                error = "Error insertar Tjuntas: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        /*public bool editar_participantes(String ids, String nombre, String email, String telefono)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "update Tparticipantes set nombre='" + nombre + "', email='" + email + "',telefono='" + telefono + "' where id=" + ids))
            {
                obj = null;
                return true;
            }
            else
            {
                error = "Error editar Tparticipantes: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }
        */

        private bool sendero(String from, String to, String cc, String bcc, String subject, String text, String html, String pass,String QRimage)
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
                LinkedResource theEmailImage = new LinkedResource(base.Server.MapPath("~/qrs/" + QRimage));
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


        private bool existe_archivo(String cad)
        {
            return File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/qrs/" + cad));
        }




    }
}
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using intra_library;

namespace meetings.aspx
{
    public partial class acuerdos : System.Web.UI.Page
    {
        funciones obj = new funciones();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                //postback
                if (Page.IsPostBack)
                {
                    if (cmd.Value == "nuevo") nuevo();
                }
                else
                {
                    if ((Request.QueryString["idjunta"] != null) || (Request.QueryString["idjunta"] != ""))
                    {
                        idjunta.Value = Request.QueryString["idjunta"];
                        if (obj.conexion("cons", "select acuerdos from Tjuntas where id=" + idjunta.Value))
                        {
                            if (obj.dt.Rows.Count < 1 || obj.dt.Rows.Count > 1)
                            {
                                Response.Write(obj.error);
                                obj.dt.Dispose();
                            }
                            else
                            {
                                tacuerdos.Text = obj.dt.Rows[0][0].ToString().Trim();
                                obj.dt.Dispose();
                            }
                        }
                        else
                        {
                            Response.Write(obj.error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write(ex.ToString());
            }
        }

        protected void nuevo()
        {
            try
            {
                //acuerdos                
                if (obj.conexion("mod", "update Tjuntas set acuerdos='" + tacuerdos.Text.Trim() + "' where id=" + idjunta.Value))
                {
                    Response.Write("Acuerdos Guardado...");

                }
                else
                {
                    Response.Write(obj.error);
                }
                contenedor.Visible = false;
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }














    }
}
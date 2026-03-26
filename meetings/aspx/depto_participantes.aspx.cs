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
    public partial class depto_participantes : System.Web.UI.Page
    {
        string error;
        public DataTable dt;

        protected void Page_Load(object sender, EventArgs e)
        {
            int i;
            string departamento;
            funciones obj = new funciones();

            //Response.Write(Request.QueryString["idadmin"] + "<br/>" + Request.QueryString["dpto"]);
            if ((Request.QueryString["idadmin"] != null) || (Request.QueryString["idadmin"] != "") || (Request.QueryString["dpto"] != null) || (Request.QueryString["dpto"] != ""))
            {
                try
                {
                    if (Request.QueryString["dpto"] == "FandI") departamento = "F&I";
                    else departamento = Request.QueryString["dpto"];

                    if (obj.conexion("cons", "select * from Tparticipantes where idadmin='" + Request.QueryString["idadmin"] + "' and departamento='" + departamento + "'"))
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
                                Response.Write("<font size='2'>-&nbsp;" + obj.dt.Rows[i][5] + "&nbsp;&nbsp;" + obj.dt.Rows[i][6] + "&nbsp;&nbsp;" + obj.dt.Rows[i][7] + "</font><br/><br/>");
                            }
                            obj.dt.Dispose();
                        }
                    }
                    else
                    {
                        Response.Write(obj.error);
                    }
                }
                catch(Exception ex)
                {
                    Response.Write(ex.ToString());
                }
            }
        }







    }
}
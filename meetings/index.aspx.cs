using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Web.SessionState;
using System.Data;
using System.Data.SqlClient;
using intra_library;

namespace meetings
{
    public partial class index : System.Web.UI.Page
    {
        string error,ids;


        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void b1_Click(object sender, EventArgs e)
        {
            try
            {
                if (Page.IsValid)
                {
                    if (login_me(tblogin.Text.Trim(), tbpass.Text.Trim()))
                    {
                        FormsAuthentication.RedirectFromLoginPage(tblogin.Text, false);
                        Response.Redirect("~/aspx/meetings_admin.aspx?idadmin=" + ids);
                        //Response.Redirect("~/aspx/calix.aspx");
                    }
                    else
                    {
                        laberror.Text = error;
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }

        }

        public bool login_me(String login, String pass)
        {
            funciones obj = new funciones();
            if (obj.conexion("cons", "select * from Tadministradores where login='" + login + "' AND pass='" + pass + "'"))
            {
                if (obj.dt.Rows.Count < 1 || obj.dt.Rows.Count > 1)
                {
                    error = "login o password incorrecto";
                    obj.dt.Dispose();
                    obj.dt = null;
                    obj = null;
                    return false;
                }
                else
                {
                    ids = obj.dt.Rows[0][0].ToString();
                    obj.dt.Dispose();   
                    return true;
                }
            }
            else
            {
                error = obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }








    }
}
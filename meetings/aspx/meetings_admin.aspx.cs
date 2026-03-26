using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace meetings.aspx
{
    public partial class meetings_admin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["idadmin"]);
            if ((Request.QueryString["idadmin"] != null) || (Request.QueryString["idadmin"] != ""))
            {
                //datos del admin
                idadmin.Value = Request.QueryString["idadmin"];                
            }
        }







    }
}
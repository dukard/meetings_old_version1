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
    public partial class juntas : System.Web.UI.Page
    {
        string error;
        public DataTable dt;

        protected void Page_Load(object sender, EventArgs e)
        {

            //postback
            if (Page.IsPostBack)
            {
                //if (cmd.Value == "nuevo") nuevo();
                //if (cmd.Value == "editar") editar();
            }
            else
            {
                //Response.Write(Request.QueryString["idadmin"]);
                if ((Request.QueryString["idadmin"] != null) || (Request.QueryString["idadmin"] != ""))
                {
                    //datos del admin
                    idadmin.Value = Request.QueryString["idadmin"];
                }
            }

            try
            {
                if (func_juntas())
                {
                    gv.DataSource = dt;
                    dt.Dispose();
                    gv.DataBind();
                    pan3.Visible = true;
                }
                else
                {
                    if (error == "Sin Datos")
                    {
                        pan3.Visible = false;
                        Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");
                    }
                    else
                    {
                        Response.Write(error);
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }


        }

        public bool func_juntas()
        {

            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select id,idadmin,departamento,fechajunta,horajunta,fecha,hora from Tjuntas with (nolock) where idadmin='" + idadmin.Value + "' order by id"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        obj.dt.Dispose();
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.dt.Dispose();
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                return false;
            }
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        gv.HeaderRow.Cells[0].Text = "Id";
                        gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[1].Text = "IdAdmin";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "Departamento";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Fecha Junta";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Hora Junta";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;                        
                        gv.HeaderRow.Cells[5].Text = "Fecha";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[6].Text = "Hora";
                        gv.HeaderRow.Cells[6].HorizontalAlign = HorizontalAlign.Left;
                    }

                    Panel div = new Panel();
                    String ids = e.Row.Cells[0].Text.ToString();
                    div.ID = "nek0_" + ids;
                    div.Controls.Add(new LiteralControl(ids));
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[0].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek1_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[1].Text.Trim()));
                    e.Row.Cells[1].Text = "";
                    e.Row.Cells[1].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek2_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[2].Text.Trim()));
                    e.Row.Cells[2].Text = "";
                    e.Row.Cells[2].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek3_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[3].Text.Trim()));
                    e.Row.Cells[3].Text = "";
                    e.Row.Cells[3].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek4_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[4].Text.Trim()));
                    e.Row.Cells[4].Text = "";
                    e.Row.Cells[4].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek5_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[5].Text.Trim()));
                    e.Row.Cells[5].Text = "";
                    e.Row.Cells[5].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek6_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[6].Text.Trim()));
                    e.Row.Cells[6].Text = "";
                    e.Row.Cells[6].Controls.Add(div);
                    div = null;

                    /*div = new Panel();
                    div.ID = "nek8_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[8].Text.Trim()));
                    e.Row.Cells[8].Text = "";
                    e.Row.Cells[8].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek9_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[9].Text.Trim()));
                    e.Row.Cells[9].Text = "";
                    e.Row.Cells[9].Controls.Add(div);
                    div = null;*/

                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }







    }
}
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
    public partial class plandetrabajo : System.Web.UI.Page
    {
        string error;
        public DataTable dt;

        protected void Page_Load(object sender, EventArgs e)
        {
            //Response.Write(Request.QueryString["idjunta"] + " " + Request.QueryString["idadmin"]);
            //postback
            if (Page.IsPostBack)
            {
                try
                {
                    if (cmd.Value == "nuevo") nuevo();
                    if (cmd.Value == "editar") editar();
                    if (cmd.Value == "borrar") borrar();
                    if (!laberror.Visible)
                    {
                        cmd.Value = "";
                    }
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }
            else
            {
                if ((Request.QueryString["idjuna"] != null) || (Request.QueryString["idjunta"] != "") || (Request.QueryString["idadmin"] != null) || (Request.QueryString["idadmin"] != ""))
                {
                    idjunta.Value = Request.QueryString["idjunta"];
                    idadmin.Value = Request.QueryString["idadmin"];
                }                    
            }

            llena_datos();
        }

        protected void llena_datos()
        {
            try
            {
                if (func_planesdetrabajo())
                {
                    gv.DataSource = dt;
                    dt.Dispose();
                    gv.DataBind();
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
                        dt.Dispose();
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        public bool func_planesdetrabajo()
        {
            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select * from Tpdetrabajo with (nolock) where idjunta='" + idjunta.Value + "' order by idjunta"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        error = "Sin Datos";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return false;
                    }
                    else
                    {
                        dt = obj.dt.Copy();
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                        return true;
                    }
                }
                else
                {
                    error = obj.error;
                    obj.dt.Dispose();
                    obj.error = null;
                    obj = null;
                    return false;
                }
            }
            catch (Exception er)
            {
                error = er.ToString();
                obj = null;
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
                        gv.HeaderRow.Cells[1].Text = "IdJunta";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "IdAdmin";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Acción";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Responsable";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[5].Text = "Fecha de Compromiso";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[6].Text = "Observaciones";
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

                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        protected void nuevo()
        {
            try
            {
                laberror.Text = "";
                laberror.Visible = false;
                if (!insert_plan(t1.Text.Trim(), t2.Text.Trim(), t3.Text.Trim(), fecha.Value))
                {
                    Response.Write(error);
                }

                pan3.Visible = true;
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        protected void editar()
        {
            try
            {
                laberror.Visible = false;
                if (!editar_plan(ids.Value, t1.Text.Trim(), t2.Text.Trim(), t3.Text.Trim(),fecha.Value))
                {
                    Response.Write(error);
                }

                pan3.Visible = true;
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        protected void borrar()
        {
            try
            {
                laberror.Visible = false;
                if (!borrar_plan(ids.Value))
                {
                    Response.Write(error);
                }

                pan3.Visible = true;

            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        public bool insert_plan(String accion, String responsable, String observacion, String fecha)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "insert into Tpdetrabajo values('" + idjunta.Value + "','" + idadmin.Value + "','" + accion + "','" + responsable + "','" + fecha + "','" + observacion + "')"))
            {
                obj = null;
                return true;
            }
            else
            {
                error = "Error insertar Tpdetrabajo: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool editar_plan(String ids, String accion, String responsable, String observacion, String fecha)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "update Tpdetrabajo set accion='" + accion + "', responsable='" + responsable + "',fechacompromiso='" + fecha + "', observaciones='" + observacion + "' where id=" + ids))
            {
                obj = null;
                return true;
            }
            else
            {
                error = "Error editar Tpdetrabajo: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }

        public bool borrar_plan(string ids)
        {
            funciones obj = new funciones();
            if (obj.conexion("mod", "delete from Tpdetrabajo where id=" + ids))
            {
                obj = null;
                return true;
            }
            else
            {
                error = "Error borrar Tpdetrabajo: " + obj.error;
                obj.error = null;
                obj = null;
                return false;
            }
        }




    }
}
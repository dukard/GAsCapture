using intra_library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GAsCapture.aspx
{
    public partial class cat1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                try
                {
                    if (cmd.Value == "nuevo") nuevo();
                    if (cmd.Value == "editar") editar();
                    if (cmd.Value == "borrar") borrar();
                    if (!laberror.Visible) cmd.Value = "";
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }

            llena_datos();
        }


        protected void llena_datos()
        {
            funciones obj = new funciones();

            try
            {
                /////////////  LLENA GRID
                if (obj.conexion("cons", "select * from Tcattarjetas with(nolock) order by tarjeta,tipodeuso"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        obj = null;
                        pan3.Visible = false;
                        Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");

                        /*Response.Write("<center>Sin Datos</center>");
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;*/
                    }
                    else
                    {
                        gv.DataSource = obj.dt;
                        obj.dt.Dispose();
                        gv.DataBind();
                        pan3.Visible = true;
                    }
                }
                else
                {
                    if (obj.error == "Sin Datos")
                    {
                        obj = null;
                        pan3.Visible = false;
                        Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");
                    }
                    else
                    {
                        Response.Write(obj.error);
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                    }
                }
                ///////////////////////////////////////

                //LLENA COMBO
                tarjeta.Items.Add("Tarjeta 1");
                tarjeta.Items.Add("Tarjeta 2");
                tarjeta.Items.Add("Tarjeta 3");
                tarjeta.Items.Add("Tarjeta 4");
                tarjeta.Items.Add("Tarjeta 5");
                tarjeta.Items.Add("Tarjeta 6");
                tarjeta.Items.Add("Tarjeta 7");
                tarjeta.Items.Add("Tarjeta 8");
                tarjeta.Items.Add("Tarjeta 9");
                tarjeta.Items.Add("Tarjeta 10");
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }

        protected void nuevo()
        {
            try
            {
                funciones obj1 = new funciones();
                if (obj1.conexion("mod", "insert into Tcattarjetas values('" + tarjeta.Text + "','" + t1.Text.Trim() + "')"))
                {
                    cmd.Value = "";
                    obj1 = null;
                }
                else
                {
                    string error = "Error insertar Tcattarjetas: " + obj1.error;
                    obj1 = null;
                    Response.Write(error);
                }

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
                funciones obj = new funciones();
                if (obj.conexion("mod", "update Tcattarjetas set tarjeta='" + tarjeta.Text + "', tipodeuso='" + t1.Text.Trim() + "' where id=" + ids.Value))
                {
                    cmd.Value = "";
                    obj = null;
                }
                else
                {
                    string error = "Error editar Tcattarjetas: " + obj.error;
                    obj = null;
                    Response.Write(error);
                }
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
                funciones obj = new funciones();
                if (obj.conexion("mod", "delete from Tcattarjetas where id=" + ids.Value))
                {
                    cmd.Value = "";
                    obj = null;
                }
                else
                {
                    string error = "Error borrar Tcattarjetas: " + obj.error;
                    obj = null;
                    Response.Write(error);
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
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
                        gv.HeaderRow.Cells[1].Text = "Tarjeta";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "Tipo de Uso";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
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

                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }



    }
}
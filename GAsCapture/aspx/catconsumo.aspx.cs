using intra_library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GAsCapture.aspx
{
    public partial class catconsumo : System.Web.UI.Page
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


        protected void guion()
        {
            funciones obj = new funciones();
            try
            {
                ///////////// LLENA COMBO Y ARRAY
                if (obj.conexion("cons", "select * from Tcattarjetas with (nolock) order by tarjeta,tipodeuso"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        Response.Write("<center>Catalogo Sin Datos</center>");
                        obj.dt.Dispose();
                    }
                    else
                    {
                        //mientras
                        ///ddl1.DataSource = obj.dt;
                        //obj.dt.Dispose();
                        //obj.dt = null;
                        //ddl1.DataValueField = "clave";
                        //ddl1.DataTextField = "fuente";
                        //ddl1.DataBind();

                        int i;
                        string cad = "var tarjetas = [\n";
                        string anterior = obj.dt.Rows[0][1].ToString();
                        tarjeta.Items.Add(anterior);

                        for (i = 0; i < obj.dt.Rows.Count; i++)
                        {
                            cad += "['" + obj.dt.Rows[i][1] + "', '" + obj.dt.Rows[i][2] + "'],\n";
                            if (anterior != obj.dt.Rows[i][1].ToString())
                            {
                                anterior = obj.dt.Rows[i][1].ToString();
                                tarjeta.Items.Add(obj.dt.Rows[i][1].ToString());
                            }
                        }

                        cad = cad.Substring(0, (cad.Length - 2));
                        cad += "\n];\n\n";
                        obj.dt.Dispose();
                        Response.Write(cad);
                    }
                }
                else
                {
                    Response.Write("<center>" + obj.error + "</center>");
                }
                ///////////////////////////////////////

                ///////////// LLENA COMBO TIPO DE AUTO
                if (obj.conexion("cons", "select * from Tcattipoauto with (nolock) order by tipodeauto"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        Response.Write("<center>Catalogo Sin Datos</center>");
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                    }
                    else
                    {
                        //mientras
                        ///ddl1.DataSource = obj.dt;
                        //obj.dt.Dispose();
                        //obj.dt = null;
                        //ddl1.DataValueField = "clave";
                        //ddl1.DataTextField = "fuente";
                        //ddl1.DataBind();
                        int i;

                        for (i = 0; i < obj.dt.Rows.Count; i++)
                        {
                            tipodeauto.Items.Add(obj.dt.Rows[i][1].ToString());
                        }
                    }
                }
                else
                {
                    Response.Write("<center>" + obj.error + "</center>");
                    obj.error = null;
                    obj = null;
                }
                ///////////////////////////////////////
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }




        protected void llena_datos()
        {
            funciones obj = new funciones();

            try
            {                
                /////////////  LLENA GRID
                if (obj.conexion("cons", "select * from Tconsumomax with(nolock) order by tarjeta,tipodeuso,tipodeauto"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        //Response.Write("<center>Sin Datos</center>");
                        obj.dt.Dispose();
                        Response.Write("<br/><br/><br/><center><input id='boton' type='button' value='Nuevo' onclick='nuevo();' /></center>");
                        pan3.Visible = false;
                        obj.dt = null;
                        obj = null;
                    }
                    else
                    {
                        pan3.Visible = true;
                        gv.DataSource = obj.dt;
                        obj.dt.Dispose();
                        gv.DataBind();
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

                if (obj1.conexion("mod", "insert into Tconsumomax values('" + latarjeta.Value + "','" + eltipodeuso.Value + "','" + eltipodeauto.Value + "','" + t3.Text.Trim() + "')"))
                {
                    cmd.Value = "";
                    obj1 = null;
                }
                else
                {
                    string error = "Error insertar Tconsumomax: " + obj1.error;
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
                if (obj.conexion("mod", "update Tconsumomax set tarjeta='" + latarjeta.Value + "', tipodeuso='" + eltipodeuso.Value + "', tipodeauto='" + eltipodeauto.Value + "',montomaxcarga='" + t3.Text.Trim() + "' where id=" + ids.Value))
                {
                    cmd.Value = "";
                    obj = null;
                }
                else
                {
                    string error = "Error editar Tconsumomax: " + obj.error;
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
                
                if (obj.conexion("mod", "delete from Tconsumomax where id=" + ids.Value))
                {
                    cmd.Value = "";
                    obj = null;
                }
                else
                {
                    string error = "Error borrar Tconsumomax: " + obj.error;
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
                        gv.HeaderRow.Cells[3].Text = "Tipo de Auto";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Monto Maximo";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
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

                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }






    }
}
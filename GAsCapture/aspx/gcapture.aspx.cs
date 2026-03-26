using intra_library;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GAsCapture.aspx
{
    public partial class gcapture : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            funciones obj = new funciones();

            if (Page.IsPostBack)
            {
                if (cmd.Value == "Borrar")
                {
                    if (obj.conexion("cons", "select nomfoto,nomticket from Tgasconsumption with(nolock) where id=" + ident.Value))
                    {
                        if (obj.dt.Rows.Count < 1)
                        {
                            Response.Write("Sin datos");
                        }
                        else
                        {
                            borrar_archivos(obj.dt.Rows[0][0].ToString(), obj.dt.Rows[0][1].ToString());
                            borrar();
                        }

                        obj.dt.Dispose();
                    }
                    else
                    {
                        Response.Write(obj.error);
                    }
                    borrar();
                }
            }
            else
            {
                if (ident.Value == "")
                {
                    //Response.Write(Request.QueryString["ident"]);
                    ident.Value = Request.QueryString["ident"];
                }
            }


            //llenar datos
            try
            {
                string sql = "";

                if (ident.Value == "1") sql = "select top 1000 * from Tgasconsumption with(nolock) order by id desc";
                else sql = "select top 1000 * from Tgasconsumption where iduser='" + ident.Value + "' order by id desc";

                if (obj.conexion("cons", sql))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        obj = null;
                        //pan3.Visible = false;
                        //Response.Write("<br/><br/><br/><center><a href='#m1-o' id='regnuevo'><img alt='' height='40' src='../img/add.png' /></a><img id='reload1' style='cursor:pointer;margin-left:100px;' alt='' height='40' src='../img/reload.png' onClick='window.location.reload();' /></center>");
                    }
                    else
                    {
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
                        //Response.Write("<br/><br/><br/><center><a href='#m1-o' id='regnuevo'><img alt='' height='40' src='../img/add.png' /></a><img id='reload1' style='cursor:pointer;margin-left:100px;' alt='' height='40' src='../img/reload.png' onClick='window.location.reload();' /></center>");
                    }
                    else
                    {
                        Response.Write(obj.error);
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                    }
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }

        private void borrar_archivos(string nomarc1, string nomarc2)
        {
            if (existe_archivo(nomarc1)) File.Delete(base.Server.MapPath("~/archivos/" + nomarc1));
            if (existe_archivo(nomarc2)) File.Delete(base.Server.MapPath("~/archivos/" + nomarc2));
        }

        private bool existe_archivo(String cad)
        {
            return File.Exists(base.Server.MapPath("~/archivos/" + cad));
        }

        protected void borrar()
        {
            try
            {
                funciones obj = new funciones();
                if (obj.conexion("mod", "delete from Tgasconsumption where id=" + ids.Value))
                {
                    cmd.Value = "";
                    obj = null;
                }
                else
                {
                    string error = "Error borrar Tgasconsumption: " + obj.error;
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
                        gv.HeaderRow.Cells[1].Text = "IdUser";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "Gerente Gral.";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Administrativo";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Nom. Gerente Gral.";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[5].Text = "Nom. Administrativo";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[6].Text = "N. Tarjeta Monedero";
                        gv.HeaderRow.Cells[6].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[7].Text = "Cia. Servicio Gas";
                        gv.HeaderRow.Cells[7].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[8].Text = "Marca";
                        gv.HeaderRow.Cells[8].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[9].Text = "Agencia";
                        gv.HeaderRow.Cells[9].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[10].Text = "Fecha";
                        gv.HeaderRow.Cells[10].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[11].Text = "Tarjeta";
                        gv.HeaderRow.Cells[11].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[12].Text = "Tipo de Uso";
                        gv.HeaderRow.Cells[12].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[13].Text = "Tipo de Auto";
                        gv.HeaderRow.Cells[13].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[14].Text = "Monto Maximo";
                        gv.HeaderRow.Cells[14].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[15].Text = "Foto";
                        gv.HeaderRow.Cells[15].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[16].Text = "Ticket";
                        gv.HeaderRow.Cells[16].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[17].Text = "Num. Serie";
                        gv.HeaderRow.Cells[17].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[18].Text = "Modelo";
                        gv.HeaderRow.Cells[18].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[19].Text = "Km. Ini.";
                        gv.HeaderRow.Cells[19].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[20].Text = "Km. Fin.";
                        gv.HeaderRow.Cells[20].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[21].Text = "Cantidad Carga";
                        gv.HeaderRow.Cells[21].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[22].Text = "Nom. Persona que Carga";
                        gv.HeaderRow.Cells[22].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[23].Text = "Puesto de Persona<br/>que Carga";
                        gv.HeaderRow.Cells[23].HorizontalAlign = HorizontalAlign.Left;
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

                    div = new Panel();
                    div.ID = "nek7_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[7].Text.Trim()));
                    e.Row.Cells[7].Text = "";
                    e.Row.Cells[7].Controls.Add(div);
                    div = null;

                    div = new Panel();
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
                    div = null;

                    div = new Panel();
                    div.ID = "nek10_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[10].Text.Trim()));
                    e.Row.Cells[10].Text = "";
                    e.Row.Cells[10].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek11_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[11].Text.Trim()));
                    e.Row.Cells[11].Text = "";
                    e.Row.Cells[11].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek12_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[12].Text.Trim()));
                    e.Row.Cells[12].Text = "";
                    e.Row.Cells[12].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek13_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[13].Text.Trim()));
                    e.Row.Cells[13].Text = "";
                    e.Row.Cells[13].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek14_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[14].Text.Trim()));
                    e.Row.Cells[14].Text = "";
                    e.Row.Cells[14].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek15_" + ids;
                    div.Controls.Add(new LiteralControl("<img width='100' height='150' src='../archivos/" + e.Row.Cells[15].Text.Trim() + "' alt='' />"));
                    e.Row.Cells[15].Text = "";
                    e.Row.Cells[15].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek16_" + ids;
                    div.Controls.Add(new LiteralControl("<img width='100' height='150' src='../archivos/" + e.Row.Cells[16].Text.Trim() + "' alt='' />"));
                    e.Row.Cells[16].Text = "";
                    e.Row.Cells[16].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek17_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[17].Text.Trim()));
                    e.Row.Cells[17].Text = "";
                    e.Row.Cells[17].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek18_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[18].Text.Trim()));
                    e.Row.Cells[18].Text = "";
                    e.Row.Cells[18].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek19_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[19].Text.Trim()));
                    e.Row.Cells[19].Text = "";
                    e.Row.Cells[19].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek20_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[20].Text.Trim()));
                    e.Row.Cells[20].Text = "";
                    e.Row.Cells[20].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek21_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[21].Text.Trim()));
                    e.Row.Cells[21].Text = "";
                    e.Row.Cells[21].Controls.Add(div);
                    div = null;


                    div = new Panel();
                    div.ID = "nek22_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[22].Text.Trim()));
                    e.Row.Cells[22].Text = "";
                    e.Row.Cells[22].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek23_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[23].Text.Trim()));
                    e.Row.Cells[23].Text = "";
                    e.Row.Cells[23].Controls.Add(div);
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
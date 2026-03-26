using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using intra_library;

namespace GAsCapture.aspx
{
    public partial class catalogo : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            funciones obj = new funciones();

            if (Page.IsPostBack)
            {
                if (cmd.Value == "Enviar")
                {
                    try
                    {
                        string sql = "";

                        if (datos.Value == "No") sql = "insert into Tagenciadata values(" + ident.Value + ",'" + t1.Text.Trim() + "','" + t2.Text.Trim() + "','" + t3.Text.Trim() + "','" + t4.Text.Trim() + "','" + t5.Text.Trim() + "','" + t6.Text.Trim() + "','" + marc.Value + "','" + agen.Value + "')";
                        else if (datos.Value == "Si") sql = "update Tagenciadata set gerentegeneral='" + t1.Text.Trim() + "',administrativo='" + t2.Text.Trim() + "',numnominagg='" + t3.Text.Trim() + "',numnominaadmin='" + t4.Text.Trim() + "',ntargetamonedero='" + t5.Text.Trim() + "',ciaserviciogas='" + t6.Text.Trim() + "' where id=" + ids.Value;

                        if (obj.conexion("mod", sql))
                        {
                           //
                        }
                        else Response.Write("Error editar Tagenciadata: " + obj.error);
                    }
                    catch (Exception er)
                    {
                        Response.Write(er.ToString());
                    }                    
                }
            }
            else
            {
                //Response.Write(Request.QueryString["ident"] + "<br/>" + Request.QueryString["marc"] + "<br/>" + Request.QueryString["agen"]);
                ident.Value = Request.QueryString["ident"];
                idagencia.Value = Request.QueryString["idagencia"];
                marc.Value = Request.QueryString["marc"];
                agen.Value = Request.QueryString["agen"];
            }

            try
            {
                ///////////// LLENA COMBO
                /*if (obj.conexion("cons", "select id,marca,lugaragen from tagenandroid with (nolock) order by id"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        Response.Write("<center>Sin Datos</center>");
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                    }
                    else
                    {
                        gv3.DataSource = obj.dt.Copy();
                        gv3.DataBind();
                        obj.dt.Dispose();
                    }
                }
                else
                {
                    Response.Write("<center>" + obj.error + "</center>");
                    obj.error = null;
                    obj = null;
                }*/
                ///////////////////////////////////////

                /////////////  LLENA GRID
                if (obj.conexion("cons", "select * from Tagenciadata with(nolock) where iduser=" + ident.Value))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        //Response.Write("<center>Sin Datos</center>");
                        datos.Value = "No";
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                    }
                    else
                    {
                        datos.Value = "Si";
                        ids.Value = obj.dt.Rows[0][0].ToString();
                        t1.Text = obj.dt.Rows[0][2].ToString();
                        t2.Text = obj.dt.Rows[0][3].ToString();
                        t3.Text = obj.dt.Rows[0][4].ToString();
                        t4.Text = obj.dt.Rows[0][5].ToString();
                        t5.Text = obj.dt.Rows[0][6].ToString();
                        t6.Text = obj.dt.Rows[0][7].ToString();
                        obj.dt.Dispose();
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

        /*
        
        <!--
                            <asp:TextBox ID="tagencia" runat="server" MaxLength="5" Width="300px"></asp:TextBox>
                            <table cellspacing="1" style="border-collapse: collapse;">
                                <tr id="larow2">
                                    <th align="left" width="60">Id</th>
                                    <th align="left" width="130">Marca</th>
                                    <th align="left" width="130">Agencia</th>
                                </tr>
                            </table>
                            <asp:Panel ID="pan20" runat="server" Height="150px" ScrollBars="Auto">
                                <asp:GridView ID="gv3" runat="server" GridLines="None" OnRowDataBound="data_enlace3"></asp:GridView>
                            </asp:Panel>
                            -->

        protected void data_enlace3(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        gv3.HeaderRow.Cells[0].Text = "Id";
                        gv3.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv3.HeaderRow.Cells[1].Text = "Marca";
                        gv3.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv3.HeaderRow.Cells[2].Text = "Agencia";
                        gv3.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                    }

                    Panel div = new Panel();
                    String ids = e.Row.Cells[0].Text.ToString();
                    div.ID = "wa0_" + ids;
                    div.Controls.Add(new LiteralControl(ids));
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[0].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wa1_" + ids;
                    div.Controls.Add(new LiteralControl(e.Row.Cells[1].Text.Trim()));
                    e.Row.Cells[1].Text = "";
                    e.Row.Cells[1].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "wa2_" + ids;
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
        }*/





    }
}
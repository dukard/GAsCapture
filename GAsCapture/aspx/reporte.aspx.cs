using intra_library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GAsCapture.aspx
{
    public partial class reporte : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                //
            }
            else
            {
                //Response.Write(Request.QueryString["ident"] + "<br/>" + Request.QueryString["marc"] + "<br/>" + Request.QueryString["agen"]);
                ident.Value = Request.QueryString["ident"];
                marc.Value = Request.QueryString["marc"];
                agen.Value = Request.QueryString["agen"];
            }
        }

        protected void guion()
        {
            funciones obj = new funciones();
            try
            {
                ///////////// LLENA COMBO
                if (obj.conexion("cons", "select marca,lugaragen from tagenandroid with (nolock) order by marca,lugaragen"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        Response.Write("<center>Catalogo de Agencias Sin Datos</center>");
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                    }
                    else
                    {
                        //mientras
                        /*ddl1.DataSource = obj.dt;
                        obj.dt.Dispose();
                        obj.dt = null;
                        ddl1.DataValueField = "clave";
                        ddl1.DataTextField = "fuente";
                        ddl1.DataBind();*/

                        int i;
                        string cad = "var lasagencias = [\n";
                        string marca = obj.dt.Rows[0][0].ToString();
                        ddlmarca.Items.Add("Todas");
                        cad += "['Todas', ''],\n";
                        ddlmarca.Items.Add(marca);

                        for (i = 0; i < obj.dt.Rows.Count; i++)
                        {
                            cad += "['" + obj.dt.Rows[i][0] + "', '" + obj.dt.Rows[i][1] + "'],\n";
                            if (marca != obj.dt.Rows[i][0].ToString())
                            { 
                                ddlmarca.Items.Add(obj.dt.Rows[i][0].ToString());
                                marca = obj.dt.Rows[i][0].ToString();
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








    }
}
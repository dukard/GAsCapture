using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GAsCapture.aspx
{
    public partial class gascapture : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            /*if (((Request.QueryString[""] != null) && (Request.QueryString[""] != "")) || (Request.QueryString["depto"] != null) || (Request.QueryString["depto"] != ""))
            {
            }*/

            //Response.Write(Request.QueryString["ident"] + "<br/>" + Request.QueryString["idagencia"] + "<br/>" + Request.QueryString["marc"] + "<br/>" + Request.QueryString["agen"]);

            ident.Value = Request.QueryString["ident"];
            idagencia.Value = Request.QueryString["idagencia"];
            marc.Value = Request.QueryString["marc"];
            agen.Value = Request.QueryString["agen"];

            if (ident.Value == "1")
            {
                pan1.Visible = true;
            }
            else
            {
                pan1.Visible = false;
            }
        }

        protected void archivo_css()
        {
            Response.Write("<link rel='stylesheet' href='../css/elestilo.css?t=" + DateTime.Now.Ticks + "' media='screen' />\n");
        }



    }
}
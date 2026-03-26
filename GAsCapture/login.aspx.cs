using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GAsCapture
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.IsAuthenticated)
            {
                FormsIdentity ident = (FormsIdentity)User.Identity;
                FormsAuthenticationTicket ticket = ident.Ticket;
                string userData = ticket.UserData;
                ////////Response.Write("¡Bienvenido, " + ticket.Name + "   Datos: " + userData);
                string[] pedazos = ticket.Name.Split('|');
                ////////Response.Write(pedazos[0] + " - " + pedazos[1] + " - " + pedazos[2] + " - " + pedazos[3]);
                ventana0.Attributes["src"] = "~/aspx/gascapture.aspx?ident=" + pedazos[0] + "&idagencia=" + pedazos[1] + "&marc=" + pedazos[2] + "&agen=" + pedazos[3];
            }
        }






    }
}
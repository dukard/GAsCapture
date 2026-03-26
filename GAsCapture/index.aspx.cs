using System;
using System.Collections.Generic;
using System.Data;
using System.Net;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using intra_library;

namespace GAsCapture
{
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //
        }

        protected void b1_Click(object sender, EventArgs e)
        {
            DataTable dt1;

            funciones obj = new funciones();
            try
            {
                if (obj.conexion("cons", "select * from Tgascapturelogin with (nolock) where login='" + tblogin.Text.Trim() + "' and pass='" + tbpass.Text.Trim() + "'"))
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
                        dt1 = obj.dt.Copy();
                        obj.dt.Dispose();

                        if ((tblogin.Text.Trim() == dt1.Rows[0][6].ToString()) && (tbpass.Text.Trim() == dt1.Rows[0][7].ToString()))
                        {
                            string userData = tbpass.Text.Trim();
                            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(1, tblogin.Text.Trim(), DateTime.Now, DateTime.Now.AddMinutes(30), true, userData);
                            // Cifra el ticket
                            string encryptedTicket = FormsAuthentication.Encrypt(ticket);
                            // Crea una cookie y la añade a la respuesta
                            HttpCookie authCookie = new HttpCookie(FormsAuthentication.FormsCookieName, encryptedTicket);
                            authCookie.Expires = ticket.Expiration;
                            Response.Cookies.Add(authCookie);
                            ////////Response.Redirect("~/aspx/" + dt1.Rows[0][10] + "?ident=" + dt1.Rows[0][0] + "&marc=" + dt1.Rows[0][4] + "&agen=" + dt1.Rows[0][5]);
                            FormsAuthentication.RedirectFromLoginPage(dt1.Rows[0][0] + "|" + dt1.Rows[0][3] + "|" + dt1.Rows[0][4] + "|" + dt1.Rows[0][5], false);
                        }
                        else
                        {

                        }
                    }
                }
                else
                {
                    Response.Write("<center>" + obj.error + "</center>");
                    obj.error = null;
                    obj = null;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }













    }
}
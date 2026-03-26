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
    public partial class captura : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            funciones obj = new funciones();

            if (Page.IsPostBack)
            {
                try
                {
                    string sql = "", nomarc1 = "", nomarc2 = "";

                    if ((comando.Value == "nuevo")&&(cmd.Value=="Enviar"))
                    {
                        //FOTO UPLOAD
                        if (!foto.HasFile)
                        {
                            Response.Write("No Hay Archivo en Foto");
                            return;
                        }
                        else
                        {
                            if (foto.FileContent.Length < 1L)
                            {
                                Response.Write("Tamaño De Archivo Vacio (foto)");
                                return;
                            }

                            if ((foto.FileName.IndexOf('(') != -1) || (foto.FileName.IndexOf(')') != -1))
                            {
                                Response.Write("No Se Permite Parentesis en Los Nombres De Archivos (foto)");
                                return;
                            }

                            if (!Directory.Exists(base.Server.MapPath("~/archivos/")))
                            {
                                Directory.CreateDirectory(Server.MapPath("~/archivos/"));
                            }


                            if (foto.FileName.Length > 50) nomarc1 = foto.FileName.ToLower().Substring(0, 46).Trim() + Path.GetExtension(foto.FileName.ToLower());
                            else nomarc1 = foto.FileName.ToLower();

                            if (existe_archivo(nomarc1))
                            {
                                Response.Write("Nombre De Archivo Repetido (foto): " + nomarc1);
                                return;
                            }

                            foto.SaveAs(base.Server.MapPath(@".\..\archivos" + @"\" + nomarc1));
                        }

                        //TICKET UPLOAD
                        if (!ticket.HasFile)
                        {
                            Response.Write("No Hay Archivo (ticket)");
                            borrar_archivos(nomarc1, nomarc2);
                            return;
                        }
                        else
                        {
                            if (ticket.FileContent.Length < 1L)
                            {
                                Response.Write("Tamaño De Archivo Vacio (ticket)");
                                borrar_archivos(nomarc1, nomarc2);
                                return;
                            }

                            if ((ticket.FileName.IndexOf('(') != -1) || (ticket.FileName.IndexOf(')') != -1))
                            {
                                Response.Write("No Se Permite Parentesis en Los Nombres De Archivos (ticket)");
                                borrar_archivos(nomarc1, nomarc2);
                                return;
                            }

                            if (!Directory.Exists(base.Server.MapPath("~/archivos/")))
                            {
                                Directory.CreateDirectory(Server.MapPath("~/archivos/"));
                            }

                            if (ticket.FileName.Length > 50) nomarc2 = ticket.FileName.ToLower().Substring(0, 46).Trim() + Path.GetExtension(ticket.FileName.ToLower());
                            else nomarc2 = ticket.FileName.ToLower();

                            if (existe_archivo(nomarc2))
                            {
                                Response.Write("Nombre De Archivo Repetido (ticket): " + nomarc2);
                                borrar_archivos(nomarc1, nomarc2);
                                return;
                            }

                            ticket.SaveAs(base.Server.MapPath(@".\..\archivos" + @"\" + nomarc2));
                        }

                        //AGREGAR CATALOGO
                        if (obj.conexion("cons", "select * from Tagenciadata with(nolock) where iduser=" + ident.Value))
                        {
                            if (obj.dt.Rows.Count < 1)
                            {
                                Response.Write("<center>Sin Datos de Catalogo</center>");
                                obj.dt.Dispose();
                                borrar_archivos(nomarc1,nomarc2);
                                return;
                            }

                            sql = "insert into Tgasconsumption values(" + obj.dt.Rows[0][1] + ",'" + obj.dt.Rows[0][2] + "','" + obj.dt.Rows[0][3] + "','" + obj.dt.Rows[0][4] + "','" + obj.dt.Rows[0][5] + "','" + obj.dt.Rows[0][6] + "','" + obj.dt.Rows[0][7] + "','" + obj.dt.Rows[0][8] + "','" + obj.dt.Rows[0][9] + "','" + lafecha.Value + "','" + latarjeta.Value + "','" + eltipodeuso.Value + "','" + eltipodeauto.Value + "'," + elmonto.Value + ",'" + nomarc1 + "','" + nomarc2 + "','" + elvin.Value + "','" + elmodelo.Value + "','" + c3.Text.Trim() + "','" + c4.Text.Trim() + "','" + c5.Text.Trim() + "','" + c6.Text.Trim() + "','" + c7.Text.Trim() + "')";
                            obj.dt.Dispose();
                        }
                        else
                        {
                            Response.Write(obj.error);
                            borrar_archivos(nomarc1, nomarc2);
                            return;
                        }
                    }
                    else if ((comando.Value == "editar") && (cmd.Value == "Enviar"))
                    {
                        sql = "update Tgasconsumption set fecha='" + lafecha.Value + "',tarjeta='" + latarjeta.Value + "',tipodeuso='" + eltipodeuso.Value + "',tipodeauto='" + eltipodeauto.Value + "',monto=" + elmonto.Value + ",numdeserie='" + elvin.Value + "',modelo='" + elmodelo.Value + "',kmini='" + c3.Text.Trim() + "',kmfin='" + c4.Text.Trim() + "',cantidaddecarga='" + c5.Text.Trim() + "',nompersoncarga='" + c6.Text.Trim() + "',puestopersoncarga='" + c7.Text.Trim() + "' where id=" + ids.Value;
                    }                    

                    //APLICAR CAMBIO
                    if (sql != "")
                    {
                        if (obj.conexion("mod", sql))
                        {
                            if (comando.Value == "nuevo") Response.Write("<center>Registro Guardado...<br/><br/></center>");
                            else if (comando.Value == "editar") Response.Write("<center>Registro Editado...<br/><br/></center>");
                            pan1.Visible = false;
                        }
                        else
                        {
                            if (comando.Value == "nuevo") 
                            {
                                Response.Write("Error insertar Tagenciadata: " + obj.error);
                                borrar_archivos(nomarc1, nomarc2);
                            }
                            else if (comando.Value == "editar")
                            {
                                Response.Write("Error editar Tagenciadata: " + obj.error);
                            }
                            
                        }
                    }
                }
                catch (Exception er)
                {
                    Response.Write(er.ToString());
                }
            }            
            else
            {
                //Response.Write(Request.QueryString["ident"] + "<br/>" + Request.QueryString["comando"] + "<br/>" + Request.QueryString["ids"]);
                ident.Value = Request.QueryString["ident"];
                comando.Value = Request.QueryString["comando"];
                ids.Value = Request.QueryString["ids"];

                if (comando.Value == "editar")
                {
                    if (obj.conexion("cons", "select * from Tgasconsumption where id=" + ids.Value))
                    {
                        if (obj.dt.Rows.Count < 1) Response.Write("Sin Registro con ese id");
                        else
                        {
                            fecha1.Text = obj.dt.Rows[0][10].ToString();                            
                            lafecha.Value = obj.dt.Rows[0][10].ToString();
                            elvin.Value = obj.dt.Rows[0][17].ToString();
                            /*latarjeta.Value = obj.dt.Rows[0][11].ToString();
                            eltipodeuso.Value = obj.dt.Rows[0][12].ToString();
                            eltipodeauto.Value = obj.dt.Rows[0][13].ToString();
                            elmonto.Value = obj.dt.Rows[0][14].ToString();
                            elmodelo.Value = obj.dt.Rows[0][18].ToString();*/
                            c3.Text = obj.dt.Rows[0][19].ToString();
                            c4.Text = obj.dt.Rows[0][20].ToString();
                            c5.Text = obj.dt.Rows[0][21].ToString();
                            c6.Text = obj.dt.Rows[0][22].ToString();
                            c7.Text = obj.dt.Rows[0][23].ToString();
                            obj.dt.Dispose();
                        }
                    }
                    else
                    {
                        Response.Write("Error Tgasconsumption: " + obj.error);
                    }
                }

            }

        }

        private void borrar_archivos(string nomarc1,string nomarc2)
        {
            if(existe_archivo(nomarc1)) File.Delete(base.Server.MapPath("~/archivos/" + nomarc1));
            if (existe_archivo(nomarc2)) File.Delete(base.Server.MapPath("~/archivos/" + nomarc2));
        }

        private bool existe_archivo(String cad)
        {
            return File.Exists(base.Server.MapPath("~/archivos/" + cad));
        }


        protected void guion()
        {
            funciones obj = new funciones();
            try
            {
                ///////////// LLENA COMBO
                if (obj.conexion("cons", "select * from Tvins with (nolock) order by tarjeta,tipodeuso,tipodeauto"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        Response.Write("<center>Tabla Tvins Sin Datos</center>");
                        obj.dt.Dispose();
                    }
                    else
                    {
                        int i;
                        string cad;
                        cad = "var tablaconsumomax = [\n";
                        vins.Items.Clear();

                        for (i = 0; i < obj.dt.Rows.Count; i++)
                        {
                            vins.Items.Add(obj.dt.Rows[i][6].ToString());
                            cad += "['" + obj.dt.Rows[i][2] + "','" + obj.dt.Rows[i][3] + "','" + obj.dt.Rows[i][4] + "'," + obj.dt.Rows[i][5] + ",'" + obj.dt.Rows[i][6] + "','" + obj.dt.Rows[i][7] + "'],\n";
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

                ///////////// LLENA COMBO VIN
                /*if (obj.conexion("cons", "select distinct vin from Tvins with (nolock) order by vin"))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        Response.Write("<center>Tabla de VINS Sin Datos</center>");
                        obj.dt.Dispose();
                        obj.dt = null;
                        obj = null;
                    }
                    else
                    {
                        vins.DataSource = obj.dt;
                        obj.dt.Dispose();
                        obj.dt = null;
                        vins.DataValueField = "vin";
                        vins.DataTextField = "vin";
                        vins.DataBind();
                    }
                }
                else
                {
                    Response.Write("<center>" + obj.error + "</center>");
                    obj.error = null;
                    obj = null;
                }*/
                ///////////////////////////////////////
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
                obj = null;
            }
        }







        /*
1	gerente1	administrativo1	123	456	789	oxxo gas	corpo	corpo	01/02/2026	Tarjeta 1	Entrega Auto Nuevo	Camioneta de carga	800	552716.jpg	552717.jpg	SDASXA1223221	JETTA	100	200	100	juan	chofer
1	gerente1	administrativo1	123	456	789	oxxo gas	corpo	corpo	02/02/2026	Tarjeta 1	Entrega Auto Seminuevo	Sedan	400	37864.jpg	418724.png	QQOSYE	TAOS	50	100	12.04	carlos	chofer
1	gerente1	administrativo1	123	456	789	oxxo gas	corpo	corpo	03/02/2026	Tarjeta 1	Previas	SUV basica	300	556266.jpg	594014.jpg	D88DK858KRD	TUAREG	124	150	50.47	pedro	chofer
1	gerente1	administrativo1	123	456	789	oxxo gas	corpo	corpo	04/02/2026	Tarjeta 1	Traslado	Crossover	800	1195991.jpg	1198844.jpg	POOS74SEE	TERRITORY	300	457	102.87	pablo	chofer
1	gerente1	administrativo1	123	456	789	oxxo gas	corpo	corpo	05/02/2026	Tarjeta 2	Demos	Crossover	800	1202130.jpg	1205825.jpg	ZZCF56GN7	VENTO	451	500	200.14	alfonso	chofer
1	gerente1	administrativo1	123	456	789	oxxo gas	corpo	corpo	06/02/2026	Tarjeta 2	Demos	Pickup	800	1250621.jpg	1267361.jpg	WER89BD	AVEO	154	600	304.28	arturo	chofer
1	gerente1	administrativo1	123	456	789	oxxo gas	corpo	corpo	09/02/2026	Tarjeta 2	Movilidad(Clientes de Taller de Servicio)	SUV basica	1000	autumn-trees-path-foggy-mist-morning-fall-5k-5.jpg	limon.jpg	MCJDH4QEWS	TAOS	120	478	527.12	luis	chofer
1	gerente1	administrativo1	123	456	789	oxxo gas	corpo	corpo	11/02/2026	Tarjeta 2	Utilitarios	Camioneta de carga	900	windows-xp-autumn-4200x2800-17201.jpg	windows-xp-3840x3840-17062.jpg	LLAAOO7AZ	VENTO	400	500	234.47	julio	chofer
1	gerente1	administrativo1	123	456	789	oxxo gas	corpo	corpo	18/02/2026	Tarjeta 3	Prestacion	Director de Flotillas	1000	wallpaperbetter8.jpg	wallpaperbetter7.jpg	LLHVR53X	K3	547	750	500	alvaro	chofer
1	gerente1	administrativo1	123	456	789	oxxo gas	corpo	corpo	18/02/2026	Tarjeta 3	Refaccion	Van	800	wallpaperbetter6.jpg	wallpaperbetter5.jpg	ÑÑAZZPOA	K4	456	789	678.47	felipe	chofer

insert into Tgasconsumption values(1,'','','','','','','','','','','','',,'','','','',,,,'','')

insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','19/02/2026','','','',,'','','','',,,,'','')

insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','19/02/2026','Tarjeta 1','Entrega Auto Nuevo','Camioneta de carga',100,'552716.jpg','552717.jpg','SDASXA1223221','JETTA',105,180,50,'juan','chofer')

select * from Tgasconsumption order by id

drop table Tgasconsumption

create table Tgasconsumption(
id int identity,
iduser Tinyint,
gerentegeneral varchar(100),
administrativo varchar(100),
numnominagg varchar(20),
numnominaadmin varchar(20),
ntargetamonedero varchar(20),
ciaserviciogas varchar(50),
marc varchar(50),
agen varchar(50),
fecha varchar(10),
tarjeta varchar(10),
tipodeuso varchar(100),
tipodeauto varchar(100),
monto real,
nomfoto varchar(50),
nomticket varchar(50),
numdeserie varchar(20),
modelo varchar(50),
kmini int,
kmfin int,
cantidaddecarga real,
nompersoncarga varchar(100),
puestopersoncarga varchar(50)
)
         */





    }
}
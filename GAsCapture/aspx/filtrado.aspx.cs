using intra_library;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GAsCapture.aspx
{
    public partial class filtrado : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                //
            }
            else
            {
                //Response.Write(Request.QueryString["ident"] + "<br/>" + Request.QueryString["marc"] + "<br/>" + Request.QueryString["agen"] + "<br/>" + Request.QueryString["fecini"] + "<br/>" + Request.QueryString["fecfin"]);
                ident.Value = Request.QueryString["ident"];
                marc.Value = Request.QueryString["marc"];
                agen.Value = Request.QueryString["agen"];
                fecini.Value = Request.QueryString["fecini"];
                fecfin.Value = Request.QueryString["fecfin"];

                try
                {
                    funciones obj = new funciones();
                    string sql = "";

                    if ((ident.Value == "1")&&(marc.Value == "Todas")) sql = "select numdeserie,tarjeta,tipodeuso,tipodeauto,monto,count(*) as Ncargas,sum(cantidaddecarga) as consumo from Tgasconsumption where CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecini.Value + "', 103) and CONVERT(SmallDateTime, '" + fecfin.Value + "', 103) group by numdeserie,tarjeta,tipodeuso,tipodeauto,monto order by tarjeta,tipodeuso,tipodeauto";
                    else sql = "select numdeserie,tarjeta,tipodeuso,tipodeauto,monto,count(*) as Ncargas,sum(cantidaddecarga) as consumo from Tgasconsumption where marc='" + marc.Value + "' and agen='" + agen.Value + "' and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '" + fecini.Value + "', 103) and CONVERT(SmallDateTime, '" + fecfin.Value + "', 103) group by numdeserie,tarjeta,tipodeuso,tipodeauto,monto order by tarjeta,tipodeuso,tipodeauto";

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
                            //////pan3.Visible = false;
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
        }



        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        gv.HeaderRow.Cells[0].Text = "Numero de Serie";
                        gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[1].Text = "Tarjeta";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "Tipo de Uso";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Tipo de Auto";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Monto<br/>Máximo";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[5].Text = "Num. de<br/>Cargas";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[6].Text = "Consumo Total";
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
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[6].Text.Trim()))));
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

        /*
         
        select numdeserie,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,sum(cantidaddecarga) as consumo from Tgasconsumption with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(01 AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(31 AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/01/2026', 103) and CONVERT(SmallDateTime, '31/12/2026', 103) group by numdeserie,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by numdeserie,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)
        select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as encuestas from Tencuestas with (nolock) where tipoenc='venta' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(01 AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(31 AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/01/2025', 103) and CONVERT(SmallDateTime, '31/12/2025', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)
        select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,COUNT(*) as encuestas from Tencuestas with (nolock) where marca='" + lmarca.Value + "' and agencia='" + lagencia.Value + "' and tipoenc='venta' and CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(01 AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(31 AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/01/" + DateTime.Now.ToString("yyyy").ToString() + "', 103) and CONVERT(SmallDateTime, '31/12/" + DateTime.Now.ToString("yyyy").ToString() + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)




        --select * from Tgasconsumption 
        
        select numdeserie,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,sum(cantidaddecarga) as consumo from Tgasconsumption with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(01 AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(31 AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/01/2026', 103) and CONVERT(SmallDateTime, '31/12/2026', 103) group by numdeserie,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by numdeserie,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)


insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','01/02/2026','Tarjeta 1','Entrega Auto Nuevo','Camioneta de carga',800,'552716.jpg','552717.jpg','SDASXA1223221','JETTA',100,200,100,'juan','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','02/02/2026','Tarjeta 1','Entrega Auto Seminuevo','Sedan',400,'37864.jpg','418724.png','QQOSYE','TAOS',50,100,12.04,'carlos','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','03/02/2026','Tarjeta 1','Previas','SUV basica',300,'556266.jpg','594014.jpg','D88DK858KRD','TUAREG',124,150,50.47,'pedro','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','04/02/2026','Tarjeta 1','Traslado','Crossover',800,'1195991.jpg','1198844.jpg','POOS74SEE','TERRITORY',300,457,102.87,'pablo','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','05/02/2026','Tarjeta 2','Demos','Crossover',800,'1202130.jpg','1205825.jpg','ZZCF56GN7','VENTO',451,500,200.14,'alfonso','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','06/02/2026','Tarjeta 2','Demos','Pickup',800,'1250621.jpg','1267361.jpg','WER89BD','AVEO',154,600,304.28,'arturo','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','09/02/2026','Tarjeta 2','Movilidad(Clientes de Taller de Servicio)','SUV basica',1000,'autumn-trees-path-foggy-mist-morning-fall-5k-5.jpg','limon.jpg','MCJDH4QEWS','TAOS',120,478,527.12,'luis','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','11/02/2026','Tarjeta 2','Utilitarios','Camioneta de carga',900,'windows-xp-autumn-4200x2800-17201.jpg','windows-xp-3840x3840-17062.jpg','LLAAOO7AZ','VENTO',400,500,234.47,'julio','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','18/02/2026','Tarjeta 3','Prestacion','Director de Flotillas',1000,'wallpaperbetter8.jpg','wallpaperbetter7.jpg','LLHVR53X','K3',547,750,500,'alvaro','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','18/02/2026','Tarjeta 3','Refaccion','Van',800,'wallpaperbetter6.jpg','wallpaperbetter5.jpg','ÑÑAZZPOA','K4',456,789,678.47,'felipe','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','08/02/2026','Tarjeta 1','Entrega Auto Nuevo','Camioneta de carga',800,'qqqq.png','wallpaper01.jpg','SDASXA1223221','JETTA',451,500,200.48,'ansina','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','09/02/2026','Tarjeta 1','Entrega Auto Seminuevo','Sedan',400,'changan1.png','changan2.png','QQOSYE','TAOS',478,600,470.78,'juana','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','10/02/2026','Tarjeta 1','Previas','SUV basica',300,'espejo01.jpg','espejo02.jpg','D88DK858KRD','TUAREG',874,900,400,'teresa','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','10/02/2026','Tarjeta 1','Previas','SUV basica',300,'img-20230508-wa0000.jpg','img-20230603-wa0000.jpg','D88DK858KRD','TUAREG',451,500,150.27,'juana','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','10/02/2026','Tarjeta 2','Utilitarios','Camioneta de carga',900,'img-20230605-wa0001.jpg','img-20230605-wa0002.jpg','OIUUFCS34','TERRITORY',147,300,500.27,'lupe','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','18/02/2026','Tarjeta 3','Servicio','Grua',2500,'llanta_medida.jpg','miama_koky.jpg','VGYPMRWQ','3500',547,600,378.49,'ale','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','11/02/2026','Tarjeta 3','Servicio','Sedan',800,'p1.png','p2.png','WOYVRMC6','2500',412,250,400.58,'tina','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','16/02/2026','Tarjeta 2','Utilitarios','Camioneta de carga',900,'nana.png','nose_facebook.jpg','OIUUFCS34','TERRITORY',800,900,600.57,'chona','chofer')




insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','01/03/2026','Tarjeta 1','Entrega Auto Nuevo','Camioneta de carga',800,'552716.jpg','552717.jpg','SDASXA1223221','JETTA',100,200,150,'juan','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','02/03/2026','Tarjeta 1','Entrega Auto Seminuevo','Sedan',400,'37864.jpg','418724.png','QQOSYE','TAOS',50,100,15.04,'carlos','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','03/03/2026','Tarjeta 1','Previas','SUV basica',300,'556266.jpg','594014.jpg','D88DK858KRD','TUAREG',124,150,100.47,'pedro','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','04/03/2026','Tarjeta 1','Traslado','Crossover',800,'1195991.jpg','1198844.jpg','POOS74SEE','TERRITORY',300,457,182.87,'pablo','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','05/03/2026','Tarjeta 2','Demos','Crossover',800,'1202130.jpg','1205825.jpg','ZZCF56GN7','VENTO',451,500,230.14,'alfonso','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','06/03/2026','Tarjeta 2','Demos','Pickup',800,'1250621.jpg','1267361.jpg','WER89BD','AVEO',154,600,344.28,'arturo','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','09/03/2026','Tarjeta 2','Movilidad(Clientes de Taller de Servicio)','SUV basica',1000,'autumn-trees-path-foggy-mist-morning-fall-5k-5.jpg','limon.jpg','MCJDH4QEWS','TAOS',120,478,427.12,'luis','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','11/03/2026','Tarjeta 2','Utilitarios','Camioneta de carga',900,'windows-xp-autumn-4200x2800-17201.jpg','windows-xp-3840x3840-17062.jpg','LLAAOO7AZ','VENTO',400,500,334.47,'julio','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','18/03/2026','Tarjeta 3','Prestacion','Director de Flotillas',1000,'wallpaperbetter8.jpg','wallpaperbetter7.jpg','LLHVR53X','K3',547,750,620,'alvaro','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','18/03/2026','Tarjeta 3','Refaccion','Van',800,'wallpaperbetter6.jpg','wallpaperbetter5.jpg','ÑÑAZZPOA','K4',456,789,378.47,'felipe','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','08/03/2026','Tarjeta 1','Entrega Auto Nuevo','Camioneta de carga',800,'qqqq.png','wallpaper01.jpg','SDASXA1223221','JETTA',451,500,180.48,'ansina','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','09/03/2026','Tarjeta 1','Entrega Auto Seminuevo','Sedan',400,'changan1.png','changan2.png','QQOSYE','TAOS',478,600,310.78,'juana','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','10/03/2026','Tarjeta 1','Previas','SUV basica',300,'espejo01.jpg','espejo02.jpg','D88DK858KRD','TUAREG',874,900,517.58,'teresa','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','10/03/2026','Tarjeta 1','Previas','SUV basica',300,'img-20230508-wa0000.jpg','img-20230603-wa0000.jpg','D88DK858KRD','TUAREG',451,500,129.27,'juana','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','10/03/2026','Tarjeta 2','Utilitarios','Camioneta de carga',900,'img-20230605-wa0001.jpg','img-20230605-wa0002.jpg','OIUUFCS34','TERRITORY',147,300,464.27,'lupe','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','18/03/2026','Tarjeta 3','Servicio','Grua',2500,'llanta_medida.jpg','miama_koky.jpg','VGYPMRWQ','3500',547,600,298.49,'ale','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','11/03/2026','Tarjeta 3','Servicio','Sedan',800,'p1.png','p2.png','WOYVRMC6','2500',412,250,467.58,'tina','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','16/03/2026','Tarjeta 2','Utilitarios','Camioneta de carga',900,'nana.png','nose_facebook.jpg','OIUUFCS34','TERRITORY',800,900,401.57,'chona','chofer')
         


        
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','01/04/2026','Tarjeta 1','Entrega Auto Nuevo','Camioneta de carga',800,'552716.jpg','552717.jpg','SDASXA1223221','JETTA',100,200,150,'juan','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','02/04/2026','Tarjeta 1','Entrega Auto Seminuevo','Sedan',400,'37864.jpg','418724.png','QQOSYE','TAOS',50,100,15.04,'carlos','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','03/04/2026','Tarjeta 1','Previas','SUV basica',300,'556266.jpg','594014.jpg','D88DK858KRD','TUAREG',124,150,100.47,'pedro','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','04/04/2026','Tarjeta 1','Traslado','Crossover',800,'1195991.jpg','1198844.jpg','POOS74SEE','TERRITORY',300,457,182.87,'pablo','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','05/04/2026','Tarjeta 2','Demos','Crossover',800,'1202130.jpg','1205825.jpg','ZZCF56GN7','VENTO',451,500,230.14,'alfonso','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','06/04/2026','Tarjeta 2','Demos','Pickup',800,'1250621.jpg','1267361.jpg','WER89BD','AVEO',154,600,344.28,'arturo','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','09/04/2026','Tarjeta 2','Movilidad(Clientes de Taller de Servicio)','SUV basica',1000,'autumn-trees-path-foggy-mist-morning-fall-5k-5.jpg','limon.jpg','MCJDH4QEWS','TAOS',120,478,427.12,'luis','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','11/04/2026','Tarjeta 2','Utilitarios','Camioneta de carga',900,'windows-xp-autumn-4200x2800-17201.jpg','windows-xp-3840x3840-17062.jpg','LLAAOO7AZ','VENTO',400,500,334.47,'julio','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','18/04/2026','Tarjeta 3','Prestacion','Director de Flotillas',1000,'wallpaperbetter8.jpg','wallpaperbetter7.jpg','LLHVR53X','K3',547,750,620,'alvaro','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','18/04/2026','Tarjeta 3','Refaccion','Van',800,'wallpaperbetter6.jpg','wallpaperbetter5.jpg','ÑÑAZZPOA','K4',456,789,378.47,'felipe','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','08/04/2026','Tarjeta 1','Entrega Auto Nuevo','Camioneta de carga',800,'qqqq.png','wallpaper01.jpg','SDASXA1223221','JETTA',451,500,180.48,'ansina','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','09/04/2026','Tarjeta 1','Entrega Auto Seminuevo','Sedan',400,'changan1.png','changan2.png','QQOSYE','TAOS',478,600,310.78,'juana','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','12/04/2026','Tarjeta 1','Previas','SUV basica',300,'espejo01.jpg','espejo02.jpg','D88DK858KRD','TUAREG',874,900,517.58,'teresa','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','12/04/2026','Tarjeta 1','Previas','SUV basica',300,'img-20230508-wa0000.jpg','img-20230603-wa0000.jpg','D88DK858KRD','TUAREG',451,500,129.27,'juana','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','12/04/2026','Tarjeta 2','Utilitarios','Camioneta de carga',900,'img-20230605-wa0001.jpg','img-20230605-wa0002.jpg','OIUUFCS34','TERRITORY',147,300,464.27,'lupe','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','18/04/2026','Tarjeta 3','Servicio','Grua',2500,'llanta_medida.jpg','miama_koky.jpg','VGYPMRWQ','3500',547,600,298.49,'ale','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','19/04/2026','Tarjeta 3','Servicio','Sedan',800,'p1.png','p2.png','WOYVRMC6','2500',412,250,467.58,'tina','chofer')
insert into Tgasconsumption values(1,'gerente1','administrativo1','123','456','789','oxxo gas','corpo','corpo','20/04/2026','Tarjeta 2','Utilitarios','Camioneta de carga',900,'nana.png','nose_facebook.jpg','OIUUFCS34','TERRITORY',800,900,401.57,'chona','chofer')
                  


         */






    }
}
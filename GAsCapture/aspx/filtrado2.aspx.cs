using intra_library;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GAsCapture.aspx
{
    public partial class filtrado2 : System.Web.UI.Page
    {
        funciones obj = new funciones();
        DataTable tablas;
        DataRow tfila;
        String XCONSUMO, pedacitos = "", series = "", xtitle = "", tamanio, tit, subtit;
        String[] color = { "#898308", "#566b28", "#FF4A0D", "#7059B0", "#61728e", "#FF0066", "#b20707", "#0e56b5", "#f005fc", "#6b3908", "#bfff00", "#896e00", "#FFFFFF", "#555555", "#215e17" };
        int counter = 0;
        float max;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                //
            }
            else
            {
                //Response.Write(Request.QueryString["ident"] + "<br/>" + Request.QueryString["marc"] + "<br/>" + Request.QueryString["agen"] + "<br/>");
                ident.Value = Request.QueryString["ident"];
                marc.Value = Request.QueryString["marc"];
                agen.Value = Request.QueryString["agen"];
            }
        }

        protected void pedazo1()
        {
            try
            {
                int i, j, nmes;
                string losvins, elvin;
                string[] pedazos;
                tablas = new DataTable();


                string sql = "select numdeserie,CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,sum(cantidaddecarga) as consumo from Tgasconsumption with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(01 AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(31 AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/01/" + DateTime.Now.ToString("yyyy").ToString() + "', 103) and CONVERT(SmallDateTime, '31/12/" + DateTime.Now.ToString("yyyy").ToString() + "', 103) group by numdeserie,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by numdeserie,CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";

                if (obj.conexion("cons", sql))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        pan1.Visible = false;
                        //Response.Write("<br/><br/><br/><center><a href='#m1-o' id='regnuevo'><img alt='' height='40' src='../img/add.png' /></a><img id='reload1' style='cursor:pointer;margin-left:100px;' alt='' height='40' src='../img/reload.png' onClick='window.location.reload();' /></center>");
                    }
                    else
                    {                        
                        tablas.Clear();
                        tablas.Columns.Add("VIN", typeof(string));
                        tablas.Columns.Add("MES", typeof(string));
                        tablas.Columns.Add("ANIO", typeof(string));
                        tablas.Columns.Add("CONSUMO", typeof(float));

                        elvin = obj.dt.Rows[0][0].ToString();
                        losvins = elvin + ",";

                        for (i = 0; i < obj.dt.Rows.Count; i++)
                        {
                            if (elvin != obj.dt.Rows[i][0].ToString())
                            {
                                elvin = obj.dt.Rows[i][0].ToString();
                                losvins += elvin + ",";
                            }
                        }

                        losvins = losvins.Substring(0, (losvins.Length - 1));
                        pedazos = Regex.Split(losvins, ",");

                        for (i = 0; i < pedazos.Length; i++)
                        {
                            for (nmes = 1; nmes < 13; nmes++)
                            {
                                tfila = tablas.NewRow();
                                tfila["VIN"] = pedazos[i];
                                tfila["MES"] = nmes;
                                tfila["ANIO"] = DateTime.Now.ToString("yyyy").ToString();

                                if (buscarvin(pedazos[i], nmes)) tfila["CONSUMO"] = float.Parse(XCONSUMO);
                                else tfila["CONSUMO"] = 0;

                                tablas.Rows.Add(tfila);
                            }
                        }

                        max = float.Parse(tablas.Rows[0]["CONSUMO"].ToString());
                        elvin = tablas.Rows[0]["VIN"].ToString();
                        j = 0;
                        counter = 0;

                        for (i = 0; i < tablas.Rows.Count; i++)
                        {
                            if (counter > 14) break;

                            if((elvin== tablas.Rows[i]["VIN"].ToString())&&(j<12))
                            {
                                if (max < float.Parse(tablas.Rows[i]["CONSUMO"].ToString())) max = float.Parse(tablas.Rows[i]["CONSUMO"].ToString());
                                pedacitos += "\n{ dataLabels: { x: 0, y: -12, color: '" + color[counter] + "' }, y: " + tablas.Rows[i]["CONSUMO"] + " },";
                                j++;
                            }
                            else
                            {                                
                                j = 0;

                                if (pedacitos != "")
                                {
                                    pedacitos = pedacitos.Substring(0, (pedacitos.Length - 1));
                                    series += "{name: '" + elvin + "',data: [" + pedacitos + "], marker: { symbol: 'url(../img/bullets/" + (counter + 1) + ".png)' }},";
                                    elvin = tablas.Rows[i]["VIN"].ToString();
                                    pedacitos = "";
                                    counter++;
                                    i--;
                                }
                            }
                        }


                        /////gv.DataSource = obj.dt;
                        //gv.DataSource = tablas;
                        //obj.dt.Dispose();
                        //gv.DataBind();

                        if (series != "")
                        {
                            series = series.Substring(0, (series.Length - 1));
                            //////tit = lmarca.Value + " " + lagencia.Value;
                            tit = "Consumo de Gasolina";
                            subtit = "Mensual";
                            max += 10;
                            tamanio = "11";
                            pan1.Visible = true;
                            //tit += " (" + grantotal + ")";
                            cadenas();
                        }
                    }
                }
                else
                {
                    if (obj.error == "Sin Datos")
                    {
                        //obj = null;
                        //////pan3.Visible = false;
                        //Response.Write("<br/><br/><br/><center><a href='#m1-o' id='regnuevo'><img alt='' height='40' src='../img/add.png' /></a><img id='reload1' style='cursor:pointer;margin-left:100px;' alt='' height='40' src='../img/reload.png' onClick='window.location.reload();' /></center>");
                    }
                    else
                    {
                        Response.Write(obj.error);
                        obj.dt.Dispose();
                        //obj.dt = null;
                        //obj = null;
                    }
                }

                sql = "select CAST(SUBSTRING(fecha,4,2) AS INT) as mes,CAST(SUBSTRING(fecha,7,4) AS INT) as anio,sum(cantidaddecarga) as consumo from Tgasconsumption with (nolock) where CAST(SUBSTRING(fecha,1,2) AS INT)>=CAST(01 AS INT) and CAST(SUBSTRING(fecha,1,2) AS INT)<=CAST(31 AS INT) and CONVERT(SmallDateTime, fecha, 103) between CONVERT(SmallDateTime, '01/01/" + DateTime.Now.ToString("yyyy").ToString() + "', 103) and CONVERT(SmallDateTime, '31/12/" + DateTime.Now.ToString("yyyy").ToString() + "', 103) group by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT) order by CAST(SUBSTRING(fecha,7,4) AS INT),CAST(SUBSTRING(fecha,4,2) AS INT)";

                if (obj.conexion("cons", sql))
                {
                    if (obj.dt.Rows.Count < 1)
                    {
                        obj = null;
                        //pan1.Visible = false;
                        //Response.Write("<br/><br/><br/><center><a href='#m1-o' id='regnuevo'><img alt='' height='40' src='../img/add.png' /></a><img id='reload1' style='cursor:pointer;margin-left:100px;' alt='' height='40' src='../img/reload.png' onClick='window.location.reload();' /></center>");
                    }
                    else
                    {
                        /*gv.DataSource = obj.dt;
                        obj.dt.Dispose();
                        gv.DataBind();*/

                        tablas = new DataTable();
                        tablas.Clear();
                        tablas.Columns.Add("ENERO", typeof(float));
                        tablas.Columns.Add("FEBRERO", typeof(float));
                        tablas.Columns.Add("MARZO", typeof(float));
                        tablas.Columns.Add("ABRIL", typeof(float));
                        tablas.Columns.Add("MAYO", typeof(float));
                        tablas.Columns.Add("JUNIO", typeof(float));
                        tablas.Columns.Add("JULIO", typeof(float));
                        tablas.Columns.Add("AGOSTO", typeof(float));
                        tablas.Columns.Add("SEPTIEMBRE", typeof(float));
                        tablas.Columns.Add("OCTUBRE", typeof(float));
                        tablas.Columns.Add("NOVIEMBRE", typeof(float));
                        tablas.Columns.Add("DICIEMBRE", typeof(float));

                        tfila = tablas.NewRow();

                        for (nmes = 1; nmes < 13; nmes++)
                        {   
                            for (i = 0; i < obj.dt.Rows.Count; i++)
                            {
                                if (nmes == int.Parse(obj.dt.Rows[i][0].ToString()))
                                {
                                    tfila[(nmes-1)] = float.Parse(obj.dt.Rows[i][2].ToString());
                                    break;
                                }
                                else tfila[(nmes - 1)] = 0;
                            }

                            
                        }

                        tablas.Rows.Add(tfila);

                        gv.DataSource = tablas;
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

        bool buscarvin(string elvin,int nmes)
        {
            int j;

            for (j = 0; j < obj.dt.Rows.Count; j++)
            {
                if ((elvin == obj.dt.Rows[j][0].ToString()) && (nmes == int.Parse(obj.dt.Rows[j][1].ToString())))
                {
                    XCONSUMO = obj.dt.Rows[j][3].ToString();
                    return true;
                }
            }

            return false;
        }



        private string adecuar(int i)
        {
            if (i < 10) return "0" + i;
            else return i.ToString();
        }

        private string adecuar2(string cad)
        {
            if (cad.Length <= 1) return "0" + cad;
            else return cad;
        }

        protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        gv.HeaderRow.Cells[0].Text = "Enero";
                        gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[1].Text = "Febrero";
                        gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[2].Text = "Marzo";
                        gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[3].Text = "Abril";
                        gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[4].Text = "Mayo";
                        gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[5].Text = "Junio";
                        gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[6].Text = "Julio";
                        gv.HeaderRow.Cells[6].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[7].Text = "Agosto";
                        gv.HeaderRow.Cells[7].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[8].Text = "Septiembre";
                        gv.HeaderRow.Cells[8].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[9].Text = "Octubre";
                        gv.HeaderRow.Cells[9].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[10].Text = "Noviembre";
                        gv.HeaderRow.Cells[10].HorizontalAlign = HorizontalAlign.Left;
                        gv.HeaderRow.Cells[11].Text = "Diciembre";
                        gv.HeaderRow.Cells[11].HorizontalAlign = HorizontalAlign.Left;
                    }

                    Panel div = new Panel();
                    String ids = e.Row.Cells[0].Text.ToString();
                    div.ID = "nek0_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[0].Text.Trim()))));
                    e.Row.Cells[0].Text = "";
                    e.Row.Cells[0].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek1_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[1].Text.Trim()))));
                    e.Row.Cells[1].Text = "";
                    e.Row.Cells[1].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek2_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[2].Text.Trim()))));
                    e.Row.Cells[2].Text = "";
                    e.Row.Cells[2].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek3_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[3].Text.Trim()))));
                    e.Row.Cells[3].Text = "";
                    e.Row.Cells[3].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek4_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[4].Text.Trim()))));
                    e.Row.Cells[4].Text = "";
                    e.Row.Cells[4].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek5_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[5].Text.Trim()))));
                    e.Row.Cells[5].Text = "";
                    e.Row.Cells[5].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek6_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[6].Text.Trim()))));
                    e.Row.Cells[6].Text = "";
                    e.Row.Cells[6].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek7_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[7].Text.Trim()))));
                    e.Row.Cells[7].Text = "";
                    e.Row.Cells[7].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek8_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[8].Text.Trim()))));
                    e.Row.Cells[8].Text = "";
                    e.Row.Cells[8].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek9_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[9].Text.Trim()))));
                    e.Row.Cells[9].Text = "";
                    e.Row.Cells[9].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek10_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[10].Text.Trim()))));
                    e.Row.Cells[10].Text = "";
                    e.Row.Cells[10].Controls.Add(div);
                    div = null;

                    div = new Panel();
                    div.ID = "nek11_" + ids;
                    div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[11].Text.Trim()))));
                    e.Row.Cells[11].Text = "";
                    e.Row.Cells[11].Controls.Add(div);
                    div = null;
                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }




        private void cadenas()
        {
            StringBuilder js = new StringBuilder();

            /* else
           {
               for (i = 0; i < (numero_dias - 1); i++) xtitle += "'" + val3(i + 1) + "',";
               xtitle += "'" + val3(i + 1) + "'";
           }  */

            xtitle = "'ENE','FEB','MAR','ABR','MAY','JUN','JUL','AGO','SEP','OCT','NOV','DIC'";


            String cad = "<script type='text/javascript'>\n" +
        "(function ($) { // encapsulate jQuery\n" +

        "    $(function () {\n" +
        "        var chart;\n" +
        "        $(document).ready(function () {\n" +
        "            chart = new Highcharts.Chart({\n" +
        "                chart: {\n" +
        /////// "                    width: 1000,\n" +
        "                    height: 520,\n" +
        "                    renderTo: 'container',\n" +
        "                    type: 'line'\n" +
        "                },\n" +
        "                title: {\n" +
        "                    text: '" + tit + "',\n" +
        "                    style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +
                        "subtitle: {\n" +
                            "text: '" + subtit + "',\n" +
                            "style: {\n" +
        "                            color: '#000000',\n" +
        "                            fontWeight: 'bold',\n" +
        "                            fontSize: '24px'\n" +
                            "}\n" +
                        "},\n" +

                        "xAxis: {\n" +
                            "categories: [" + xtitle + "],\n" +
                            "labels: {\n" +
                                ///"rotation: -30,\n" +
                                "style: {\n" +
                                    "fontSize: '" + tamanio + "px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "yAxis: {\n" +
                            "allowDecimals:false,\n" +
                            "max: " + (max + 0) + ",\n" +
                            "min: " + (0) + ",\n" +
                            "title: {\n" +
                                "text: ''\n" +
                            "},\n" +
                            "labels: {\n" +
                                "style: {\n" +
                                    "fontSize: '16px',\n" +
                                    "color: '#000000'\n" +
                                "}\n" +
                            "}\n" +
                        "},\n" +
                        "legend: {\n" +
                            "labelFormatter: function () {\n" +
                                "return this.name;\n" +
                            "}\n" +
                        "},\n" +
                        "plotOptions: {\n" +
                            "series: {\n" +
                                "lineWidth: 5\n" +
                            "},\n" +
                            "line: {\n" +
                                "dataLabels: {\n" +
                                    "enabled: true,\n" +
                                    "borderRadius: 5,\n" +
                                    //"backgroundColor: 'rgba(0, 0, 0, 0.7)',\n" +
                                    "backgroundColor: 'rgba(220, 220, 220, 1)',\n" +
                                    "borderWidth: 1,\n" +
                                    "borderColor: '#FFF',\n" +
                                    "style: {\n" +
                                        "fontWeight: 'bold'\n" +
                                    "}\n" +
                                "},\n" +
                                "enableMouseTracking: true\n" +
                            "}\n" +
                        "},\n" +
                        "series: [" + series + "]\n" +
                    "});\n" +
                "});\n" +

            "});\n" +

        "})(jQuery);\n" +
    "</script>";

            js.Append(cad);
            Response.Write(js);
        }







        /*protected void data_enlace(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.DataItemIndex > -1)
                {
                    if (e.Row.DataItemIndex == 0)
                    {
                        //gv.HeaderRow.Cells[0].Text = "Numero de Serie";
                        //gv.HeaderRow.Cells[0].HorizontalAlign = HorizontalAlign.Left;
                        //gv.HeaderRow.Cells[1].Text = "Tarjeta";
                        //gv.HeaderRow.Cells[1].HorizontalAlign = HorizontalAlign.Left;
                        //gv.HeaderRow.Cells[2].Text = "Tipo de Uso";
                        //gv.HeaderRow.Cells[2].HorizontalAlign = HorizontalAlign.Left;
                        //gv.HeaderRow.Cells[3].Text = "Tipo de Auto";
                        //gv.HeaderRow.Cells[3].HorizontalAlign = HorizontalAlign.Left;
                        //gv.HeaderRow.Cells[4].Text = "Monto<br/>Máximo";
                        //gv.HeaderRow.Cells[4].HorizontalAlign = HorizontalAlign.Left;
                        //gv.HeaderRow.Cells[5].Text = "Num. de<br/>Cargas";
                        //gv.HeaderRow.Cells[5].HorizontalAlign = HorizontalAlign.Left;
                        //gv.HeaderRow.Cells[6].Text = "Consumo Total";
                        //gv.HeaderRow.Cells[6].HorizontalAlign = HorizontalAlign.Left;
                    }

                    //Panel div = new Panel();
                    //String ids = e.Row.Cells[0].Text.ToString();
                    //div.ID = "nek0_" + ids;
                    //div.Controls.Add(new LiteralControl(ids));
                    //e.Row.Cells[0].Text = "";
                    //e.Row.Cells[0].Controls.Add(div);
                    //div = null;

                    //div = new Panel();
                    //div.ID = "nek1_" + ids;
                    //div.Controls.Add(new LiteralControl(e.Row.Cells[1].Text.Trim()));
                    //e.Row.Cells[1].Text = "";
                    //e.Row.Cells[1].Controls.Add(div);
                    //div = null;

                    //div = new Panel();
                    //div.ID = "nek2_" + ids;
                    //div.Controls.Add(new LiteralControl(e.Row.Cells[2].Text.Trim()));
                    //e.Row.Cells[2].Text = "";
                    //e.Row.Cells[2].Controls.Add(div);
                    //div = null;

                    //div = new Panel();
                    //div.ID = "nek3_" + ids;
                    //div.Controls.Add(new LiteralControl(e.Row.Cells[3].Text.Trim()));
                    //e.Row.Cells[3].Text = "";
                    //e.Row.Cells[3].Controls.Add(div);
                    //div = null;

                    //div = new Panel();
                    //div.ID = "nek4_" + ids;
                    //div.Controls.Add(new LiteralControl(e.Row.Cells[4].Text.Trim()));
                    //e.Row.Cells[4].Text = "";
                    //e.Row.Cells[4].Controls.Add(div);
                    //div = null;

                    //div = new Panel();
                    //div.ID = "nek5_" + ids;
                    //div.Controls.Add(new LiteralControl(e.Row.Cells[5].Text.Trim()));
                    //e.Row.Cells[5].Text = "";
                    //e.Row.Cells[5].Controls.Add(div);
                    //div = null;

                    //div = new Panel();
                    //div.ID = "nek6_" + ids;
                    //div.Controls.Add(new LiteralControl(String.Format("{0:0.00}", float.Parse(e.Row.Cells[6].Text.Trim()))));
                    //e.Row.Cells[6].Text = "";
                    //e.Row.Cells[6].Controls.Add(div);
                    //div = null;

                }
            }
            catch (Exception er)
            {
                Response.Write(er.ToString());
            }
        }*/





    }
}
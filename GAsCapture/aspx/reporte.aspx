<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reporte.aspx.cs" Inherits="GAsCapture.aspx.reporte" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <link rel="stylesheet" href="../css/jquery-ui30.css" />
   <link rel="stylesheet" href="../css/jquery300-ui.css?t=789" media="screen" />
    <style>
        html {
            font-family: arial;
            -ms-text-size-adjust: 100%;
            -webkit-text-size-adjust: 100%
        }

        body {
            margin: 0;
            overflow: hidden;
        }

        #tablon {
            /*background-color: #00FF00;*/
            width: 100vw;
            height: 100vh;
            overflow: auto;
        }

        #laventana {
            /*background-color: #FFFF00;*/
            width: 99vw;
            height: 91vh;
        }

        
    
    .fechapicker {
        margin-left:20px;
        margin-bottom:10px;
        /*background-color: rgba(52,152,219,0.8);*/
         background: #3498db;
        border-radius: 12px;
        border: 0;
        box-sizing: border-box;
        color: #fff;
        font-size: 18px;        
        outline: 0;
        padding: 4px 20px 0;
        width: 150px;
        height: 30px;
    }

    .fechapicker::placeholder {
        color: #fff;
        opacity: 0.7; /* Firefox */
    }



    #enviar{
        cursor:pointer;
    }

    #enviar2{
       cursor:pointer;
    }

         
.box {
  display:inline-block;
}


.box select {
  background-color: #0563af;
  color: white;
  padding: 5px;
  width: 250px;
  border: none;
  font-size: 14px;
  box-shadow: 0 5px 25px rgba(0, 0, 0, 0.2);
  -webkit-appearance: button;
  appearance: button;
  outline: none;
}


.box select option {
  padding: 25px;
}

::-webkit-scrollbar{
  width: 15px;
  background-color: rgba(0,0,0,0.1);
}

::-webkit-scrollbar-thumb{
  /*background-color: rgba(0,119,255,0.7);*/
  background-color: rgba(0,0,200,0.6);
  border-radius: 10px;
}

::-webkit-scrollbar-thumb:hover{
  background-color: rgba(0,0,255,0.8);
  cursor:pointer;
}
    </style>
    <title></title>
    <script type="text/javascript" src="../js/jquery-3.6.0.js"></script>
<script type="text/javascript" src="../js/jquery-ui20.js"></script>
<script type="text/javascript">
var x;
x = $(document);
x.ready(def_eventos);

    <% guion(); %>

    function def_eventos() {

        if ($("#ident").val()!="1") {
            $("#ddlmarca").hide();
            $("#ddlagencia").hide();
        }

        $(".fechapicker").datepicker({
            changeMonth: true,
            changeYear: true,
            dateFormat: 'dd/mm/yy'
        });

        $("#ddlmarca").change(function () {
            var laagencia = $("#ddlmarca").val();
            $('#ddlagencia').empty();
            for (i = 0; i < lasagencias.length; i++) {
                if (laagencia == lasagencias[i][0]) {
                    $('#ddlagencia').append($('<option>', {
                        value: lasagencias[i][1],
                        text: lasagencias[i][1]
                    }));
                }
            }
        });

        var marca = $("#ddlmarca").val();
        $('#ddlagencia').empty();
        for (i = 0; i < lasagencias.length; i++) {
            if (marca == lasagencias[i][0]) {
                $('#ddlagencia').append($('<option>', {
                    value: lasagencias[i][1],
                    text: lasagencias[i][1]
                }));
            }
        }

        $("#enviar").click(function () {

            if (diferencia($.trim($("#fecha1").val()), $.trim($("#fecha2").val()))) {
                if ($("#ident").val() == "1") {
                    $('#laventana').attr("src", "filtrado.aspx?ident=" + $("#ident").val() + "&marc=" + $("#ddlmarca").val() + "&agen=" + $("#ddlagencia").val() + "&fecini=" + $("#fecha1").val() + "&fecfin=" + $("#fecha2").val());
                }
                else {
                    $('#laventana').attr("src", "filtrado.aspx?ident=" + $("#ident").val() + "&marc=" + $("#marc").val() + "&agen=" + $("#agen").val() + "&fecini=" + $("#fecha1").val() + "&fecfin=" + $("#fecha2").val());
                } 
            }
        });

        $("#enviar2").click(function () {

            if ($("#ident").val() == "1") {
                $('#laventana').attr("src", "filtrado2.aspx?ident=" + $("#ident").val() + "&marc=" + $("#ddlmarca").val() + "&agen=" + $("#ddlagencia").val());
            } 
            else {
                $('#laventana').attr("src", "filtrado2.aspx?ident=" + $("#ident").val() + "&marc=" + $("#marc").val() + "&agen=" + $("#agen").val());
            } 
            
        });

    }


    function diferencia(fecha_ini, fecha_fin) {
        var fechaini = fecha_ini.split("/");
        var fechafin = fecha_fin.split("/");

        const fecha1 = new Date(parseInt(fechaini[2]), (parseInt(fechaini[1]) - 1), parseInt(fechaini[0]));
        const fecha2 = new Date(parseInt(fechafin[2]), (parseInt(fechafin[1]) - 1), parseInt(fechafin[0]));

        const dias = Math.round((fecha2 - fecha1) / (1000 * 60 * 60 * 24));

        if (dias > 95) {
            alert("Rango Mayor a 95 Días, No Está Permitido...");
            return false;
        }
        else return true;
    }


</script>


</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="ident" runat="server" />
        <asp:HiddenField ID="marc" runat="server" />
        <asp:HiddenField ID="agen" runat="server" />
        <center>                
    <table id="tablon" border="0">
        <tr>
            <td style="height: 5vh;">
                <center>
                    <table border="0">
                        <tr valign="top">
                            <td valign="top">
                                <div class="box">
                                    <font color="#000000" size="4">Marca:</font>&nbsp;<asp:DropDownList ID="ddlmarca" runat="server" AutoPostBack="false"></asp:DropDownList>&nbsp; &nbsp; &nbsp;
                                    <font color="#000000" size="4">Agencia:</font>&nbsp;<select id="ddlagencia"></select>
                                </div>
                                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; 
                                <asp:TextBox ID="fecha1" CssClass="fechapicker" runat="server" placeholder="Fecha Inicio" autocomplete="off"></asp:TextBox>&nbsp; &nbsp; &nbsp;
                                <asp:TextBox ID="fecha2" CssClass="fechapicker" runat="server" placeholder="Fecha Fin" autocomplete="off"></asp:TextBox>
                                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; 
                                <img id="enviar" src="../img/tabla.png" height="30" />
                                &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;&nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                <img id="enviar2" src="../img/bgrafica.png" height="30" />
                            </td>
                        </tr>
                    </table>
                </center>
            </td>
        </tr>
        <tr>
            <td style="height:95vh;">                            
                <iframe id="laventana" src="" frameborder="0"></iframe>
            </td>
        </tr>
    </table>
</center>
    </form>
</body>
</html>

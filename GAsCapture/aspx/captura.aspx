<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="captura.aspx.cs" Inherits="GAsCapture.aspx.captura" %>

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
}


::-webkit-scrollbar {
    width: 10px;
}

::-webkit-scrollbar-thumb {
    background-color: rgba(52,152,219,0.7);
    border-radius: 5px;
}

::-webkit-scrollbar-thumb:hover {
        background-color: rgba(66,35,168,1.0);
    }



#tablon{
    width: 80vw;
    /*height: 100vh;*/
}

    .input-data {
        height: 40px;
        margin: 23px 23px;
        position: relative;
        margin-bottom:15px;
    }

    .input-data input {
        outline: none;
        box-sizing: border-box;
        display: block;
        width: 100%;
        height: 100%;
        border: none;
        font-size: 18px;
        border-bottom: 2px solid rgba(0,0,0, 0.12);
    }

        .input-data input:focus ~ label, .textarea textarea:focus ~ label,
        .input-data input:valid ~ label, .textarea textarea:valid ~ label {
            transform: translateY(-20px);
            font-size: 22px;
            color: #3498db;
            margin-bottom: 5px;
        }

        
        .input-data label {
            position: absolute;
            pointer-events: none;
            bottom: 10px;
            font-size: 18px;
            transition: all 0.3s ease;
        }

        .input-data .underline {
            position: absolute;
            bottom: 0;
            height: 2px;
            width: 100%;
        }

            .input-data .underline:before {
                position: absolute;
                content: "";
                height: 2px;
                width: 100%;
                background: #3498db;
                transform: scaleX(0);
                transform-origin: center;
                transition: transform 0.3s ease;
            }

        .input-data input:focus ~ .underline:before,
        .input-data input:valid ~ .underline:before{
            transform: scale(1);
        }

        

    .fechapicker {
        margin-left:0px;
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

            
    select {
  margin-left:5px;
  margin-bottom:10px;
  background-color: #3498db;
  color: white;
  padding: 5px;
  width: 170px;
  border: none;
  font-size: 16px;
  box-shadow: 0 5px 25px rgba(0, 0, 0, 0.2);
  -webkit-appearance: button;
  appearance: button;
  outline: none;
}

    
    
#foto {
    display: none;
}

#ticket {
    display: none;
}


.cosme {
    width: 100%;
    background-color: rgba(52,152,219,0.3);
    /*border: 1px solid #fff;*/
    border: 1px solid rgba(0,96,122,0.3);
    /*display: inline-block;*/
    display: inline-flex;
    padding: 6px 12px;
    border-radius: 15px;
    align-items: center;
    cursor: pointer;
    margin-bottom:15px;
}

    .cosme:hover {
        box-shadow: 0 3px 15px 3px rgba(0,25,140,0.8);        
    }

    /*#linea {
        height: 5px;
        background-color: #3498db;
    }*/

    .eti{
        color: #3498db;
        font-size: 18px;
        /*background-color:#00FF00;*/
    }
        
    </style>

    <title></title>

    <script type="text/javascript" src="../js/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="../js/jquery-ui20.js"></script>
    <script type="text/javascript">
    var x,bfoto,bticket;
    x = $(document);
    x.ready(def_eventos);

      <% guion(); %>

        function def_eventos() {

            bfoto = false;
            bticket = false;

            $(".fechapicker").datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd/mm/yy'
            });
            
            $("#vins").change(function () {
                llenar_combos();
            });

            if (($("#cmd").val() == "") && ($("#comando").val() != "editar")) {
                llenar_combos();
                act_boton2();
            }

            if ($("#comando").val() == "editar") {
                $("#labfoto").hide();
                $("#labticket").hide();
                $('#vins').val($('#elvin').val());
                llenar_combos();                
            }

        }

        function llenar_combos() {
            var elvin;
            elvin = $("#vins").val();

            for (i = 0; i < tablaconsumomax.length; i++) {

                if (elvin == tablaconsumomax[i][4]) {
                    $('#labtarjeta').text(tablaconsumomax[i][0]);
                    $('#labtipodeuso').text(tablaconsumomax[i][1]);
                    $('#labtipodeauto').text(tablaconsumomax[i][2]);
                    $('#labmonto').text(tablaconsumomax[i][3]);
                    $('#labmodelo').text(tablaconsumomax[i][5]);
                    break;
                }

            }
        }
                
        function cambiar1() {
            bfoto = false;
            var file = $('#foto')[0].files[0];


            if (file) {
                //alert(file.name);
                //NO JALÓ $('.cosme').append("<img src='../img/flechaarriba.png' width='35' height='40' />&nbsp;");
                $('#labfoto').text(file.name);
                bfoto = true;
            }
        }


        function cambiar2() {
            bticket = false;
            var file = $('#ticket')[0].files[0];


            if (file) {
                //alert(file.name);
                //NO JALÓ $('.cosme').append("<img src='../img/flechaarriba.png' width='35' height='40' />&nbsp;");
                $('#labticket').text(file.name);
                bticket = true;
            }
        }

        function act_boton2() {
            $("#fecha1").val("");
            $("#lafecha").val("");
            $("#elvin").val("");
            $("#latarjeta").val("");
            $("#eltipodeuso").val("");
            $("#eltipodeauto").val("");
            $("#elmonto").val("");
            $("#elmodelo").val("");
            $('#labticket').html("<img src='../img/flechaarriba_blue.png' width='30' height='35' /> &nbsp; Ticket");
            $('#labfoto').html("<img src='../img/flechaarriba_blue.png' width='30' height='35' /> &nbsp; Foto");
            $("#foto").val("");
            $("#ticket").val("");
            $("#c3").val("");
            $("#c4").val("");
            $("#c5").val("");
            $("#c6").val("");
            $("#c7").val("");
        }

        function act_boton() {
            $("#elvin").val($("#vins").val());
            $("#latarjeta").val($("#labtarjeta").text());
            $("#eltipodeuso").val($("#labtipodeuso").text());
            $("#eltipodeauto").val($("#labtipodeauto").text());
            $("#elmonto").val($("#labmonto").text());
            $("#elmodelo").val($("#labmodelo").text());

            if ($("#fecha1").val() == "") { alert("Fecha es Requerida"); return true; }
            $("#lafecha").val($("#fecha1").val());

            if ($("#elmonto").val() == "") { alert("el Monto es Requerido"); return true; }
            
            if ($("#comando").val() == "nuevo") {
                if (!bfoto) { alert("Foto es Requerida"); return true; }
                if (!bticket) { alert("Ticket es Requerida"); return true; }
            }

            if (($.trim($("#c3").val()) == "") || ($.trim($("#c4").val()) == "") || ($.trim($("#c5").val()) == "") || ($.trim($("#c6").val()) == "") || ($.trim($("#c7").val()) == "")) { alert("Todos Los campos son requeridos."); return true; }

            if (chk_int($.trim($("#c3").val()))) { alert("Kilometrage Inicial:  sólo numero entero."); return true; }
            if (chk_int($.trim($("#c4").val()))) { alert("Kilometrage Final:  sólo numero entero."); return true; }

            $("#cmd").val("Enviar");
            /////alert($("#lafecha").val() + " - " + $("#latarjeta").val() + " - " + $("#eltipodeauto").val() + " - " + $("#foto").val() + " - " + $("#ticket").val() + " - " + $("#c1").val() + " - " + $("#c2").val() + " - " + $("#c3").val() + " - " + $("#c4").val() + " - " + $("#c5").val() + " - " + $("#c6").val() + " - " + $("#c7").val());

            document.forms[0].submit();
        }


        function chk_int(valor) {
            var n, num;
            for (n = 0; n < valor.length; n++) {
                num = valor.charCodeAt(n);
                if (!((num > 47) && (num < 58))) return true;
            }

            return false;
        }



    </script>
    

</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="ident" runat="server" />
        <asp:HiddenField ID="comando" runat="server" />
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="ids" runat="server" />
        <asp:HiddenField ID="lafecha" runat="server" />
        <asp:HiddenField ID="elvin" runat="server" />
        <asp:HiddenField ID="latarjeta" runat="server" />
        <asp:HiddenField ID="eltipodeuso" runat="server" />
        <asp:HiddenField ID="eltipodeauto" runat="server" />
        <asp:HiddenField ID="elmonto" runat="server" />
        <asp:HiddenField ID="elmodelo" runat="server" />
        <br />
        <center>
            <asp:Panel ID="pan1" runat="server">
            <table id="tablon" border="0">
                <tr>
                    <td><div style="display: inline-block; margin-left: 17px; margin-bottom: 5px; font-size: 18px;">Fecha:</div>
                        <asp:TextBox ID="fecha1" CssClass="fechapicker" runat="server" placeholder="Fecha Inicio" autocomplete="off"></asp:TextBox>
                        <br /><br />
                    </td>
                </tr>
                <tr>
                    <td>                        
                        <label id="labfoto" for="foto" class="cosme">
                        <img src="../img/flechaarriba_blue.png" width="30" height="35" />&nbsp; Foto
                        </label>
                        <asp:FileUpload ID="foto" onchange="cambiar1()" runat="server" /><br /><br />
                        <label id="labticket" for="ticket" class="cosme">
                        <img src="../img/flechaarriba_blue.png" width="30" height="35" />&nbsp; Ticket
                        </label>
                        <br />
                        <br />
                        <asp:FileUpload ID="ticket" onchange="cambiar2()" runat="server" />
                        <div style="display: inline-block; margin-left: 10px; margin-bottom: 5px; font-size: 20px;">VIN:&nbsp;</div>
                        <asp:DropDownList ID="vins" runat="server" AutoPostBack="false"></asp:DropDownList>
                        <div style="display: inline-block; margin-left: 15px; margin-bottom: 5px; font-size: 20px;">Tarjeta:</div>
                        <label id="labtarjeta" class="eti"></label>
                        <div style="display: inline-block; margin-left: 15px; margin-bottom: 5px; font-size: 20px;">Tipo de Uso:</div>
                        <label id="labtipodeuso" class="eti"></label>
                        <div style="display: inline-block; margin-left: 15px; margin-bottom: 5px; font-size: 20px;">Tipo de Auto:</div>
                        <label id="labtipodeauto" class="eti"></label>
                        <div style="display: inline-block; margin-left: 15px; margin-bottom: 5px; font-size: 20px;">Monto:</div>
                        <label id="labmonto" class="eti"></label>
                        <div style="display: inline-block; margin-left: 15px; margin-bottom: 5px; font-size: 20px;">Modelo:</div>
                        <label id="labmodelo" class="eti"></label>
                        <br /><br />
                                                
                        <div class="input-data">
                            <asp:TextBox ID="c3" runat="server" MaxLength="10" autocomplete="off" required></asp:TextBox>
                            <div class="underline"></div>
                            <label for="c3">Kilometraje Inicial:</label>
                        </div>
                        <div class="input-data">
                            <asp:TextBox ID="c4" runat="server" MaxLength="10" autocomplete="off" required></asp:TextBox>
                            <div class="underline"></div>
                            <label for="c4">Kilometraje Final:</label>
                        </div>
                        <div class="input-data">
                            <asp:TextBox ID="c5" runat="server" MaxLength="20" autocomplete="off" required></asp:TextBox>
                            <div class="underline"></div>
                            <label for="c5">Cantidad que se Carga:</label>
                        </div>
                        <div class="input-data">
                            <asp:TextBox ID="c6" runat="server" MaxLength="100" autocomplete="off" required></asp:TextBox>
                            <div class="underline"></div>
                            <label for="c6">Nombre de la Persona Que Carga:</label>
                        </div>
                        <div class="input-data">
                            <asp:TextBox ID="c7" runat="server" MaxLength="50" autocomplete="off" required></asp:TextBox>
                            <div class="underline"></div>
                            <label for="c7">Puesto Persona Que Carga:</label>
                        </div>
                        <center>
                            <img id="bclear" width="50" src="../img/clear.png" alt="" style="cursor: pointer;" onclick="act_boton2();" />
                            <img id="benviar" width="100" src="../img/enviar.png" alt="" style="cursor: pointer; margin-left: 100px;" onclick="act_boton();" />
                        </center>

                    </td>
                </tr>
            </table>
            </asp:Panel>
        </center>
    </form>
</body>
</html>

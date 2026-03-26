<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="catconsumo.aspx.cs" Inherits="GAsCapture.aspx.catconsumo" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
<link rel="stylesheet" type="text/css" href="../css/estilo_popup2.css"  />
    <style type="text/css">
    body
    {
        font-family:Arial;
        font-size:smaller;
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


    </style>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/plugin_popup.js"></script>  
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        <% guion(); %>

        function def_eventos() {
            otravez();
            $("#gv").attr("style", "border-collapse:collapse;");
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:60px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:300px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:300px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
          
            $("#larow").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#380865;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            ////$("#pan1").attr("style", "width:" + ($("#gv").width() + 25) + "px;height:" + (screen.height - 220).toString() + "px;overflow:auto;");
            $("#pan1").attr("width", (((screen.width) * 95) / 100));
            $("#pan1").attr("height", ((screen.height * 80) / 100));
            $("[id^='pop']").hover(po1, po2);
            $("[class^='hor']").contextMenu({ menu: 'myMenu' }, function (action, el, pos) {
                switch (action) {
                    case "New": $("#pan3").hide(); nuevo(); break;
                    case "Editar": $("#pan3").hide(); $("#ids").val($.trim($(el).children(":eq(0)").text())); editar($.trim($(el).children(":eq(1)").text()), $.trim($(el).children(":eq(2)").text()), $.trim($(el).children(":eq(3)").text()) ,$.trim($(el).children(":eq(4)").text())); break;
                    case "Delete": $("#ids").val($.trim($(el).children(":eq(0)").text())); $("#cmd").val("borrar"); document.forms[0].submit(); break;
                    case "quit": break;
                }
            }
            );


            if ($("#cmd").val() == "") $("#snuevo").hide();
            else {
                switch ($("#cmd").val()) {
                    case "nuevo": $("#boton2").attr("value", "agregar"); break;
                    case "editar": $("#boton2").attr("value", "Editar"); break;
                }
            }



            $("#tarjeta").change(function () {
                var tipodetarjeta = $("#tarjeta").val();
                $('#tipodeuso').empty();
                for (i = 0; i < tarjetas.length; i++) {
                    if (tipodetarjeta == tarjetas[i][0]) {
                        $('#tipodeuso').append($('<option>', {
                            value: tarjetas[i][1],
                            text: tarjetas[i][1]
                        }));
                    }
                }
            });

            //$('#latarjeta').val($("#tarjeta").val());

            tipodetarjeta = $("#tarjeta").val();
            $('#tipodeuso').empty();
            for (i = 0; i < tarjetas.length; i++) {
                if (tipodetarjeta == tarjetas[i][0]) {
                    $('#tipodeuso').append($('<option>', {
                        value: tarjetas[i][1],
                        text: tarjetas[i][1]
                    }));
                }
            }

            
            //$("#eltipodeuso").val($('#tipodeuso').val());
            $("#boton10").attr("value", "Cancelar");
        }


        function nuevo() {
            $("#boton").hide();
            $("#snuevo").show();
            $("#boton2").attr("value", "Agregar");
            $("#t3").val("");
        }

        function editar(tarjeta,tipodeuso,tipodeauto,monto) {
            $("#snuevo").show();
            $("#boton2").attr("value", "Editar");

            $('#tipodeuso').empty();
            for (i = 0; i < tarjetas.length; i++) {
                if (tarjeta == tarjetas[i][0]) {
                    $('#tipodeuso').append($('<option>', {
                        value: tarjetas[i][1],
                        text: tarjetas[i][1]
                    }));
                }
            }

            $("#tarjeta").val(tarjeta);
            $("#tipodeuso").val(tipodeuso);
            $("#tipodeauto").val(tipodeauto);
            $("#t3").val(monto);
        }

        function act_boton() {

            $("#latarjeta").val($('#tarjeta').val());
            $("#eltipodeuso").val($('#tipodeuso').val());
            $("#eltipodeauto").val($('#tipodeauto').val());

            switch ($("#boton2").attr("value")) {
                case "Agregar": if (chekeo(true)) { return; } $("#cmd").val("nuevo"); break;
                case "Editar": if (chekeo(false)) { return; } $("#cmd").val("editar"); break;
            }
            document.forms[0].submit();
        }


        function act_boton10() {
            $("#boton").show();
            $("#snuevo").hide();
            $("#t1").val("");
            $("#pan3").show();
        }


        function chekeo(quien) {
            if (quien) {
                if ($.trim($("#t3").val()) == "" ) { alert("El Monto Max. es requerido"); return true; }
            }
            else {
                if ($.trim($("#t3").val()) == "") { alert("El Monto Max. es requerido"); return true; }
            }
            //////////////if (!email_val($.trim($("#t4").val()))) { alert("Correo no válido."); return true; }
            //////////////////if (chk_int($.trim($("#t3").val()))) { alert("Agencia:sólo numero entero."); return true; }
            return false;
        }

        /*function email_val(correo) {
            var regex = /^([a-zA-Z0-9_\.\-\+])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$/;
            return regex.test(correo);
        }

        function chk_int(valor) {
            var n, num;
            for (n = 0; n < valor.length; n++) {
                num = valor.charCodeAt(n);
                if (!((num > 47) && (num < 58))) return true;
            }

            return false;
        }*/

        function otravez() {
            var i;

            i = 0;
            $("#gv tr").each(function () {
                if (i > 0) {
                    $(this).attr("id", $.trim($(this).children(":eq(0)").text()) + "_" + i);
                    $(this).attr("class", "hor" + i);
                    $(this).children(":first").attr("id", "ver" + i);
                }
                else {
                    $(this).attr("id", "encab0");
                }
                i++;
            }
        );
        }


        function estilo1() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;font-weight: bold;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#DBBCF8;cursor:pointer;");
        }

        function estilo2() {
            $("#" + $(this).attr("id")).attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;cursor:default;");
        }

        function po1() {
            var id = $(this).attr("id");
            switch (id) {
                case "pop1": $("#" + id).attr("src", "../img/3b.png"); break;
                case "pop2": $("#" + id).attr("src", "../img/7b.png"); break;
                case "pop3": $("#" + id).attr("src", "../img/4b.png"); break;
            }
            $("#" + id).animate({ opacity: 1.0 }, 500);
        }

        function po2() {
            var id = $(this).attr("id");
            switch (id) {
                case "pop1": $("#" + id).attr("src", "../img/3a.png"); break;
                case "pop2": $("#" + id).attr("src", "../img/7a.png"); break;
                case "pop3": $("#" + id).attr("src", "../img/4a.png"); break;
            }
            $("#" + id).animate({ opacity: 0.3 }, 500);
            $("#" + id).attr("style", "-ms-filter:'progid:DXImageTransform.Microsoft.Alpha(Opacity=30)';filter: alpha(opacity=30);-moz-opacity:0.3;-khtml-opacity: 0.3;opacity: 0.3;");
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <asp:HiddenField ID="cmd" runat="server" />
    <asp:HiddenField ID="ids" runat="server" />
    <asp:HiddenField ID="latarjeta" runat="server" />
    <asp:HiddenField ID="eltipodeuso" runat="server" />
    <asp:HiddenField ID="eltipodeauto" runat="server" />
          <asp:Panel ID="pan3" runat="server">
          <center>
          <table>
          <tr>
          <td>
          <table cellspacing="1" id="latabla" style="border-collapse:collapse;">
	      <tr id="larow">
          <th align="left" width="65">Id</th>
          <th align="left" width="155">Tarjeta</th>
          <th align="left" width="305">Tipo de Uso</th>
          <th align="left" width="305">Tipo de Auto</th>
          <th align="left" width="150">Monto Maximo</th>
		  </tr>          </table>       
          <asp:Panel ID="pan1" runat="server">
             <asp:GridView ID="gv" runat="server" GridLines="None" onrowdatabound="data_enlace"></asp:GridView>
          </asp:Panel>
          </td>
          </tr>
          </table>
          </center>
          </asp:Panel>
         <asp:Panel ID="snuevo" runat="server">
         <center>
         <asp:Label ID="laberror" runat="server"></asp:Label>
         <table>
         <tr>
         <td align="right">Tarjeta:</td>
         <td>
         <asp:DropDownList ID="tarjeta" runat="server" Width="300" AutoPostBack="false"></asp:DropDownList></td>
         </tr>
         <tr>
         <td align="right">Tipo de Uso:</td>
         <td><select id="tipodeuso" style="width:300px;"></select></td>
         </tr>         
         <tr>
         <td align="right">Tipo de Auto:</td>
         <td><asp:DropDownList ID="tipodeauto" runat="server" Width="300" AutoPostBack="false"></asp:DropDownList></td>
         </tr>
         <tr>
         <td align="right">Monto Maximo:</td>
         <td><asp:TextBox ID="t3" runat="server" MaxLength="15" Width="300px"></asp:TextBox></td>
         </tr>         
         </table>
         <input id="boton2" type="button" onclick="act_boton();" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
         <input id="boton10" type="button" onclick="act_boton10();" />
         </center>
         </asp:Panel>
         
       <ul id="myMenu" class="contextMenu">
			<li class="New"><a href="#New"><img id="pop1" src="../img/3a.png" border="0" alt="" /></a></li>
            <li class="Editar"><a href="#Editar"><img id="pop2" src="../img/7a.png" border="0" alt="" /></a></li>
            <li class="Delete"><a href="#Delete"><img id="pop3" src="../img/4a.png" border="0" alt="" /></a></li>
		</ul>
    </form>
</body>
</html>


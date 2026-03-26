<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="cat3.aspx.cs" Inherits="GAsCapture.aspx.cat3" %>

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

    
            
    select {
  margin-left:5px;
  margin-bottom:10px;
  background-color: #3498db;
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
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:40px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:60px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:300px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:200px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:130px;");
            $("[id^='gv_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:180px;");
            $("[id^='gv_nek7']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:130px;");
            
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
                    case "Editar": $("#pan3").hide(); $("#ids").val($.trim($(el).children(":eq(0)").text())); editar($.trim($(el).children(":eq(2)").text()), $.trim($(el).children(":eq(3)").text()), $.trim($(el).children(":eq(4)").text()), $.trim($(el).children(":eq(5)").text()), $.trim($(el).children(":eq(6)").text()), $.trim($(el).children(":eq(7)").text())); break;
                    case "Delete": $("#ids").val($.trim($(el).children(":eq(0)").text())); $("#cmd").val("borrar"); document.forms[0].submit(); break;
                    case "quit": break;
                }
            }
            );

            llenar_combos();

            $("#tarjeta").change(function () {
                llenar_combos();
            });

            $("#tipodeuso").change(function () {
                llenar_combos2();
            });

            $("#tipodeauto").change(function () {
                llenar_combos3();
            });


            if ($("#cmd").val() == "") $("#snuevo").hide();
            else {
                switch ($("#cmd").val()) {
                    case "nuevo": $("#boton2").attr("value", "agregar"); break;
                    case "editar": $("#boton2").attr("value", "Editar"); break;
                }
            }
        }


        function llenar_combos() {
            var tarjeta, tipouso, tipoauto, monto;
            var primero = true;
            var segundo = true;
            tarjeta = $("#tarjeta").val();
            $('#tipodeuso').empty();
            for (i = 0; i < tablaconsumomax.length; i++) {
                if (tarjeta == tablaconsumomax[i][0]) {

                    if (primero) {
                        primero = false;
                        tipouso = tablaconsumomax[i][1];
                        tipoauto = tablaconsumomax[i][2];
                        monto = tablaconsumomax[i][3];
                        $('#tipodeuso').empty();
                        $('#tipodeuso').append($('<option>', {
                            value: tipouso,
                            text: tipouso
                        }));
                        $('#tipodeauto').empty();
                        $('#tipodeauto').append($('<option>', {
                            value: tipoauto,
                            text: tipoauto
                        }));
                    }
                    else {
                        if (tipouso != tablaconsumomax[i][1]) {
                            segundo = false;
                            tipouso = tablaconsumomax[i][1];
                            $('#tipodeuso').append($('<option>', {
                                value: tablaconsumomax[i][1],
                                text: tablaconsumomax[i][1]
                            }));
                        }
                        else {
                            //alert(tablaconsumomax[i][0] + " - " + tablaconsumomax[i][1] + " - " + tablaconsumomax[i][2] + " - " + tablaconsumomax[i][3]);
                            if (segundo) {
                                $('#tipodeauto').append($('<option>', {
                                    value: tablaconsumomax[i][2],
                                    text: tablaconsumomax[i][2]
                                }));
                            }
                        }
                    }
                } //end tarjeta
            }

            $('#labmonto').text(monto);
            $("#boton10").attr("value", "Cancelar");
        }

        function llenar_combos2() {
            var tarjeta, tipouso;
            var primero = true;
            tarjeta = $("#tarjeta").val();
            tipouso = $("#tipodeuso").val();
            $('#tipodeauto').empty();

            for (i = 0; i < tablaconsumomax.length; i++) {
                if ((tarjeta == tablaconsumomax[i][0]) && (tipouso == tablaconsumomax[i][1])) {

                    if (primero) {
                        primero = false;
                        $('#labmonto').text(tablaconsumomax[i][3]);
                    }

                    $('#tipodeauto').append($('<option>', {
                        value: tablaconsumomax[i][2],
                        text: tablaconsumomax[i][2]
                    }));

                } //end tarjeta
            }
        }

        function llenar_combos3() {
            var tarjeta, tipouso, tipoauto;
            var primero = true;
            tarjeta = $("#tarjeta").val();
            tipouso = $("#tipodeuso").val();
            tipoauto = $("#tipodeauto").val();

            for (i = 0; i < tablaconsumomax.length; i++) {

                if ((tarjeta == tablaconsumomax[i][0]) && (tipouso == tablaconsumomax[i][1]) && (tipoauto == tablaconsumomax[i][2])) {
                    $('#labmonto').text(tablaconsumomax[i][3]);
                }

            }
        }


        function nuevo() {
            $("#boton").hide();
            $("#snuevo").show();
            $("#boton2").attr("value", "Agregar");
            $("#t1").val("");
            $("#t2").val("");
        }

        function editar(tarjeta, tipodeuso, tipodeauto, montomax, vin, modelo) {
            //alert(tarjeta + " - " + tipodeuso + " - " + tipodeauto + " - " + montomax + " - " + vin + " - " + modelo);
            $("#snuevo").show();
            $("#boton2").attr("value", "Editar");
            $("#tarjeta").val(tarjeta);
            llenar_combos();
            $("#tipodeuso").val(tipodeuso);
            llenar_combos2();
            $("#tipodeauto").val(tipodeauto);
            llenar_combos3();
            $("#labmonto").val(montomax);
            $("#t1").val(vin);
            $("#t2").val(modelo);
        }

        function act_boton() {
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

            $("#latarjeta").val($("#tarjeta").val());
            $("#eltipodeuso").val($("#tipodeuso").val());
            $("#eltipodeauto").val($("#tipodeauto").val());
            $("#elmonto").val($("#labmonto").text());

            if ($("#elmonto").val() == "") { alert("el Monto es Requerido"); return true; }

            if (quien) {
                if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "") { alert("los campos son requeridos."); return true; }
            }
            else {
                if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "") { alert("los campos son requeridos."); return true; }
            }
            //////////////if (!email_val($.trim($("#t4").val()))) { alert("Correo no válido."); return true; }
            /////////////////////if (chk_int($.trim($("#t3").val()))) { alert("Agencia:sólo numero entero."); return true; }
            return false;
        }

        function email_val(correo) {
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
        }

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
        <asp:HiddenField ID="ident" runat="server" />
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="ids" runat="server" />
        <asp:HiddenField ID="latarjeta" runat="server" />
        <asp:HiddenField ID="eltipodeuso" runat="server" />
        <asp:HiddenField ID="eltipodeauto" runat="server" />
        <asp:HiddenField ID="elmonto" runat="server" />
        <asp:Panel ID="pan3" runat="server">
          <center>
          <table>
          <tr>
          <td>
              <table cellspacing="1" id="latabla" style="border-collapse: collapse;">
                  <tr id="larow">
                      <th align="left" width="50">Id</th>
                      <th align="left" width="60">Id User</th>
                      <th align="left" width="85">Tarjeta</th>
                      <th align="left" width="305">Tipo de Uso</th>
                      <th align="left" width="205">Tipo de Auto</th>
                      <th align="left" width="135">Monto Max.</th>
                      <th align="left" width="185">VIN</th>
                      <th align="left" width="130">Modelo</th>
                  </tr>
              </table>       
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
             <td><asp:DropDownList ID="tarjeta" runat="server" AutoPostBack="false"></asp:DropDownList></td>
             </tr>
             <tr>
             <td align="right">Tipo de Uso:</td>
             <td><select id="tipodeuso"></select></td>
             </tr>
             <tr>
             <td align="right">Tipo de Auto:</td>
             <td><select id="tipodeauto"></select></td>
             </tr>
             <tr>
             <td align="right"><br />Monto:</td>
             <td><br /><label id="labmonto"></label></td>
             </tr>
             <tr>
             <td align="right"><br />VIN:</td>
             <td><br /><asp:TextBox ID="t1" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
             </tr>
             <tr>
             <td align="right"><br />Modelo:</td>
             <td><br /><asp:TextBox ID="t2" runat="server" MaxLength="50" Width="300px"></asp:TextBox></td>
             </tr>
             </table>
             <br />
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


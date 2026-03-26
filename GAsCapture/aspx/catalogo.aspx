<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="catalogo.aspx.cs" Inherits="GAsCapture.aspx.catalogo" %>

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

    .input-data {
        height: 40px;
        margin: 25px 25px;
        position: relative;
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

        

        
    </style>

    <title></title>

    <script type="text/javascript" src="../js/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="../js/jquery-ui20.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {

            

        }


        function act_boton() {

            if ($.trim($("#t1").val()) == "" || $.trim($("#t2").val()) == "" || $.trim($("#t3").val()) == "" || $.trim($("#t4").val()) == "" || $.trim($("#t5").val()) == "" || $.trim($("#t6").val()) == "") { alert("Todos Los campos son requeridos."); return true; }

            if (chk_int($.trim($("#t3").val()))) { alert("No. de Nomina Gerente General:  sólo numero entero."); return true; }
            if (chk_int($.trim($("#t4").val()))) { alert("No. de Nomina Administrativo:  sólo numero entero."); return true; }
            if (chk_int($.trim($("#t5").val()))) { alert("No. de Tarjeta (Monedero):  sólo numero entero."); return true; }

            $("#cmd").val("Enviar");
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
        <asp:HiddenField ID="cmd" runat="server" />
        <asp:HiddenField ID="datos" runat="server" />
        <asp:HiddenField ID="ident" runat="server" />
        <asp:HiddenField ID="idagencia" runat="server" />
        <asp:HiddenField ID="marc" runat="server" />
        <asp:HiddenField ID="agen" runat="server" />
        <asp:HiddenField ID="ids" runat="server" />
        <br />




        <asp:Panel ID="snuevo" runat="server">
            <center>
                <table style="width: 70vw;">
                    <tr>
                        <td>
                            <div class="input-data">
                                <asp:TextBox ID="t1" runat="server" MaxLength="100" autocomplete="off" required></asp:TextBox>
                                <div class="underline"></div>
                                <label for="t1">Nombre Gerente General:</label>
                            </div>
                            <div class="input-data">
                                <asp:TextBox ID="t2" runat="server" MaxLength="100" autocomplete="off" required></asp:TextBox>
                                <div class="underline"></div>
                                <label for="t2">Nombre Administrativo:</label>
                            </div>

                            <div class="input-data">
                                <asp:TextBox ID="t3" runat="server" MaxLength="20" autocomplete="off" required></asp:TextBox>
                                <div class="underline"></div>
                                <label for="t3">No. de Nomina Gerente General:</label>
                            </div>
                            <div class="input-data">
                                <asp:TextBox ID="t4" runat="server" MaxLength="20" autocomplete="off" required></asp:TextBox>
                                <div class="underline"></div>
                                <label for="t4">No. de Nomina Administrativo:</label>
                            </div>

                            <div class="input-data">
                                <asp:TextBox ID="t5" runat="server" MaxLength="20" autocomplete="off" required></asp:TextBox>
                                <div class="underline"></div>
                                <label for="t5">No. de Tarjeta (Monedero):</label>
                            </div>
                            <div class="input-data">
                                <asp:TextBox ID="t6" runat="server" MaxLength="50" autocomplete="off" required></asp:TextBox>
                                <div class="underline"></div>
                                <label for="t6">Cía. de Servicio de Gasolina:</label>
                            </div>
                            
                            <br />
                            <br />
                            <center>
                                <img id="benviar" width="100" src="../img/enviar.png" alt="" style="cursor: pointer;" onclick="act_boton();" />
                            </center>
                        </td>
                    </tr>
                </table>
            </center>
        </asp:Panel>




    </form>
</body>
</html>

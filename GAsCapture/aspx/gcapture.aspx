<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="gcapture.aspx.cs" Inherits="GAsCapture.aspx.gcapture" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <style>

        html {
    font-family: arial;
    -ms-text-size-adjust: 100%;
    -webkit-text-size-adjust: 100%
}

body {
    margin: 0;
    overflow:hidden;
}
        
/* modal */
.modal-container {
  position: fixed;
  top: 0;
  left: 0;
  z-index: 10;
  width: 100vw;
  height: 100vh;

  display: none;
  justify-content: center;
  align-items: center;
}


.modal-container:target {
  display: flex;
}

#pan1{
    /*background-color:#00FF00;*/
    width: 98vw;
    height: 95vh;
    overflow:auto;
}

#pan1::-webkit-scrollbar {
    width: 8px;
    height:10px;
}

#pan1::-webkit-scrollbar-thumb {
    background-color: rgba(21,80,102,0.9);
    border-radius: 5px;
}

    #pan1::-webkit-scrollbar-thumb:hover {
        background-color: rgba(38,142,181,0.8);        
    }



    .modal {
        /*width: 60rem;*/
        width: 95vw;
        height: 85vh;
        padding: 2rem 1rem;
        border-radius: .8rem;
        color: var(--light);
        background-color: rgba(255,255,255,1.0);
        border: 3px solid #3498db;
        box-shadow: var(--m-shadow, .4rem .4rem 10.2rem .2rem) var(--shadow-1);
        position: relative;
        overflow: hidden;
    }

.link-2 {
  width: 1rem;
  height: 1rem;
  border: 1px solid #008999;
  border-radius: 100rem;
  background: #00E2FF;

  color: inherit;
  font-size: 2.2rem;

  position: absolute;
  top: 1rem;
  right: 1rem;

  display: flex;
  justify-content: center;
  align-items: center;

  transition: .2s;
}

.link-2::before {
  content: '×';
  transform: translateY(-.1rem);
}

.link-2:hover,
.link-2:focus {
  background: #5CFFFA;
  border-color: #5CFFFA;
  transform: translateY(-.2rem);
}

#laventana{
    width: 95vw;
    height: 84vh;
}

    </style>
    <title></title>
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script type="text/javascript" src="../js/plugin_popup.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            otravez();
            $("#gv").attr("style", "border-collapse:collapse;");
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:40px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:50px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:180px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:180px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek7']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:180px;");
            $("[id^='gv_nek8']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek9']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek10']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv_nek11']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv_nek12']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:180px;");
            $("[id^='gv_nek13']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:180px;");
            $("[id^='gv_nek14']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:130px;");
            $("[id^='gv_nek15']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek16']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek17']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek18']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek19']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv_nek20']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:80px;");
            $("[id^='gv_nek21']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek22']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:200px;");
            $("[id^='gv_nek23']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");

            //$("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#268EB5;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);
            $("[class^='hor']").click(function () {
                $("#ids").val($.trim($("#" + $(this).attr("id") + " td:first-child").text().toString()));
                $("#c1").val("Id: " + $.trim($("#" + $(this).attr("id") + " td:first-child").text().toString()));
                //alert($.trim($("#" + $(this).attr("id") + " td div:eq(13)").html()));
                //var imagen = $.trim($("#" + $(this).attr("id")).children(":eq(13)").children().html());
                //alert(imagen.indexOf("src="));
                //alert();
            });
            ////$("#pan1").attr("style", "width:" + ($("#gv").width() + 25) + "px;height:" + (screen.height - 220).toString() + "px;overflow:auto;");
            //$("#pan1").attr("width", (((screen.width) * 95) / 100));
            //$("#pan1").attr("height", ((screen.height * 80) / 100));
            
            $("#regnuevo").click(function () {
                $('#laventana').attr("src", "captura.aspx?ident=" + $("#ident").val() + "&comando=nuevo" + "&ids=");
            });

            $("#regeditar").click(function () {
                if ($('#c1').val() == "") { alert("Seleccione Un Registro..."); return; }
                $('#laventana').attr("src", "captura.aspx?ident=" + $("#ident").val() + "&comando=editar" + "&ids=" + $("#ids").val());
            });

            $("#regeliminar").click(function () {
                if ($('#c1').val() == "") { alert("Seleccione Un Registro..."); return; }
                $("#cmd").val("Borrar");
                document.forms[0].submit();
            });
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


    </script>
</head>
<body>
    <form id="form1" runat="server">
        <asp:HiddenField ID="ident" runat="server" />
        <asp:HiddenField ID="ids" runat="server" />
        <asp:HiddenField ID="cmd" runat="server" />

        <div class="modal-container" id="m1-o"">
           <div class="modal">
             <iframe id="laventana" src="" frameborder="0"></iframe>
             <a href="#m1-c" class="link-2"></a>
           </div>   
        </div>        
        <asp:Panel ID="pan3" runat="server">
            <center>                
                <table border="0">
                    <tr>
                        <td valign="top" align="left">
                            <asp:TextBox ID="c1" style="height:20px;width:80px;font-size:24px;background-color:#FFFFFF;border:0;outline:0;" runat="server"></asp:TextBox>
                            <a href='#m1-o' id='regeditar'><img style='margin-left:50px;' alt='' height='30' src='../img/folder.png' /></a>
                            <img id="regeliminar" style='cursor:pointer;margin-left:50px;' alt='' height='30' src='../img/botonx.png' onclick='window.location.reload();' />
                        </td>
                        <td valign="top" align="right">
                            <a href='#m1-o' id='regnuevo'><img alt='' height='30' src='../img/add.png' /></a>
                            <img id="reload2" style='cursor:pointer;margin-left:50px;' alt='' height='30' src='../img/reload.png' onclick='window.location.reload();' />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">                            
                            <asp:Panel ID="pan1" runat="server">
                                <asp:GridView ID="gv" runat="server" GridLines="None" OnRowDataBound="data_enlace"></asp:GridView>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
            </center>
        </asp:Panel>


        
    </form>
</body>
</html>

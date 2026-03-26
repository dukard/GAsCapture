<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="filtrado.aspx.cs" Inherits="GAsCapture.aspx.filtrado" %>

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
        



#pan1{
    /*background-color:#00FF00;*/
    width: 99vw;
    height: 92vh;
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


        #quick {
            position: relative;
            background-image: url('../img/quick.png');
            background-size: cover;
            background-size: 100% 100%;
            width: 204px;
            height: 48px;
            /*background-attachment: fixed;*/
        }

        #caja {
            position: absolute;
            top: 13px;
            left: 58px;
        }

        #box {
            border: none;
            width: 118px;
            height: 18px;
        }
    </style>
    <title></title>
    <script type="text/javascript" src="../js/jquery-3.6.0.js"></script>
    <script type="text/javascript" src="../js/filters.js"></script>
    <script type="text/javascript">
        var x;
        x = $(document);
        x.ready(def_eventos);

        function def_eventos() {
            otravez();
            $("[id^='gv_nek0']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:150px;");
            $("[id^='gv_nek1']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:100px;");
            $("[id^='gv_nek2']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:300px;");
            $("[id^='gv_nek3']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:200px;");
            $("[id^='gv_nek4']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:70px;");
            $("[id^='gv_nek5']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:70px;");
            $("[id^='gv_nek6']").attr("style", "padding: 0px 0px 0px 5px;overflow:hidden;width:120px;");

            //$("#encab0").attr("style", "font-size:15px;background-color:#FFFFFF;color:#FFFFFF");
            $("#encab0").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#268EB5;color:#FFFFFF");
            $("[class^='hor']").attr("style", "font-size:15px;border-right-style:groove;border-left-style:groove;border-bottom-style:groove;border-right-width:thin;border-left-width:thin;border-bottom-width:thin;border-top-style: groove;border-top-width: thin;background-color:#FFFFFF;");
            $("[class^='hor']").hover(estilo1, estilo2);

            $("#box").keyup(function () {
                $.uiTableFilter($('#gv'), this.value);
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
                    //alert($.trim($(this).children(":eq(6)").text()) + " > " + $.trim($(this).children(":eq(4)").text()));

                    if ($.trim($(this).children(":eq(6)").text()) > parseFloat($.trim($(this).children(":eq(4)").text()))) {
                        $(this).append("<td style='padding:5px;'><img src='../img/botonx.png' width='50' height='50' alt='' /></td>");
                        //alert("Si");
                    }
                    else {
                        $(this).append("<td style='padding:5px;'><img src='../img/ok.png' width='50' height='50' alt='' /></td>");
                        //alert("No");
                    }

                }
                else {
                    $(this).attr("id", "encab0");
                    $(this).append("<th align='left' scope='col'></th>");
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
        <asp:HiddenField ID="marc" runat="server" />
        <asp:HiddenField ID="agen" runat="server" />
        <asp:HiddenField ID="fecini" runat="server" />
        <asp:HiddenField ID="fecfin" runat="server" />

        <table border="0">
            <tr>
                <td align="right">
                    <div id="quick">
                        <div id="caja">
                            <input id="box" name="box" type="text" autocomplete="off" />
                        </div>
                    </div>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <asp:Panel ID="pan1" runat="server">
                        <asp:GridView ID="gv" runat="server" GridLines="None" OnRowDataBound="data_enlace"></asp:GridView>
                    </asp:Panel>
                </td>
            </tr>
        </table>


    </form>
</body>
</html>

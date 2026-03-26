<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="tablaconsumomax.aspx.cs" Inherits="GAsCapture.aspx.tablaconsumomax" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        #ventana1 {
            /*background-color: #00FF00;*/
            width: 49vw;
            height: 97vh;
        }

        #ventana2 {
            /*background-color: #00FFFF;*/
            width: 49vw;
            height: 97vh;
        }

    </style>
</head>
<body>
    <table border="0">
        <tr>
            <td>
                <iframe id="ventana1" src="cat1.aspx" scrolling="auto" frameborder="0"></iframe>
            </td>
            <td>
                <iframe id="ventana2" src="cat2.aspx" scrolling="auto" frameborder="0"></iframe>
            </td>
        </tr>
    </table>
</body>
</html>


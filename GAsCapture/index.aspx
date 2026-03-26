<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="GAsCapture.index" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
</head>
<body style="font-family: Arial">
        
    <form id="form1" runat="server">
            <br />
            <br />
            <br />
            <center>
                <table border="0">
                    <tr>
                        <td></td>
                        <td align="center">
                            <asp:Label ID="laberror" runat="server" ForeColor="#999999"></asp:Label></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td align="right">Login:</td>
                        <td align="left">
                            <asp:TextBox ID="tblogin" runat="server" MaxLength="15"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator ID="rv1" runat="server"
                                ErrorMessage="* Se requiere login" ControlToValidate="tblogin"
                                ValidationGroup="migrupo" ForeColor="#999999"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">Password:</td>
                        <td align="left">
                            <asp:TextBox ID="tbpass" runat="server" MaxLength="15" TextMode="Password"></asp:TextBox>
                        </td>
                        <td>
                            <asp:RequiredFieldValidator ID="rv2" runat="server"
                                ErrorMessage="* Se requiere password" ControlToValidate="tbpass"
                                ValidationGroup="migrupo" ForeColor="#999999"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td align="center">
                            <asp:Button ID="b1" runat="server" Text="Enviar" ValidationGroup="migrupo"
                                OnClick="b1_Click" />
                        </td>
                        <td></td>
                    </tr>
                </table>
            </center>
       


    </form>


</body>
</html>
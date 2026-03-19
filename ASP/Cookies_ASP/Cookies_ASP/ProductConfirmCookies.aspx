<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductConfirmCookies.aspx.cs" Inherits="Cookies_ASP.ProductConfirmCookies" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 343px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Product Confirmation</h2>
            <table>
                <tr>
                    <td>Category:</td>
                    <td class="auto-style1">
                        <asp:Label ID="lblCategory" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>Supplier:</td>
                    <td class="auto-style1">
                        <asp:Label ID="lblSupplier" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>Product:</td>
                    <td class="auto-style1">
                        <asp:Label ID="lblProduct" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>Description:</td>
                    <td class="auto-style1">
                        <asp:Label ID="lblDescription" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>Price:</td>
                    <td class="auto-style1">
                        <asp:Label ID="lblPrice" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>Stock:</td>
                    <td class="auto-style1">
                        <asp:Label ID="lblStock" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtIndex" runat="server" Height="16px" Width="123px"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>
        <p>
            <asp:Label ID="lblConfirm" runat="server" Text="Confirm"></asp:Label>
        </p>
        <asp:Button ID="btnLookup" runat="server" OnClick="btnLookup_Click" Text="Buscar" />
        <p>
            <asp:Label ID="lblResultado" runat="server" Text="Resultado"></asp:Label>
        </p>
    </form>
</body>
</html>

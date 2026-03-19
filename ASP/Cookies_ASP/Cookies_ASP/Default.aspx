<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Cookies_ASP._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Enter Product</h2>

<table style="width:565px; height: 437px;">

<tr>
<td>Category</td>
<td>
<asp:DropDownList ID="ddlCategory" runat="server" Width="200px">
<asp:ListItem>Footwear - Women's</asp:ListItem>
<asp:ListItem>Footwear - Men's</asp:ListItem>
<asp:ListItem>Clothing</asp:ListItem>
</asp:DropDownList>
</td>
</tr>

<tr>
<td>Supplier</td>
<td>
<asp:DropDownList ID="ddlSupplier" runat="server" Width="200px">
<asp:ListItem>Nike</asp:ListItem>
<asp:ListItem>Adidas</asp:ListItem>
<asp:ListItem>Puma</asp:ListItem>
</asp:DropDownList>
</td>
</tr>

<tr>
<td>Product</td>
<td>
<asp:TextBox ID="txtProduct" runat="server" Width="200px"></asp:TextBox>
</td>
</tr>

<tr>
<td>Description</td>
<td>
<asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" Width="200px"></asp:TextBox>
</td>
</tr>

<tr>
<td>Image</td>
<td>
<asp:TextBox ID="txtImage" runat="server" Width="200px"></asp:TextBox>
</td>
</tr>

<tr>
<td>Price</td>
<td>
<asp:TextBox ID="txtPrice" runat="server" Width="200px"></asp:TextBox>
</td>
</tr>

<tr>
<td>Number in Stock</td>
<td>
<asp:TextBox ID="txtStock" runat="server" Width="200px"></asp:TextBox>
</td>
</tr>

<tr>
<td>Number on Order</td>
<td>
<asp:TextBox ID="txtOrder" runat="server" Width="200px"></asp:TextBox>
</td>
</tr>

<tr>
<td style="height: 30px">Reorder Level</td>
<td style="height: 30px">
<asp:TextBox ID="txtReorder" runat="server" Width="200px"></asp:TextBox>
</td>
</tr>

<tr>
<td>
    <asp:Label ID="lblVisitasGlobales" runat="server" Text="Label"></asp:Label>
    </td>
<td>
<asp:Button ID="btnConfirm" runat="server" Text="Confirm" Width="100px" OnClick="btnConfirm_Click1"/>
    <asp:Button ID="btnQueryString" runat="server" OnClick="btnQueryString_Click" Text="Query" />
    <asp:Button ID="btnSession" runat="server" OnClick="btnSession_Click1" Text="Session" />
</td>
</tr>

</table>

    </asp:Content>

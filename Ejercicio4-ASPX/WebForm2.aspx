<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="Ejercicio4_ASPX.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="Label1" runat="server" Text="USE CATEGORY ARRAY"></asp:Label>
        </div>
        <asp:TextBox ID="txtIndex" runat="server"></asp:TextBox>
        <p>
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="LookUp" />
            <asp:Label ID="lblCategory" runat="server" Text="Label"></asp:Label>
        </p>
    </form>
</body>
</html>

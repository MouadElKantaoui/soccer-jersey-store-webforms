<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="At1_Lost.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Connexion</title>
    <link href="Content/style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <h2>Connexion</h2>
        <asp:Label Text="Nom d'utilisateur :" runat="server" /><br />
        <asp:TextBox ID="txtUser" runat="server" /><br /><br />

        <asp:Label Text="Mot de passe :" runat="server" /><br />
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" /><br /><br />

        <asp:Button ID="btnLogin" runat="server" Text="Se connecter" OnClick="btnLogin_Click" />
        <br /><br />
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />
    </form>
</body>
</html>

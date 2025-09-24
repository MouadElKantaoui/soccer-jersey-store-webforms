<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AjoutProduit.aspx.cs" Inherits="At1_Lost.AjoutProduit" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Produits - Admin/Client</title>
    <link href="Content/style.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Ajouter un maillot</h2>

            <asp:Label ID="lblNom" runat="server" Text="Nom :" />
            <asp:TextBox ID="txtNom" runat="server" /><br /><br />

            <asp:Label ID="lblPrix" runat="server" Text="Prix :" />
            <asp:TextBox ID="txtPrix" runat="server" /><br /><br />

            <asp:Label ID="lblImageUrl" runat="server" Text="URL de l'image :" />
            <asp:TextBox ID="txtImageUrl" runat="server" /><br /><br />

            <asp:Label ID="lblDetails" runat="server" Text="Détails :"></asp:Label><br />
            <asp:TextBox ID="txtDetails" runat="server" TextMode="MultiLine" Rows="3" /><br /><br />

            <asp:Button ID="btnAjouter" runat="server" Text="Ajouter Produit" OnClick="BtnAjouter_Click" /><br /><br />

            <div style="position: absolute; top: 20px; right: 30px;">
                <asp:Button ID="btnDeconnexion" runat="server" Text="Se déconnecter" CssClass="btn-deconnexion" OnClick="btnDeconnexion_Click" />
            </div>

            <asp:Label ID="lblMessage" runat="server" ForeColor="Green" /><br /><br />

            <asp:GridView ID="GridViewProduits" runat="server" AutoGenerateColumns="False" DataKeyNames="Id"
                OnRowEditing="GridViewProduits_RowEditing"
                OnRowUpdating="GridViewProduits_RowUpdating"
                OnRowDeleting="GridViewProduits_RowDeleting"
                OnRowCancelingEdit="GridViewProduits_RowCancelingEdit"
                OnRowCommand="GridViewProduits_RowCommand"
                CssClass="gridview">

                <Columns>
                    <asp:BoundField DataField="Nom" HeaderText="Nom" />
                    <asp:BoundField DataField="Prix" HeaderText="Prix" DataFormatString="{0:C}" />

                    <asp:TemplateField HeaderText="Image">
                        <ItemTemplate>
                            <asp:Image ID="imgProduit" runat="server" ImageUrl='<%# Eval("ImageUrl") %>' Width="100px" />
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditImageUrl" runat="server" Text='<%# Bind("ImageUrl") %>' />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Détails">
                        <ItemTemplate>
                            <%# Eval("Details") %>
                        </ItemTemplate>
                        <EditItemTemplate>
                            <asp:TextBox ID="txtEditDetails" runat="server" Text='<%# Bind("Details") %>' TextMode="MultiLine" Rows="2" />
                        </EditItemTemplate>
                    </asp:TemplateField>

                    <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" 
                        EditText="<span class='btn-action'>Modifier</span>" 
                        DeleteText="<span class='btn-action btn-danger'>Supprimer</span>" 
                        UpdateText="<span class='btn-action btn-update'>Mettre à jour</span>" 
                        CancelText="Annuler" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>

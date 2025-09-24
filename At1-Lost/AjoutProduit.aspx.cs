using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace At1_Lost
{
    public partial class AjoutProduit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["Role"] == null)
                    Response.Redirect("Login.aspx");

                string role = Session["Role"].ToString();
                btnAjouter.Visible = role == "Admin";

                lblNom.Visible = txtNom.Visible = (role == "Admin");
                lblPrix.Visible = txtPrix.Visible = (role == "Admin");
                lblImageUrl.Visible = txtImageUrl.Visible = (role == "Admin");
                lblDetails.Visible = txtDetails.Visible = (role == "Admin");

                // Masquer la colonne Modifier/Supprimer pour le client
                if (role == "Client")
                    GridViewProduits.Columns[4].Visible = false;

                ChargerProduits();
            }
        }

        protected void BtnAjouter_Click(object sender, EventArgs e)
        {
            if (txtNom.Text == "" || txtPrix.Text == "" || txtImageUrl.Text == "" || txtDetails.Text == "")
            {
                lblMessage.Text = "Tous les champs sont requis.";
                return;
            }

            string nom = txtNom.Text;
            string imageUrl = txtImageUrl.Text;
            string details = txtDetails.Text;

            if (!decimal.TryParse(txtPrix.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal prix))
            {
                lblMessage.Text = "Prix invalide.";
                return;
            }

            using (SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["MaConnexion"].ConnectionString))
            {
                string query = "INSERT INTO Produits (Nom, Prix, ImageUrl, Details) VALUES (@Nom, @Prix, @ImageUrl, @Details)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Nom", nom);
                cmd.Parameters.AddWithValue("@Prix", prix);
                cmd.Parameters.AddWithValue("@ImageUrl", imageUrl);
                cmd.Parameters.AddWithValue("@Details", details);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            txtNom.Text = txtPrix.Text = txtImageUrl.Text = txtDetails.Text = "";
            lblMessage.Text = "Produit ajouté avec succès.";
            ChargerProduits();
        }

        private void ChargerProduits()
        {
            var produits = new List<dynamic>();
            using (SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["MaConnexion"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM Produits ORDER BY Id DESC", con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    produits.Add(new
                    {
                        Id = rdr["Id"],
                        Nom = rdr["Nom"],
                        Prix = rdr["Prix"],
                        ImageUrl = rdr["ImageUrl"],
                        Details = rdr["Details"]
                    });
                }
            }

            GridViewProduits.DataSource = produits;
            GridViewProduits.DataBind();
        }

        protected void GridViewProduits_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewProduits.EditIndex = e.NewEditIndex;
            ChargerProduits();
        }

        protected void GridViewProduits_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewProduits.EditIndex = -1;
            ChargerProduits();
        }

        protected void GridViewProduits_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            var row = GridViewProduits.Rows[e.RowIndex];
            int id = Convert.ToInt32(GridViewProduits.DataKeys[e.RowIndex].Value);
            string nom = ((TextBox)row.Cells[0].Controls[0]).Text;
            string prixStr = ((TextBox)row.Cells[1].Controls[0]).Text;
            string imgUrl = ((TextBox)row.FindControl("txtEditImageUrl")).Text;
            string details = ((TextBox)row.FindControl("txtEditDetails")).Text;

            if (!decimal.TryParse(prixStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal prix))
            {
                lblMessage.Text = "Prix invalide.";
                return;
            }

            using (SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["MaConnexion"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("UPDATE Produits SET Nom=@n, Prix=@p, ImageUrl=@img, Details=@d WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@n", nom);
                cmd.Parameters.AddWithValue("@p", prix);
                cmd.Parameters.AddWithValue("@img", imgUrl);
                cmd.Parameters.AddWithValue("@d", details);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            GridViewProduits.EditIndex = -1;
            ChargerProduits();
        }

        protected void GridViewProduits_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GridViewProduits.DataKeys[e.RowIndex].Value);
            using (SqlConnection con = new SqlConnection(WebConfigurationManager.ConnectionStrings["MaConnexion"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Produits WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            ChargerProduits();
        }

        protected void GridViewProduits_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "VoirDetails")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                lblMessage.Text = $"Détails demandés pour le maillot ID: {id}";
            }
        }

        protected void btnDeconnexion_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}

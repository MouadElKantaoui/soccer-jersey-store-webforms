using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace At1_Lost
{
    public partial class Login : System.Web.UI.Page
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPassword.Text.Trim();

            string conStr = WebConfigurationManager.ConnectionStrings["MaConnexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT Role FROM Utilisateurs WHERE NomUtilisateur=@user AND MotDePasse=@pass";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@user", user);
                cmd.Parameters.AddWithValue("@pass", pass);

                con.Open();
                var role = cmd.ExecuteScalar();

                if (role != null)
                {
                    Session["Role"] = role.ToString();
                    Response.Redirect("AjoutProduit.aspx");
                }
                else
                {
                    lblMessage.Text = "Identifiants invalides.";
                }
            }
        }
    }
}
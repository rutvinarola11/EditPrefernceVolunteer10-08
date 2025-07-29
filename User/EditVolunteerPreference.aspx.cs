using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace Authentication.User
{
	public partial class EditVolunteerPreference : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				if (Request.QueryString["eventid"] != null && Session["UserID"] != null)
				{
					int eventId = Convert.ToInt32(Request.QueryString["eventid"]);
					int userId = Convert.ToInt32(Session["UserID"]);
					LoadVolunteerRoles();
					LoadCurrentPreference(eventId, userId);
				}
				else
				{
					lblMessage.Text = "⚠️ Invalid request.";
					btnUpdate.Enabled = false;
				}
			}
		}

		private void LoadVolunteerRoles()
		{
			string connStr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

			using (SqlConnection conn = new SqlConnection(connStr))
			{
				string query = "SELECT CategoryName FROM VolunteerCategories";
				SqlCommand cmd = new SqlCommand(query, conn);
				conn.Open();
				SqlDataReader reader = cmd.ExecuteReader();
				ddlRoles.DataSource = reader;
				ddlRoles.DataTextField = "CategoryName";
				ddlRoles.DataValueField = "CategoryName";
				ddlRoles.DataBind();
				conn.Close();
			}
		}

		private void LoadCurrentPreference(int eventId, int userId)
		{
			string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				string query = @"SELECT RoleTitle FROM VolunteerApplications 
                                 WHERE EventID = @EventID AND UserID = @UserID";
				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@EventID", eventId);
				cmd.Parameters.AddWithValue("@UserID", userId);
				conn.Open();
				object result = cmd.ExecuteScalar();
				conn.Close();

				if (result != null)
				{
					string currentRole = result.ToString();
					ddlRoles.SelectedValue = currentRole;
				}
			}
		}

		protected void btnUpdate_Click(object sender, EventArgs e)
		{
			if (Request.QueryString["eventid"] != null && Session["UserID"] != null)
			{
				int eventId = Convert.ToInt32(Request.QueryString["eventid"]);
				int userId = Convert.ToInt32(Session["UserID"]);
				string newRole = ddlRoles.SelectedValue;

				string connStr = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;
				using (SqlConnection conn = new SqlConnection(connStr))
				{
					string query = @"UPDATE VolunteerApplications 
                                     SET RoleTitle = @RoleTitle 
                                     WHERE EventID = @EventID AND UserID = @UserID";
					SqlCommand cmd = new SqlCommand(query, conn);
					cmd.Parameters.AddWithValue("@RoleTitle", newRole);
					cmd.Parameters.AddWithValue("@EventID", eventId);
					cmd.Parameters.AddWithValue("@UserID", userId);

					conn.Open();
					int rowsAffected = cmd.ExecuteNonQuery();
					conn.Close();

					if (rowsAffected > 0)
					{
						lblMessage.CssClass = "text-success fw-bold";
						lblMessage.Text = "✅ Role preference updated successfully!";
					}
					else
					{
						lblMessage.CssClass = "text-danger fw-bold";
						lblMessage.Text = "❌ Failed to update preference.";
					}
				}
			}
		}
	}
}

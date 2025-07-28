using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Authentication.User
{
	public partial class MyOrganizedEvent : System.Web.UI.Page
	{
		string connStr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

		protected void Page_Load(object sender, EventArgs e)
		{
			if (Session["UserID"] == null)
			{
				Response.Redirect("~/Login.aspx");
				return;
			}

			if (!IsPostBack)
			{
				LoadEvents();
			}
		}

		private void LoadEvents()
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				SqlCommand cmd = new SqlCommand("SELECT * FROM Events WHERE OrganizerID = @OrganizerID", conn);
				cmd.Parameters.AddWithValue("@OrganizerID", Session["UserID"]);
				conn.Open();
				SqlDataReader reader = cmd.ExecuteReader();
				DataTable dt = new DataTable();
				dt.Load(reader);

				if (dt.Rows.Count > 0)
				{
					rptOrganizedEvents.DataSource = dt;
					rptOrganizedEvents.DataBind();
					lblNoEvents.Visible = false;
				}
				else
				{
					lblNoEvents.Visible = true;
				}
			}
		}

		protected void rptOrganizedEvents_ItemCommand(object source, RepeaterCommandEventArgs e)
		{
			if (e.CommandName == "ShowCategoryForm")
			{
				Panel pnl = (Panel)e.Item.FindControl("pnlCategoryForm");
				if (pnl != null)
					pnl.Visible = true;
			}

			else if (e.CommandName == "SaveCategory")
			{
				string categoryName = ((TextBox)e.Item.FindControl("txtCategoryName")).Text.Trim();
				string requiredCountText = ((TextBox)e.Item.FindControl("txtRequiredCount")).Text.Trim();

				if (int.TryParse(requiredCountText, out int requiredCount))
				{
					int eventId = Convert.ToInt32(e.CommandArgument);

					using (SqlConnection conn = new SqlConnection(connStr))
					{
						SqlCommand cmd = new SqlCommand("INSERT INTO VolunteerCategories (EventID, CategoryName, RequiredVolunteers) VALUES (@EventID, @CategoryName, @RequiredVolunteers)", conn);
						cmd.Parameters.AddWithValue("@EventID", eventId);
						cmd.Parameters.AddWithValue("@CategoryName", categoryName);
						cmd.Parameters.AddWithValue("@RequiredVolunteers", requiredCount);
						conn.Open();
						cmd.ExecuteNonQuery();
					}

					LoadEvents();
				}
				else
				{
					// Optional: show error message for invalid input
				}
			}
		}
	}
}

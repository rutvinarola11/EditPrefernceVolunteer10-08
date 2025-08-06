using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Authentication.User
{
	public partial class EditVolunteerPreference : Page
	{
		protected int EventID;
		protected int VolunteerID;

		protected void Page_Load(object sender, EventArgs e)
		{
			if (Session["UserID"] == null)
			{
				Response.Redirect("~/Login.aspx");
				return;
			}

			if (!int.TryParse(Request.QueryString["eventid"], out EventID))
			{
				lblMessage.Text = "Invalid Event ID.";
				return;
			}

			VolunteerID = Convert.ToInt32(Session["UserID"]);

			if (!IsPostBack)
			{
				LoadEventTitle();
				LoadRoles();
			}
		}

		private void LoadEventTitle()
		{
			string constr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
			string query = "SELECT Title FROM Events WHERE EventID = @EventID";

			using (SqlConnection con = new SqlConnection(constr))
			{
				SqlCommand cmd = new SqlCommand(query, con);
				cmd.Parameters.AddWithValue("@EventID", EventID);
				con.Open();

				object title = cmd.ExecuteScalar();
				if (title != null)
				{
					lblEventTitle.Text = title.ToString();
					pnlEdit.Visible = true;
				}
				else
				{
					lblMessage.Text = "Event not found.";
					pnlEdit.Visible = false;
				}
			}
		}

		private void LoadRoles()
		{
			ddlRoles.Items.Clear();
			string constr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

			// Load all available categories
			using (SqlConnection con = new SqlConnection(constr))
			{
				string query = "SELECT CategoryID, CategoryName, RequiredVolunteers, AllocatedVolunteers FROM VolunteerCategories WHERE EventID = @EventID";
				SqlCommand cmd = new SqlCommand(query, con);
				cmd.Parameters.AddWithValue("@EventID", EventID);
				con.Open();

				SqlDataReader dr = cmd.ExecuteReader();
				while (dr.Read())
				{
					int required = Convert.ToInt32(dr["RequiredVolunteers"]);
					int allocated = Convert.ToInt32(dr["AllocatedVolunteers"]);
					bool isAvailable = allocated < required;

					ListItem item = new ListItem();
					item.Text = dr["CategoryName"].ToString() + " (" + (required - allocated) + " slots left)";
					item.Value = dr["CategoryID"].ToString();
					item.Enabled = isAvailable;

					ddlRoles.Items.Add(item);
				}
				dr.Close();
			}

			// Preselect current role
			using (SqlConnection con = new SqlConnection(constr))
			{
				string query = "SELECT CategoryID FROM VolunteerDuties WHERE EventID = @EventID AND VolunteerID = @VolunteerID";
				SqlCommand cmd = new SqlCommand(query, con);
				cmd.Parameters.AddWithValue("@EventID", EventID);
				cmd.Parameters.AddWithValue("@VolunteerID", VolunteerID);
				con.Open();

				object roleId = cmd.ExecuteScalar();
				if (roleId != null)
				{
					ListItem item = ddlRoles.Items.FindByValue(roleId.ToString());
					if (item != null)
					{
						item.Selected = true;
					}
				}
			}
		}

		protected void btnSave_Click(object sender, EventArgs e)
		{
			if (ddlRoles.SelectedItem == null || ddlRoles.SelectedValue == "")
			{
				lblMessage.Text = "Please select a role.";
				return;
			}

			int categoryId = Convert.ToInt32(ddlRoles.SelectedValue);
			string constr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

			using (SqlConnection con = new SqlConnection(constr))
			{
				string query = @"
                    IF EXISTS (SELECT * FROM VolunteerDuties WHERE EventID = @EventID AND VolunteerID = @VolunteerID)
                    BEGIN
                        UPDATE VolunteerDuties SET CategoryID = @CategoryID WHERE EventID = @EventID AND VolunteerID = @VolunteerID
                    END
                    ELSE
                    BEGIN
                        INSERT INTO VolunteerDuties (EventID, VolunteerID, CategoryID) VALUES (@EventID, @VolunteerID, @CategoryID)
                    END";

				SqlCommand cmd = new SqlCommand(query, con);
				cmd.Parameters.AddWithValue("@EventID", EventID);
				cmd.Parameters.AddWithValue("@VolunteerID", VolunteerID);
				cmd.Parameters.AddWithValue("@CategoryID", categoryId);
				con.Open();
				cmd.ExecuteNonQuery();
			}

			lblMessage.Text = "Role preference saved successfully!";
		}
	}
}

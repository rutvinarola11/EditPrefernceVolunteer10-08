using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Authentication.User
{
	public partial class ViewVolunteers : System.Web.UI.Page
	{
		string connectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
		int eventId;

		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				if (Request.QueryString["eventid"] != null)
				{
					eventId = Convert.ToInt32(Request.QueryString["eventid"]);
					LoadEventTitle();
					LoadVolunteerData();
				}
				else
				{
					lblNoVolunteers.Text = "Invalid Event ID.";
					lblNoVolunteers.Visible = true;
				}
			}
		}

		private void LoadEventTitle()
		{
			using (SqlConnection con = new SqlConnection(connectionString))
			{
				con.Open();
				SqlCommand cmd = new SqlCommand("SELECT Title FROM Events WHERE EventID = @EventID", con);
				cmd.Parameters.AddWithValue("@EventID", eventId);
				object title = cmd.ExecuteScalar();
				lblEventTitle.Text = title != null ? $"Event: {title.ToString()}" : "Event not found";
			}
		}

		private void LoadVolunteerData()
		{
			DataTable dtCategories = new DataTable();
			using (SqlConnection con = new SqlConnection(connectionString))
			{
				con.Open();

				SqlCommand cmd = new SqlCommand(@"
                    SELECT vc.CategoryID, vc.CategoryName, vc.RequiredVolunteers, vc.AllocatedVolunteers
                    FROM VolunteerCategories vc
                    WHERE vc.EventID = @EventID", con);
				cmd.Parameters.AddWithValue("@EventID", eventId);
				SqlDataAdapter da = new SqlDataAdapter(cmd);
				da.Fill(dtCategories);

				if (dtCategories.Rows.Count == 0)
				{
					lblNoVolunteers.Visible = true;
					return;
				}

				rptCategories.DataSource = dtCategories;
				rptCategories.DataBind();
			}
		}

		protected void rptCategories_ItemDataBound(object sender, RepeaterItemEventArgs e)
		{
			if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
			{
				DataRowView drv = (DataRowView)e.Item.DataItem;
				int categoryId = Convert.ToInt32(drv["CategoryID"]);

				Repeater rptVolunteers = (Repeater)e.Item.FindControl("rptVolunteers");

				using (SqlConnection con = new SqlConnection(connectionString))
				{
					con.Open();
					SqlCommand cmd = new SqlCommand(@"
                        SELECT 
                            va.ApplicationID,
                            u.FullName,
                            u.Email,
                            va.Status
                        FROM VolunteerApplications va
                        INNER JOIN Users u ON va.UserID = u.UserID
                        WHERE va.EventID = @EventID AND va.CategoryID = @CategoryID", con);

					cmd.Parameters.AddWithValue("@EventID", eventId);
					cmd.Parameters.AddWithValue("@CategoryID", categoryId);
					SqlDataAdapter da = new SqlDataAdapter(cmd);
					DataTable dtVolunteers = new DataTable();
					da.Fill(dtVolunteers);

					rptVolunteers.DataSource = dtVolunteers;
					rptVolunteers.DataBind();
				}
			}
		}

		protected void rptVolunteers_ItemCommand(object source, RepeaterCommandEventArgs e)
		{
			int applicationId = Convert.ToInt32(e.CommandArgument);

			using (SqlConnection con = new SqlConnection(connectionString))
			{
				con.Open();

				// Get category info
				SqlCommand getCategory = new SqlCommand(@"
                    SELECT CategoryID, EventID, Status 
                    FROM VolunteerApplications 
                    WHERE ApplicationID = @AppID", con);
				getCategory.Parameters.AddWithValue("@AppID", applicationId);

				SqlDataReader reader = getCategory.ExecuteReader();
				if (!reader.Read())
					return;

				int categoryId = Convert.ToInt32(reader["CategoryID"]);
				string status = reader["Status"].ToString();
				reader.Close();

				// Get current allocated & required
				SqlCommand getSlotStatus = new SqlCommand(@"
                    SELECT RequiredVolunteers, AllocatedVolunteers 
                    FROM VolunteerCategories 
                    WHERE CategoryID = @CategoryID", con);
				getSlotStatus.Parameters.AddWithValue("@CategoryID", categoryId);

				SqlDataReader slotReader = getSlotStatus.ExecuteReader();
				if (!slotReader.Read())
					return;

				int required = Convert.ToInt32(slotReader["RequiredVolunteers"]);
				int allocated = Convert.ToInt32(slotReader["AllocatedVolunteers"]);
				slotReader.Close();

				if (e.CommandName == "Approve")
				{
					if (allocated >= required)
					{
						lblMessage.Text = "⚠️ Category is full. Cannot approve more volunteers.";
						lblMessage.CssClass = "error-message";
						lblMessage.Visible = true;
						return;
					}

					SqlCommand approveCmd = new SqlCommand(@"
                        UPDATE VolunteerApplications 
                        SET Status = 'Approved' 
                        WHERE ApplicationID = @AppID", con);
					approveCmd.Parameters.AddWithValue("@AppID", applicationId);
					approveCmd.ExecuteNonQuery();

					SqlCommand updateAllocation = new SqlCommand(@"
                        UPDATE VolunteerCategories 
                        SET AllocatedVolunteers = AllocatedVolunteers + 1 
                        WHERE CategoryID = @CategoryID", con);
					updateAllocation.Parameters.AddWithValue("@CategoryID", categoryId);
					updateAllocation.ExecuteNonQuery();

					lblMessage.Text = "✅ Volunteer approved successfully.";
					lblMessage.CssClass = "success-message";
					lblMessage.Visible = true;
				}
				else if (e.CommandName == "Reject")
				{
					SqlCommand rejectCmd = new SqlCommand(@"
                        UPDATE VolunteerApplications 
                        SET Status = 'Rejected' 
                        WHERE ApplicationID = @AppID", con);
					rejectCmd.Parameters.AddWithValue("@AppID", applicationId);
					rejectCmd.ExecuteNonQuery();

					lblMessage.Text = "Volunteer rejected.";
					lblMessage.CssClass = "error-message";
					lblMessage.Visible = true;
				}

				LoadVolunteerData(); // Refresh UI
			}
		}
	}
}

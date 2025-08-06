using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI;

namespace Authentication.User
{
	public partial class BrowseEvents : System.Web.UI.Page
	{
		private string connStr => ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
		private int UserId => Convert.ToInt32(Session["UserID"]);
		private string UserRole => Session["Role"]?.ToString();

		protected void Page_Load(object sender, EventArgs e)
		{
			if (Session["UserID"] == null || string.IsNullOrEmpty(UserRole))
			{
				Response.Redirect("~/Login.aspx");
				return;
			}

			if (!IsPostBack)
			{
				ddlStatus.SelectedValue = "All";
				PopulateCategoryDropdown();
				LoadEvents();
			}
		}

		private void PopulateCategoryDropdown()
		{
			using (SqlConnection con = new SqlConnection(connStr))
			{
				SqlCommand cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM EventCategories", con);
				con.Open();
				ddlCategory.DataSource = cmd.ExecuteReader();
				ddlCategory.DataTextField = "CategoryName";
				ddlCategory.DataValueField = "CategoryID";
				ddlCategory.DataBind();
				ddlCategory.Items.Insert(0, new ListItem("All", "All"));
			}
		}

		protected void Filter_Changed(object sender, EventArgs e) => LoadEvents();

		protected void btnClear_Click(object sender, EventArgs e)
		{
			ddlCategory.SelectedValue = "All";
			ddlStatus.SelectedValue = "All";
			txtLocation.Text = string.Empty;
			LoadEvents();
		}

		private void LoadEvents()
		{
			using (SqlConnection con = new SqlConnection(connStr))
			{
				con.Open();

				string baseFilter = @"((@Role = 'Organizer') OR (@Role = 'Volunteer' AND IsVolunteerOpen = 1) OR (@Role = 'Participant' AND IsParticipantOpen = 1))";
				string categoryFilter = ddlCategory.SelectedValue != "All" ? " AND CategoryID = @CategoryID" : "";
				string locationFilter = !string.IsNullOrWhiteSpace(txtLocation.Text) ? " AND Location LIKE @Location" : "";

				// Ongoing Events (future or today)
				string queryOngoing = $@"
            SELECT * FROM Events 
            WHERE Date >= CAST(GETDATE() AS DATE)
            AND {baseFilter}
            {categoryFilter}
            {locationFilter}
            ORDER BY Date ASC";

				SqlCommand cmdOngoing = new SqlCommand(queryOngoing, con);
				cmdOngoing.Parameters.AddWithValue("@Role", UserRole);
				if (categoryFilter != "") cmdOngoing.Parameters.AddWithValue("@CategoryID", ddlCategory.SelectedValue);
				if (locationFilter != "") cmdOngoing.Parameters.AddWithValue("@Location", "%" + txtLocation.Text.Trim() + "%");

				DataTable dtOngoing = new DataTable();
				new SqlDataAdapter(cmdOngoing).Fill(dtOngoing);
				rptOngoingEvents.DataSource = dtOngoing;
				rptOngoingEvents.DataBind();
				pnlOngoing.Visible = dtOngoing.Rows.Count > 0;

				// Completed Events (from current month only)
				string queryCompleted = $@"
            SELECT * FROM Events 
            WHERE Date < CAST(GETDATE() AS DATE)
            AND MONTH(Date) = MONTH(GETDATE()) 
            AND YEAR(Date) = YEAR(GETDATE())
            AND {baseFilter}
            {categoryFilter}
            {locationFilter}
            ORDER BY Date DESC";

				SqlCommand cmdCompleted = new SqlCommand(queryCompleted, con);
				cmdCompleted.Parameters.AddWithValue("@Role", UserRole);
				if (categoryFilter != "") cmdCompleted.Parameters.AddWithValue("@CategoryID", ddlCategory.SelectedValue);
				if (locationFilter != "") cmdCompleted.Parameters.AddWithValue("@Location", "%" + txtLocation.Text.Trim() + "%");

				DataTable dtCompleted = new DataTable();
				new SqlDataAdapter(cmdCompleted).Fill(dtCompleted);
				rptCompletedEvents.DataSource = dtCompleted;
				rptCompletedEvents.DataBind();
				pnlCompleted.Visible = dtCompleted.Rows.Count > 0;

				// Show message if no events at all
				lblNoEvents.Visible = !pnlOngoing.Visible && !pnlCompleted.Visible;
			}
		}

		protected void rptEvents_ItemCommand(object source, RepeaterCommandEventArgs e)
		{
			int eventId = Convert.ToInt32(e.CommandArgument);

			switch (e.CommandName)
			{
				case "Register":
					Response.Redirect($"ApplyVolunteer.aspx?eventid={eventId}");
					break;
				case "Apply":
					Response.Redirect($"ApplyParticipant.aspx?eventid={eventId}");
					break;
				case "ViewDetails":
					Response.Redirect($"EventDetails.aspx?eventid={eventId}");
					break;
				case "Bookmark":
					using (SqlConnection conn = new SqlConnection(connStr))
					{
						conn.Open();
						SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM BookmarkedEvents WHERE UserID=@UserID AND EventID=@EventID", conn);
						checkCmd.Parameters.AddWithValue("@UserID", UserId);
						checkCmd.Parameters.AddWithValue("@EventID", eventId);

						int count = (int)checkCmd.ExecuteScalar();
						if (count == 0)
						{
							SqlCommand insertCmd = new SqlCommand("INSERT INTO BookmarkedEvents (UserID, EventID) VALUES (@UserID, @EventID)", conn);
							insertCmd.Parameters.AddWithValue("@UserID", UserId);
							insertCmd.Parameters.AddWithValue("@EventID", eventId);
							insertCmd.ExecuteNonQuery();
							ScriptManager.RegisterStartupScript(this, GetType(), "bookmarkSuccess", "alert('Event bookmarked successfully.');", true);
						}
						else
						{
							ScriptManager.RegisterStartupScript(this, GetType(), "alreadyBookmarked", "alert('Event already bookmarked.');", true);
						}
					}
					break;
			}
		}
	}
}
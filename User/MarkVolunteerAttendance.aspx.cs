using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Authentication.User
{
	public partial class MarkVolunteerAttendance : System.Web.UI.Page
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
				string query = @"
SELECT DISTINCT e.EventID, e.Title
FROM Events e
JOIN VolunteerApplications va ON e.EventID = va.EventID
WHERE e.OrganizerID = @OrganizerID AND va.Status = 'Approved'";

				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@OrganizerID", Session["UserID"]);
				conn.Open();

				ddlEvents.DataSource = cmd.ExecuteReader();
				ddlEvents.DataTextField = "Title";
				ddlEvents.DataValueField = "EventID";
				ddlEvents.DataBind();
				ddlEvents.Items.Insert(0, new ListItem("-- Select Event --", ""));
			}
		}


		protected void ddlEvents_SelectedIndexChanged(object sender, EventArgs e)
		{
			gvVolunteers.DataSource = null;
			gvVolunteers.DataBind();
			gvMarkedVolunteers.DataSource = null;
			gvMarkedVolunteers.DataBind();
			lblMessage.Text = "";
		}

		protected void btnVerify_Click(object sender, EventArgs e)
		{
			if (ddlEvents.SelectedIndex == 0)
			{
				lblMessage.Text = "⚠️ Please select an event.";
				return;
			}

			int eventId = int.Parse(ddlEvents.SelectedValue);
			string enteredCode = txtCode.Text.Trim();

			if (!IsCodeValid(eventId, enteredCode))
			{
				lblMessage.Text = "❌ Invalid attendance code.";
				return;
			}

			LoadVolunteers(eventId);
			LoadMarkedVolunteers(eventId);
		}

		private bool IsCodeValid(int eventId, string code)
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				string query = "SELECT COUNT(*) FROM VolunteerApplications WHERE EventID = @EventID AND AttendanceCode = @Code";
				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@EventID", eventId);
				cmd.Parameters.AddWithValue("@Code", code);
				conn.Open();
				return (int)cmd.ExecuteScalar() > 0;
			}
		}

		private void LoadVolunteers(int eventId)
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				string query = @"
SELECT u.UserID AS VolunteerID, u.FullName, u.Email
FROM VolunteerApplications va
JOIN Users u ON va.UserID = u.UserID
WHERE va.EventID = @EventID AND va.Status = 'Approved'
      AND NOT EXISTS (
          SELECT 1 FROM VolunteerAttendance a
          WHERE a.VolunteerID = u.UserID AND a.EventID = va.EventID
      )";

				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@EventID", eventId);
				conn.Open();
				SqlDataReader reader = cmd.ExecuteReader();
				DataTable dt = new DataTable();
				dt.Load(reader);

				if (dt.Rows.Count == 0)
				{
					lblMessage.Text = "❌ No eligible volunteers found for this event.";
					gvVolunteers.Visible = false;
				}
				else
				{
					lblMessage.Text = "";
					gvVolunteers.Visible = true;
					gvVolunteers.DataSource = dt;
					gvVolunteers.DataBind();
				}
			}
		}

		private void LoadMarkedVolunteers(int eventId)
		{
			using (SqlConnection conn = new SqlConnection(connStr))
			{
				string query = @"
SELECT u.FullName, u.Email, a.MarkedAt
FROM VolunteerAttendance a
JOIN Users u ON a.VolunteerID = u.UserID
WHERE a.EventID = @EventID";

				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@EventID", eventId);
				conn.Open();
				SqlDataReader reader = cmd.ExecuteReader();
				DataTable dt = new DataTable();
				dt.Load(reader);

				gvMarkedVolunteers.DataSource = dt;
				gvMarkedVolunteers.DataBind();
			}
		}

		protected void gvVolunteers_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			if (e.CommandName == "Mark")
			{
				int eventId = int.Parse(ddlEvents.SelectedValue);
				int volunteerId = int.Parse(e.CommandArgument.ToString());

				using (SqlConnection conn = new SqlConnection(connStr))
				{
					conn.Open();

					// Insert attendance
					SqlCommand insertCmd = new SqlCommand("INSERT INTO VolunteerAttendance (EventID, VolunteerID, MarkedAt) VALUES (@EventID, @VolunteerID, @MarkedAt)", conn);
					insertCmd.Parameters.AddWithValue("@EventID", eventId);
					insertCmd.Parameters.AddWithValue("@VolunteerID", volunteerId);
					insertCmd.Parameters.AddWithValue("@MarkedAt", DateTime.Now);
					insertCmd.ExecuteNonQuery();

					// Update IsCompleted in Duties
					SqlCommand updateCmd = new SqlCommand("UPDATE VolunteerDuties SET IsCompleted = 1 WHERE EventID = @EventID AND VolunteerID = @VolunteerID", conn);
					updateCmd.Parameters.AddWithValue("@EventID", eventId);
					updateCmd.Parameters.AddWithValue("@VolunteerID", volunteerId);
					updateCmd.ExecuteNonQuery();
				}

				LoadVolunteers(eventId);
				LoadMarkedVolunteers(eventId);
			}
		}
	}
}
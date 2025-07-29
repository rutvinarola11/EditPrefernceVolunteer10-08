using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Authentication.User
{
	public partial class MyVolunteerEvents : System.Web.UI.Page
	{
		private readonly string connectionString = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				if (Session["UserID"] == null)
				{
					Response.Redirect("~/Login.aspx");
					return;
				}

				LoadVolunteerEvents();
			}
		}

		private void LoadVolunteerEvents()
		{
			string userId = Session["UserID"].ToString();

			using (SqlConnection conn = new SqlConnection(connectionString))
			{
				string query = @"
                    SELECT 
                        e.EventID,
                        e.Title,
                        e.Date,
                        e.Location,
                        va.Status,
                        va.UserID AS VolunteerID,
                        vc.CategoryName,
                        vd.IsCompleted
                    FROM VolunteerApplications va
                    INNER JOIN Events e ON va.EventID = e.EventID
                    LEFT JOIN VolunteerDuties vd ON va.EventID = vd.EventID AND va.UserID = vd.VolunteerID
                    LEFT JOIN VolunteerCategories vc ON va.CategoryID = vc.CategoryID
                    WHERE va.UserID = @UserID";

				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@UserID", userId);

					DataTable dt = new DataTable();
					using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
					{
						adapter.Fill(dt);
					}

					rptMyEvents.DataSource = dt;
					rptMyEvents.DataBind();
					lblNoEvents.Visible = (dt.Rows.Count == 0);
				}
			}
		}

		protected void rptMyEvents_ItemCommand(object source, RepeaterCommandEventArgs e)
		{
			switch (e.CommandName)
			{
				case "DownloadCertificate":
					HandleCertificateDownload(e.CommandArgument.ToString());
					break;

				case "GiveFeedback":
					HandleFeedbackRedirect(e.CommandArgument.ToString());
					break;
			}
		}

		private void HandleCertificateDownload(string argument)
		{
			string[] args = argument.Split('|');
			if (args.Length == 2 &&
				int.TryParse(args[0], out int volunteerId) &&
				int.TryParse(args[1], out int eventId))
			{
				Response.Redirect($"~/User/Certificate.aspx?volunteerId={volunteerId}&eventId={eventId}");
			}
		}

		private void HandleFeedbackRedirect(string argument)
		{
			if (int.TryParse(argument, out int eventId))
			{
				Response.Redirect($"~/User/Feedback.aspx?eventId={eventId}");
			}
		}

		// Optional: if you ever bind certificate visibility dynamically in code-behind
		protected bool GetCertificateVisibility(object dataItem)
		{
			var row = dataItem as DataRowView;
			if (row == null) return false;

			bool isCompleted = row["IsCompleted"] != DBNull.Value && Convert.ToBoolean(row["IsCompleted"]);
			DateTime eventDate = row["Date"] != DBNull.Value ? Convert.ToDateTime(row["Date"]) : DateTime.MaxValue;

			return isCompleted && eventDate <= DateTime.Today;
		}
	}
}

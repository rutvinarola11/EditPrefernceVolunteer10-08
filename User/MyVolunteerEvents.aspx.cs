using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace Authentication.User
{
	public partial class MyVolunteerEvents : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				if (Session["UserID"] != null)
				{
					LoadVolunteerEvents();
				}
				else
				{
					Response.Redirect("~/Login.aspx");
				}
			}
		}

		private void LoadVolunteerEvents()
		{
			string userId = Session["UserID"].ToString();
			string constr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

			using (SqlConnection conn = new SqlConnection(constr))
			{
				string query = @"
                    SELECT 
                        e.EventID,
                        e.Title,
                        e.Date,
                        e.Location,
                        va.Status,
                        vd.IsCompleted
                    FROM VolunteerApplications va
                    INNER JOIN Events e ON va.EventID = e.EventID
                    LEFT JOIN VolunteerDuties vd ON va.EventID = vd.EventID AND va.UserID = vd.VolunteerID
                    WHERE va.UserID = @UserID";

				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@UserID", userId);
					conn.Open();

					SqlDataAdapter da = new SqlDataAdapter(cmd);
					DataTable dt = new DataTable();
					da.Fill(dt);

					if (dt.Rows.Count > 0)
					{
						rptMyEvents.DataSource = dt;
						rptMyEvents.DataBind();
						lblNoEvents.Visible = false;
					}
					else
					{
						rptMyEvents.DataSource = null;
						rptMyEvents.DataBind();
						lblNoEvents.Visible = true;
					}
				}
			}
		}

		protected void rptMyEvents_ItemCommand(object source, RepeaterCommandEventArgs e)
		{
			if (e.CommandName == "DownloadCertificate")
			{
				int eventId = Convert.ToInt32(e.CommandArgument);
				Response.Redirect($"DownloadCertificate.aspx?eventid={eventId}");
			}

			if (e.CommandName == "CancelRegistration")
			{
				int eventId = Convert.ToInt32(e.CommandArgument);
				string userId = Session["UserID"].ToString();

				string constr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

				using (SqlConnection conn = new SqlConnection(constr))
				{
					string deleteQuery = "DELETE FROM VolunteerApplications WHERE EventID = @EventID AND UserID = @UserID";
					using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
					{
						cmd.Parameters.AddWithValue("@EventID", eventId);
						cmd.Parameters.AddWithValue("@UserID", userId);
						conn.Open();
						cmd.ExecuteNonQuery();
					}
				}

				// Reload the updated event list
				LoadVolunteerEvents();
			}
		}
	}
}

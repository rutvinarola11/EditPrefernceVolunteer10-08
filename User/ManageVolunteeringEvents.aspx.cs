using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Authentication.User
{
	public partial class ManageVolunteeringEvents : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
			{
				LoadVolunteeringEvents();
			}
		}

		private void LoadVolunteeringEvents()
		{
			if (Session["UserID"] == null)
			{
				Response.Redirect("~/Login.aspx");
				return;
			}

			int userId = Convert.ToInt32(Session["UserID"]);

			string connStr = ConfigurationManager.ConnectionStrings["constr"]?.ConnectionString;

			if (string.IsNullOrWhiteSpace(connStr))
			{
				throw new Exception("Connection string 'constr' is not defined in Web.config.");
			}

			using (SqlConnection conn = new SqlConnection(connStr))
			{
				string query = @"
					SELECT 
						E.EventID, 
						E.Title, 
						E.Date,
						E.Location, 
						VC.CategoryName AS RoleTitle,
						DATEDIFF(DAY, CAST(GETDATE() AS DATE), E.Date) AS DaysRemaining
					FROM VolunteerApplications VA
					INNER JOIN Events E ON VA.EventID = E.EventID
					INNER JOIN VolunteerCategories VC ON VC.EventID = VA.EventID AND VC.CategoryID = VA.CategoryID
					WHERE 
						VA.UserID = @UserID 
						AND VA.Status = 'Approved'
						AND E.Date >= CAST(GETDATE() AS DATE)
					ORDER BY E.Date ASC";

				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@UserID", userId);

					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
					{
						DataTable dt = new DataTable();
						da.Fill(dt);

						rptVolunteeringEvents.DataSource = dt;
						rptVolunteeringEvents.DataBind();

						litNoEvents.Visible = dt.Rows.Count == 0;

						foreach (DataRow row in dt.Rows)
						{
							if (Convert.ToInt32(row["DaysRemaining"]) == 0)
							{
								litModalScript.Text = @"<script>
									var myModal = new bootstrap.Modal(document.getElementById('eventDayModal'));
									window.onload = function() { myModal.show(); };
								</script>";
								break;
							}
						}
					}
				}
			}
		}

		protected void CancelRegistration_Command(object sender, System.Web.UI.WebControls.CommandEventArgs e)
		{
			if (Session["UserID"] == null)
			{
				Response.Redirect("~/Login.aspx");
				return;
			}

			int userId = Convert.ToInt32(Session["UserID"]);
			int eventId = Convert.ToInt32(e.CommandArgument);

			string connStr = ConfigurationManager.ConnectionStrings["constr"]?.ConnectionString;

			if (string.IsNullOrWhiteSpace(connStr))
			{
				throw new Exception("Connection string 'constr' is not defined in Web.config.");
			}

			using (SqlConnection conn = new SqlConnection(connStr))
			{
				string query = @"UPDATE VolunteerApplications 
								 SET Status = 'Cancelled' 
								 WHERE UserID = @UserID AND EventID = @EventID";

				using (SqlCommand cmd = new SqlCommand(query, conn))
				{
					cmd.Parameters.AddWithValue("@UserID", userId);
					cmd.Parameters.AddWithValue("@EventID", eventId);

					conn.Open();
					cmd.ExecuteNonQuery();
					conn.Close();
				}
			}

			LoadVolunteeringEvents();
		}
	}
}

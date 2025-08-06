using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace Authentication.User
{
	public partial class ViewVolunteersApplication : Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			if (!IsPostBack)
				LoadApprovedVolunteers();
		}

		private void LoadApprovedVolunteers()
		{
			// Make sure this session is set at login
			if (Session["UserID"] == null)
			{
				Response.Redirect("~/Login.aspx");
				return;
			}

			int organizerId = Convert.ToInt32(Session["UserID"]);
			string conStr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;

			string query = @"
                SELECT 
                    E.EventID,
                    E.Title AS EventTitle,
                    E.Location,
                    E.Date,
                    U.FullName,
                    U.Email,
                    VP.Mobile,
                    VD.RoleTitle,
                    VA.Status
                FROM 
                    Events E
                INNER JOIN 
                    VolunteerApplications VA ON E.EventID = VA.EventID
                INNER JOIN 
                    Users U ON VA.UserID = U.UserID
                LEFT JOIN 
                    VolunteerProfiles VP ON VP.VolunteerID = U.UserID
                LEFT JOIN 
                    VolunteerDuties VD ON VD.EventID = E.EventID AND VD.VolunteerID = U.UserID
                WHERE 
                    VA.Status = 'Approved'
                    AND E.OrganizerID = @OrganizerID
                ORDER BY 
                    E.Date DESC, E.Title;";

			Dictionary<int, EventData> eventMap = new Dictionary<int, EventData>();

			using (SqlConnection con = new SqlConnection(conStr))
			using (SqlCommand cmd = new SqlCommand(query, con))
			{
				cmd.Parameters.AddWithValue("@OrganizerID", organizerId);
				con.Open();
				SqlDataReader dr = cmd.ExecuteReader();
				while (dr.Read())
				{
					int eventId = Convert.ToInt32(dr["EventID"]);
					if (!eventMap.ContainsKey(eventId))
					{
						eventMap[eventId] = new EventData
						{
							EventID = eventId,
							Title = dr["EventTitle"].ToString(),
							Location = dr["Location"].ToString(),
							Date = Convert.ToDateTime(dr["Date"]),
							Volunteers = new List<Volunteer>()
						};
					}

					eventMap[eventId].Volunteers.Add(new Volunteer
					{
						FullName = dr["FullName"].ToString(),
						Email = dr["Email"].ToString(),
						Phone = dr["Mobile"].ToString(),
						Role = dr["RoleTitle"].ToString(),
						Status = dr["Status"].ToString()
					});
				}
			}

			rptEvents.DataSource = eventMap.Values;
			rptEvents.DataBind();
		}

		public class EventData
		{
			public int EventID { get; set; }
			public string Title { get; set; }
			public string Location { get; set; }
			public DateTime Date { get; set; }
			public List<Volunteer> Volunteers { get; set; }
		}

		public class Volunteer
		{
			public string FullName { get; set; }
			public string Email { get; set; }
			public string Phone { get; set; }
			public string Role { get; set; }
			public string Status { get; set; }
		}
	}
}

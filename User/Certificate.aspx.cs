using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace Authentication.User
{
	public partial class Certificate : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{
			
		}

		protected void btnDownload_Click(object sender, EventArgs e)
		{
			if (Request.QueryString["eventid"] == null || Session["UserID"] == null)
				{
					Response.Redirect("~/User/MyVolunteerEvents.aspx");
					return;
				}

				if (!int.TryParse(Request.QueryString["eventid"], out int eventId))
				{
					Response.Redirect("~/User/MyVolunteerEvents.aspx");
					return;
				}

				int userId = Convert.ToInt32(Session["UserID"]);
				GenerateCertificate(eventId, userId);


		}

		private void GenerateCertificate(int eventId, int userId)
		{
			string volunteerName = "", eventTitle = "", eventDate = "", location = "", role = "";
			bool isCompleted = false;

			string constr = ConfigurationManager.ConnectionStrings["constr"].ConnectionString;
			using (SqlConnection conn = new SqlConnection(constr))
			{
				string query = @"
                    SELECT 
                        u.FullName AS VolunteerName,
                        e.Title AS EventTitle,
                        FORMAT(e.Date, 'dd MMMM yyyy') AS EventDate,
                        e.Location,
                        vc.CategoryName AS Role,
                        ISNULL(vd.IsCompleted, 0) AS IsCompleted
                    FROM VolunteerApplications va
                    INNER JOIN Users u ON va.UserID = u.UserID
                    INNER JOIN Events e ON va.EventID = e.EventID
                    LEFT JOIN VolunteerDuties vd ON va.EventID = vd.EventID AND va.UserID = vd.VolunteerID
                    LEFT JOIN VolunteerCategories vc ON va.CategoryID = vc.CategoryID
                    WHERE va.EventID = @EventID AND va.UserID = @UserID";

				SqlCommand cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@EventID", eventId);
				cmd.Parameters.AddWithValue("@UserID", userId);

				conn.Open();
				SqlDataReader reader = cmd.ExecuteReader();
				if (reader.Read())
				{
					volunteerName = reader["VolunteerName"].ToString();
					eventTitle = reader["EventTitle"].ToString();
					eventDate = reader["EventDate"].ToString();
					location = reader["Location"].ToString();
					role = reader["Role"].ToString();
					isCompleted = Convert.ToBoolean(reader["IsCompleted"]);
				}
			}
			if (string.IsNullOrEmpty(volunteerName))
			{
				Response.Write("<script>alert('Volunteer record not found.'); window.location='MyVolunteerEvents.aspx';</script>");
				return;
			}

			if (!isCompleted)
			{
				Response.Write("<script>alert('⚠️ Certificate is only available after duty completion.'); window.location='MyVolunteerEvents.aspx';</script>");
				return;
			}

			// Generate PDF
			Document doc = new Document(PageSize.A4.Rotate(), 40, 40, 60, 60);
			using (MemoryStream ms = new MemoryStream())
			{
				PdfWriter.GetInstance(doc, ms);
				doc.Open();

				// Border
				Rectangle border = new Rectangle(doc.PageSize)
				{
					Left = doc.LeftMargin - 10,
					Right = doc.PageSize.Width - doc.RightMargin + 10,
					Top = doc.PageSize.Height - doc.TopMargin + 10,
					Bottom = doc.BottomMargin - 10,
					BorderWidth = 4,
					BorderColor = new BaseColor(41, 128, 185),
					Border = Rectangle.BOX
				};
				doc.Add(border);

				// Header
				Font headingFont = FontFactory.GetFont("Helvetica", 28, Font.BOLD, new BaseColor(41, 128, 185));
				Paragraph heading = new Paragraph("EventSphere", headingFont)
				{
					Alignment = Element.ALIGN_CENTER,
					SpacingAfter = 20f
				};
				doc.Add(heading);

				// Title
				Font titleFont = FontFactory.GetFont("Helvetica", 22, Font.BOLD);
				doc.Add(new Paragraph("Certificate of Volunteer Appreciation", titleFont)
				{
					Alignment = Element.ALIGN_CENTER,
					SpacingAfter = 10f
				});

				Font subtitleFont = FontFactory.GetFont("Helvetica", 14, Font.ITALIC, BaseColor.DARK_GRAY);
				doc.Add(new Paragraph("Presented with gratitude by EventSphere", subtitleFont)
				{
					Alignment = Element.ALIGN_CENTER,
					SpacingAfter = 25f
				});

				// Name
				Font nameFont = FontFactory.GetFont("Times-Bold", 24, Font.BOLD);
				doc.Add(new Paragraph("This certificate is awarded to", FontFactory.GetFont("Times-Roman", 16, Font.NORMAL))
				{
					Alignment = Element.ALIGN_CENTER
				});
				doc.Add(new Paragraph(volunteerName, nameFont)
				{
					Alignment = Element.ALIGN_CENTER,
					SpacingAfter = 20f
				});

				// Body text
				Font bodyFont = FontFactory.GetFont("Helvetica", 13, Font.NORMAL);
				string bodyText = $"For outstanding service and dedication in the event:\n\n" +
								  $"“{eventTitle}”\n\nheld on {eventDate} at {location}.\n\n" +
								  $"Role Undertaken: {role}\n\n" +
								  $"Your contribution is deeply valued and recognized.";
				doc.Add(new Paragraph(bodyText, bodyFont)
				{
					Alignment = Element.ALIGN_CENTER,
					SpacingBefore = 10f,
					SpacingAfter = 30f
				});

				// Footer
				PdfPTable footerTable = new PdfPTable(2)
				{
					WidthPercentage = 80,
					HorizontalAlignment = Element.ALIGN_CENTER
				};
				footerTable.SetWidths(new float[] { 1f, 1f });

				Font footerFont = FontFactory.GetFont("Helvetica", 12, Font.ITALIC, BaseColor.GRAY);
				footerTable.AddCell(new PdfPCell(new Phrase("_______________________\nOrganizer Signature", footerFont))
				{
					Border = Rectangle.NO_BORDER,
					HorizontalAlignment = Element.ALIGN_CENTER
				});
				footerTable.AddCell(new PdfPCell(new Phrase("Issued by EventSphere", footerFont))
				{
					Border = Rectangle.NO_BORDER,
					HorizontalAlignment = Element.ALIGN_CENTER
				});
				doc.Add(footerTable);

				doc.Close();
				Response.Clear();
				Response.ContentType = "application/pdf";
				Response.AddHeader("content-disposition", "attachment;filename=Volunteer_Certificate.pdf");
				Response.Cache.SetCacheability(HttpCacheability.NoCache);
				Response.BinaryWrite(ms.ToArray());
				Response.End();

			}
		}
	}
}

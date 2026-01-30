using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Task
{
	public partial class Task1 : System.Web.UI.Page
	{
		string cs = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

		protected void Page_Load(object sender, EventArgs e)
		{

		}

		protected void btnSubmit_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(txtName.Text))
			{
				using (SqlConnection con = new SqlConnection(cs))
				{
					con.Open();
					SqlCommand cmd = new SqlCommand("InsertCompanyMasterSP", con);
					cmd.CommandType = CommandType.StoredProcedure;
					cmd.Parameters.AddWithValue("@Name", txtName.Text);
					int companyId = Convert.ToInt32(cmd.ExecuteScalar());

					if (fuFiles.HasFiles)
					{
						for (int i = 0; i < fuFiles.PostedFiles.Count; i++)
						{
							var file = fuFiles.PostedFiles[i];

							string fname = Path.GetFileName(file.FileName);
							string folderPath = Server.MapPath("~/Uploads/");
							if (!Directory.Exists(folderPath))
							{
								Directory.CreateDirectory(folderPath);
							}
							string path = Path.Combine(folderPath, fname);
							file.SaveAs(path);


							SqlCommand cmdFile = new SqlCommand("InsertFileMasterSP", con);
							cmdFile.CommandType = CommandType.StoredProcedure;
							cmdFile.Parameters.AddWithValue("@FileName", fname);
							cmdFile.Parameters.AddWithValue("@CompanyId", companyId);
							cmdFile.ExecuteNonQuery();
						}

					}
					else
					{
						
						Response.Write("<script>alert('Please upload at least one file');</script>");

					}
					Response.Write("<script>alert('Name and Files Uploaded Successfully!');</script>");
					txtName.Text = "";
				}
			}

		}

		protected void btnViewPage_Click(object sender, EventArgs e)
		{
			Response.Redirect("CompanyViewPage.aspx");
		}
	}
}
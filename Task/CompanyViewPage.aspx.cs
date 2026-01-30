using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Task
{
    public partial class CompanyViewPage : System.Web.UI.Page
    {
		string cs = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

		protected void Page_Load(object sender, EventArgs e)
        {
			if (!IsPostBack)
			{
				LoadGrid();
			}
		}
		private void LoadGrid()
		{
			using (SqlConnection con = new SqlConnection(cs))
			{
				SqlDataAdapter da = new SqlDataAdapter("GetCompanyListSP", con);
				da.SelectCommand.CommandType = CommandType.StoredProcedure;
				DataTable dt = new DataTable();
				da.Fill(dt);
				GridView1.DataSource = dt;
				GridView1.DataBind();
			}
		}

		protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
		{
			int id = Convert.ToInt32(e.CommandArgument);

			if (e.CommandName == "show")
			{
				Response.Redirect("ShowFiles.aspx?cid=" + id);
			}

			if (e.CommandName == "approve")
			{
				UpdateStatus(id, true);
				LoadGrid();
			}
			if (e.CommandName == "Disapprove")
			{
				UpdateStatus(id, false);
				LoadGrid();
			}
		}

		public void UpdateStatus(int id, bool status)
		{
			using (SqlConnection con = new SqlConnection(cs))
			{
				SqlCommand cmd = new SqlCommand("UpdateCompanyStatusSP", con);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@Id", id);
				cmd.Parameters.AddWithValue("@Status", status);
				con.Open();
				cmd.ExecuteNonQuery();
			}
		}
	}
}
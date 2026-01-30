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
    public partial class ShowFiles : System.Web.UI.Page
    {
		string cs = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

		protected void Page_Load(object sender, EventArgs e)
        {
			if (!IsPostBack)
			{
				int id = Convert.ToInt32(Request.QueryString["cid"]);

				using (SqlConnection con = new SqlConnection(cs))
				{
					SqlDataAdapter da = new SqlDataAdapter("GetFilesByCompanySP", con);
					da.SelectCommand.CommandType = CommandType.StoredProcedure;
					da.SelectCommand.Parameters.AddWithValue("@CompanyId", id);

					DataTable dt = new DataTable();
					da.Fill(dt);
					GridView1.DataSource = dt;
					GridView1.DataBind();
				}
			}
		}
    }
}
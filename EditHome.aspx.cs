using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;

public partial class Edithome : System.Web.UI.Page
{
    SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=D:\6197\WebSite1\App_Data\foodDonationDB.mdf;Integrated Security=True");
    SqlCommand cmd;
    protected void Page_Load(object sender, EventArgs e)
    {
        // Here We check the sql connection was already open or not
        // if already run any previous connection once close then open new connection
        if (con.State == ConnectionState.Open)
            con.Close();
        con.Open();
        cmd = con.CreateCommand();
        cmd.CommandType = CommandType.Text;

        if (!IsPostBack)
        {
            HttpCookie cookie = Request.Cookies["code"];
            if (cookie != null)
            {
                getHomeDetail(cookie["code"]);
            }
        }

    }

    private void getHomeDetail(string code)
    {
        string query = "SELECT * FROM HomeTable WHERE code ='" + code + "'";

        cmd.Connection = con;
        cmd.CommandText = query; // Set the query

        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                lblCode.Text = code.ToString(); 
                txtHomeName.Text = reader["homeName"].ToString();
                txtPlace.Text = reader["place"].ToString();
                txtHeadCount.Text = reader["headCount"].ToString();
                txtHomeType.Text = reader["homeType"].ToString();
                txtMobile.Text = reader["mobile"].ToString();
            }
        }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        String code = "";
        HttpCookie cookie = Request.Cookies["code"];
        if (cookie != null)
        {
            code = cookie["code"];
        }
        string query = "UPDATE HomeTable set homeName = '" + txtHomeName.Text.ToString() + "', place = '" + txtPlace.Text.ToString() + "', headCount = '" + txtHeadCount.Text.ToString() + "', homeType = '" + txtHomeType.Text.ToString() + "', mobile = '" + txtMobile.Text.ToString() + "' where code = '" + code.ToString() + "'";
        cmd.CommandText = query;
        cmd.ExecuteNonQuery();
        Response.Redirect("Dashboard.aspx");
    }
}
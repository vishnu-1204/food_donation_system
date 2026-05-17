using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
public partial class Donation_Detail : System.Web.UI.Page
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
            HttpCookie cookie = Request.Cookies["donationCode"];
            if (cookie != null)
            {
                getDonationDetail(cookie["donationCode"]);
            }
        }
    }

    private void getDonationDetail(string mDonationCode)
    {
        string query = "SELECT * FROM DonationTable WHERE donationCode ='" + mDonationCode + "'";

        using (SqlCommand cmd = new SqlCommand())
        {
            cmd.Connection = con;
            cmd.CommandText = query; // Set the query

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        donationCode.Text = mDonationCode.ToString();
                        code.Text = reader["code"].ToString();
                        homeName.Text = reader["homeName"].ToString();
                        place.Text = reader["place"].ToString();
                        headCount.Text = reader["headCount"].ToString();
                        homeType.Text = reader["homeType"].ToString();
                        mobile.Text = reader["mobile"].ToString();
                        foodType.Text = reader["foodType"].ToString();
                        donorName.Text = reader["donorName"].ToString();
                        donorMobile.Text = reader["donorMobile"].ToString();
                        donationDate.Text = reader["donationDate"].ToString();
                    }
                }
            }
        }
    }
}
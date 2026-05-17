using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;


public partial class Create_Donation : System.Web.UI.Page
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
        private void getHomeDetail(string mCode)
    {
        string query = "SELECT * FROM HomeTable WHERE code ='" + mCode + "'";

        cmd.Connection = con;
        cmd.CommandText = query; // Set the query

        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                code.Text = mCode.ToString();
                homeName.Text = reader["homeName"].ToString();
                place.Text = reader["place"].ToString();
                headCount.Text = reader["headCount"].ToString();
                homeType.Text = reader["homeType"].ToString();
                mobile.Text = reader["mobile"].ToString();
            }
        }
    }
        protected void btnCreateOrder_Click(object sender, EventArgs e)
        {
            String donationCode = GenerateDonationCode();
            cmd.CommandText = "insert into DonationTable values('" + donationCode + "', '" + code.Text + "','" + homeName.Text + "','" + place.Text + "','" + headCount.Text + "','" + homeType.Text + "','" + mobile.Text + "','" + txtFoodType.Text + "','" + txtDonorName.Text + "','" + txtDonorMobile.Text + "','" + txtDonationDate.Text + "')";
            cmd.ExecuteNonQuery();
            lblMessage.Text = "Donation was applied";
            lblMessage.ForeColor = System.Drawing.ColorTranslator.FromHtml("#34eb83");
            lblMessage.Visible = true;
            updateDonation(Convert.ToInt32(code.Text.ToString()));
            Response.Redirect("Dashboard.aspx");
        }

        public string GenerateDonationCode()
        {
            string prefix = "DC";
            Random random = new Random();
            string newDonationCode;

            while (true)
            {
                // Generate a random 4-digit number
                int randomNumber = random.Next(1000, 10000); // Random number between 1000 and 9999
                newDonationCode = prefix + randomNumber;

                // Ensure the generated code is unique in the database
                if (!IsDonationCodeExists(newDonationCode))
                {
                    break; // Exit the loop if the code is unique
                }
            }

            return newDonationCode;
        }

        private bool IsDonationCodeExists(string donationCode)
        {
            // Check if the booking code exists in the database
            string query = "SELECT COUNT(1) FROM DonationTable WHERE donationCode ='" + donationCode + "' ";
            SqlCommand cmd = new SqlCommand(query, con);
            int count = Convert.ToInt32(cmd.ExecuteScalar());
            return count > 0; // True if the booking code exists
        }

        private void updateDonation(int mCode)
        {
            int totalDonations = getDonationCount();
            string query = "UPDATE HomeTable  SET totalDonations ='" + (totalDonations + 1) + "' WHERE code = '" + code.Text + "' ";
            cmd.CommandText = query;
            cmd.ExecuteNonQuery();
            con.Close();
        }

        private int getDonationCount()
        {
            int donationCount = -1;
            string query1 = "SELECT totalDonations FROM HomeTable WHERE code = '" + code.Text + "'";
            cmd.CommandText = query1;
            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                donationCount = Convert.ToInt32(result);
            }
            return donationCount;
        }
}
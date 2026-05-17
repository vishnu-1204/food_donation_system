using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;

public partial class Homepage : System.Web.UI.Page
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
    }

    
    protected void btnAddHome_Click(object sender, EventArgs e)
    {
        Response.Redirect("AddHome.aspx");
    }
    protected void btnDonations_Click(object sender, EventArgs e)
    {
        Response.Redirect("Donations.aspx");
    }
    protected void btnReport_Click(object sender, EventArgs e)
    {
        Response.Redirect("Report.aspx");
    }
    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Response.Redirect("Login.aspx");
    }
    protected void editBtn_Click(object sender, EventArgs e)
    {
        HttpCookie cookie = new HttpCookie("code");
        String code = Convert.ToString((sender as LinkButton).CommandArgument);
        cookie["code"] = code;
        // Cookie will be persisted for 30 days
        // cookie.Expires = DateTime.Now.AddDays(30);
        Response.Cookies.Add(cookie);
        Response.Redirect("EditHome.aspx");
    }

    protected void deleteBtn_Click(object sender, EventArgs e)
    {
        String code = Convert.ToString((sender as LinkButton).CommandArgument);
        string query = "Delete FROM HomeTable WHERE code ='" + code + "'";
        cmd.CommandText = query;
        cmd.ExecuteNonQuery();
        con.Close();
        GridView1.DataBind();
    }

    protected void donateBtn_Click(object sender, EventArgs e)
    {
        HttpCookie cookie = new HttpCookie("code");
        String code = Convert.ToString((sender as LinkButton).CommandArgument);
        cookie["code"] = code;
        // Cookie will be persisted for 30 days
        // cookie.Expires = DateTime.Now.AddDays(30);
        Response.Cookies.Add(cookie);
        Response.Redirect("Create Donation.aspx");
    }
    
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;

public partial class AddHome : System.Web.UI.Page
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
    protected void btnCreate_Click(object sender, EventArgs e)
    {
        List<String> HomeIDList = GetCodeList();
        if (HomeIDList.Contains(txtCode.Text.ToString()))
        {
            lblMessage.Text = "code was already exist!";
            lblMessage.ForeColor = System.Drawing.ColorTranslator.FromHtml("#ff1100");
        }
        else
        {
            cmd.CommandText = "insert into HomeTable values('" + txtCode.Text + "','" + txtHomeName.Text + "','" + txtPlace.Text + "','" + txtHeadCount.Text + "','" + txtHomeType.Text + "','" + txtMobile.Text + "','" + 0 + "')";
            cmd.ExecuteNonQuery();
            lblMessage.Text = "Home was created";
            lblMessage.ForeColor = System.Drawing.ColorTranslator.FromHtml("#34eb83");
            lblMessage.Visible = true;
            Response.Redirect("Dashboard.aspx");
        }
    }
    public List<string> GetCodeList() 
    {
        List<string> CodeList = new List<string>();

        string query = "SELECT code FROM HomeTable";

        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    CodeList.Add(reader["Code"].ToString());
                }
            }
        }
        return CodeList;
    }
}
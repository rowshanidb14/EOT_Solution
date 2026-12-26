using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_QueryManager : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {

        }
    }



    protected void Button1_Click(object sender, EventArgs e)
    {
        var str = TextBox1.Text;
        char[] star = { ' ' };
        string[] strArr1 = null;
        strArr1 = str.Split(star);
        bool bb = false;
        int coun = 0;
        for (int i = 0; i < strArr1.Count(); i++)
        {
            coun += 1;
            string a = strArr1[i];
            if (a.Contains("delete") || a.Contains("drop"))
            {
                Label1.Text = "hello";
                bb = true;
                break;
            }
            else
            {
                if (strArr1.Count() == coun)
                {
                    GetResults();
                }
            }

        }
    }
    private void GetResults()
    {
        //Establishing the MySQL Connection
        SqlConnection conn = new SqlConnection();
        conn.ConnectionString = ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ConnectionString;
        string query;
        SqlCommand SqlCommand;
        SqlDataReader reader;

        SqlDataAdapter adapter = new SqlDataAdapter();
        //Open the connection to db
        conn.Open();

        //Generating the query to fetch the contact details
        query = TextBox1.Text;

        SqlCommand = new SqlCommand(query, conn);
        adapter.SelectCommand = new SqlCommand(query, conn);
        //execute the query
        reader = SqlCommand.ExecuteReader();
        //Assign the results 
        GridView1.DataSource = reader;
        //Bind the data
        GridView1.DataBind();

    }
}
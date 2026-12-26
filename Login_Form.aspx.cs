using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Login_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadProject();
        }

    }
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString());
    void LoadProject()
    {
        SqlCommand cmd = null;
       
        cmd = new SqlCommand("SELECT distinct s.Unit,s.UnitID from EmployeePIMS_Salary_Deltex_View s order by s.Unit ASC", con);
        
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            DropDownList1.DataSource = dt;
            DropDownList1.DataTextField = "Unit";
            DropDownList1.DataValueField = "UnitID";
            DropDownList1.DataBind();
        }
    }
    DataClassesDataContext db = new DataClassesDataContext();
    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        if (TextBox1.Text != "" && TextBox2.Text != "")
        {
            var st = (from s in db.UserLogin_Tabs where s.UserName == TextBox1.Text select s).First();
            if (st.Password == TextBox2.Text && st.LoginStatus == true)
            {
                Session["userSL"] = st.ID;
                Session["id"] = TextBox1.Text;
                Session["projectid"] = int.Parse(DropDownList1.SelectedValue);
                Class1.userloginid = TextBox1.Text;
                Response.Redirect("~/Authorise/MainPage.aspx");
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('User name or password is incorrect....');", true);
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('User name and password can not be blank....');", true);
        }
    }

    protected void linkbtncheckattendance_Click(object sender, EventArgs e)
    {
        Response.Redirect("Emp_AttendSheet_Form.aspx");
    }

    protected void linkbtncheckattendanceraw_Click(object sender, EventArgs e)
    {
        Response.Redirect("Emp_AttendSheet_Raw_Form.aspx");
    }
}
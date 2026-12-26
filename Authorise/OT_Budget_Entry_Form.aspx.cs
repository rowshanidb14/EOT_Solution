using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_OT_Budget_Entry_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string userid = (string)Session["id"];
            if (userid != null)
            {
                var stexist = from s in db.UserLogin_Tabs
                               join o in db.UserPermission_Tabs on s.ID equals o.ID
                               where s.UserName == userid && o.FormName == "OT Budget Entry" && o.Persission == "Yes"
                              select o.ID;
                if (stexist.Count() > 0)
                {
                    LoadDepartment();
                }
                else
                {
                    Response.Redirect("OT_List_Monthly_Form.aspx");
                }
            }
            else
            {
                Response.Redirect("~/Login_Form.aspx");
            }
        }

    }
    Class1 cls = new Class1();
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString());
    void LoadDepartment()
    {
        SqlCommand cmd = new SqlCommand("SELECT distinct  s.Department from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' order by s.Department", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ComboDepartment.DataSource = dt;
            ComboDepartment.DataTextField = "Department";
            ComboDepartment.DataValueField = "Department";
            ComboDepartment.DataBind();

            CombodeptSearch.DataSource = dt;
            CombodeptSearch.DataTextField = "Department";
            CombodeptSearch.DataValueField = "Department";
            CombodeptSearch.DataBind();
        }
    }
    DataClassesDataContext db = new DataClassesDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        string department = ComboDepartment.SelectedValue;
        DateTime d = DateTime.Parse(txtdate.Text);
        DateTime monthname = DateTime.Parse(d.Month + "/1/" + d.Year);
        string LockStatus = cls.LockedStatus(d.Year,d.Month);
        if (LockStatus == "Locked")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('This month is already locked.');", true);
        }
        else
        {
            var stexist = from s in db.EOT_BudgetMonthly_Tabs where s.Department == department && s.MonthName == monthname select s.MonthName;
            if (stexist.Count() < 1)
            {
                var st = new EOT_BudgetMonthly_Tab
                {
                    Department = department,
                    MonthName = monthname,
                    EOT_Minute = int.Parse(txtothour.Text),
                    EntryDate = DateTime.Now,
                    Remarks = txtremarks.Text,

                };
                db.EOT_BudgetMonthly_Tabs.InsertOnSubmit(st);
                db.SubmitChanges();
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Success');", true);
                LoadEOTData(department);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Already Exist');", true);
            }
        }
    }
    void LoadEOTData(string dept)
    {
        var st = from s in db.EOT_BudgetMonthly_Tabs
                 where s.Department == dept
                 orderby s.DSL ascending
                 select new {s.DSL,s.Department, MonthName=s.MonthName.Value.Month+" - "+s.MonthName.Value.Year,s.EOT_Minute,s.EntryDate };
        GridView1.DataSource = st.Take(12);
        GridView1.DataBind();
    }

    protected void LinkBtnDelete_Click(object sender, EventArgs e)
    {
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;


        int dsl = int.Parse(GridView1.Rows[rowIndex].Cells[1].Text);
        var stdelete = (from s in db.EOT_BudgetMonthly_Tabs where s.DSL == dsl select s).First();
        DateTime d = DateTime.Now;
        DateTime monthname = DateTime.Parse(d.Month + "/1/" + d.Year);
        if (stdelete.MonthName >= monthname)
        {
            db.EOT_BudgetMonthly_Tabs.DeleteOnSubmit(stdelete);
            db.SubmitChanges();
            LoadEOTData(ComboDepartment.SelectedValue);
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Can not delete previous data.');", true);
        }
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        string dept = CombodeptSearch.SelectedValue;
        var st = from s in db.EOT_BudgetMonthly_Tabs
                 where s.Department == dept && s.MonthName >= DateTime.Parse(txtfromdate.Text) && s.MonthName <= DateTime.Parse(txttodate.Text)
                 select new { s.DSL, s.Department, MonthName = s.MonthName.Value.Month + " - " + s.MonthName.Value.Year, s.EOT_Minute, s.EntryDate };
        GridView1.DataSource = st;
        GridView1.DataBind();
    }

    protected void ComboDepartment_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadEOTData(ComboDepartment.SelectedValue);
    }
}
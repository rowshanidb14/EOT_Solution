using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_OT_Budget_Review_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string userid = (string)Session["id"];
            if (userid != null)
            {
                lblno.Visible = true;
                lblno.Text = "Select Depatrment";
                ComboDepartment.Visible = true;
                LoadDepartment();
            }
            else
            {
                Response.Redirect("~/Login_Form.aspx");
            }
        }

    }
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
        }
    }
    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Department")
        {
            lblno.Visible = true;
            ComboDepartment.Visible = true;
        }
        else
        {
            lblno.Visible = false;
            ComboDepartment.Visible = false;
        }
    }
    DataClassesDataContext db = new DataClassesDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Department")
        {
            DateTime fd = DateTime.Parse(txtfromdate.Text), tod= DateTime.Parse(txttodate.Text);
            DateTime fm = DateTime.Parse(fd.Month + "/1/" + fd.Year), tm = DateTime.Parse(tod.Month + "/1/" + tod.Year);
            var st = from s in db.EOT_BudgetMonthly_Tabs
                     join o in db.EOT_Summary_Dept_Views
                     on new { s.Department, s.P_Month, s.P_Year } equals new { o.Department, o.P_Month, o.P_Year }
                     where s.Department == ComboDepartment.SelectedValue && s.MonthName >= fm && s.MonthName <= tm
                     select new {s.Department,MonthName= s.P_Month+" / "+ s.P_Year,Budgeted_Minute=s.EOT_Minute, Budgeted_Hour = s.EOT_Minute/60, Executed_Minute=o.Total_OT_Minute, Executed_Hour=o.Total_OT_Minute/60 };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else
        {
            DateTime fd = DateTime.Parse(txtfromdate.Text), tod = DateTime.Parse(txttodate.Text);
            DateTime fm = DateTime.Parse(fd.Month + "/1/" + fd.Year), tm = DateTime.Parse(tod.Month + "/1/" + tod.Year);
            var st = from s in db.EOT_BudgetMonthly_Tabs
                     join o in db.EOT_Summary_Dept_Views
                     on new { s.Department, s.P_Month, s.P_Year } equals new { o.Department, o.P_Month, o.P_Year }
                     where  s.MonthName >= fm && s.MonthName <= tm
                     select new { s.Department, MonthName = s.P_Month + " / " + s.P_Year, Budgeted_Minute = s.EOT_Minute, Budgeted_Hour = s.EOT_Minute / 60, Executed_Minute = o.Total_OT_Minute, Executed_Hour = o.Total_OT_Minute / 60 };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        // this is required for avoid error (control must be placed inside form tag)
    }
    protected void LinkButton5_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "application/ms-excel";
        Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xls", "selectedrows"));
        Response.Charset = "";

        System.IO.StringWriter stringwriter = new StringWriter();
        HtmlTextWriter htmlwriter = new HtmlTextWriter(stringwriter);

        GridMainView.RenderControl(htmlwriter);
        string style = @"<style> .textmode { } </style>";
        Response.Write(style);
        Response.Output.Write(stringwriter.ToString());

        Response.End();
    }
}
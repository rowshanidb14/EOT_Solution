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

public partial class Authorise_OT_List_Summary_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string userid = (string)Session["id"];
            if (userid != null)
            {
                lblno.Visible = true;
                lblno.Text = "Department";
                ComboDepartment.Visible = true;
                LoadDepartment();
            }
            else
            {
                Response.Redirect("~/Login_Form.aspx");
            }
        }
    }
    DataClassesDataContext db = new DataClassesDataContext();
    //s.DisplayEmployeeCode, s.EmployeeCode , s.EmployeeName , s.Department , s.[Section Info] , s.[Staff Category] , s.EmployeeState , s.EmployeeStatus
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString());
    
    void LoadDepartment()
    {
        int projectid = (int)Session["projectid"];
        SqlCommand cmd = null;
       
            cmd = new SqlCommand("SELECT distinct  s.Department from EmployeePIMS_Salary_Deltex_View s where  UnitID='"+projectid+"' order by s.Department", con);
       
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
            lblno.Text = "Department";
            ComboDepartment.Visible = true;
            LoadDepartment();
        }
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            lblno.Visible = false;
            ComboDepartment.Visible = false;
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        int projectid = (int)Session["projectid"];
         if (RadioButtonList1.SelectedValue == "Department")
        {
            string dept = ComboDepartment.SelectedValue;
            DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
            var st = from o in db.OT_Summary_Date_Views 
                     where o.Department == dept && o.PunchDate.Value.Date >= fd && o.PunchDate.Value.Date <= td
                     orderby o.PunchDate
                     select new {  o.Department, Staff_Category = "", Date = o.PunchDate.Value.ToShortDateString(), EOT_hour = o.OTHour, EOT_Minute = o.OTMinute };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
            var st = from o in db.OT_Summary_Date_Views
                     where o.PunchDate.Value.Date >= fd && o.PunchDate.Value.Date <= td
                     orderby o.PunchDate
                     select new { o.Department, Section = "", Staff_Category = "", Date = o.PunchDate.Value.ToShortDateString(), EOT_hour = o.OTHour, EOT_Minute = o.OTMinute };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
    }

    protected void Button2_Click(object sender, EventArgs e)
    {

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
    public override void VerifyRenderingInServerForm(Control control)
    {
        // this is required for avoid error (control must be placed inside form tag)
    }
  
}
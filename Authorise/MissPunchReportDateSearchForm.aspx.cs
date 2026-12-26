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

public partial class Authorise_MissPunchReportDateSearchForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string userid = (string)Session["id"];
            if (userid != null)
            {
                lblpunchtype.Visible = false;
                DropDownList1.Visible = false;
            }
            else
            {
                Response.Redirect("~/Login_Form.aspx");
            }
        }
    }
    DataClassesDataContext db = new DataClassesDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        int projectid = (int)Session["projectid"];

        SqlConnection conn = new SqlConnection();
        conn.ConnectionString = ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString();
        conn.Open();

        string sqlstring = "";
        //step 2
        DateTime d = DateTime.Parse(txtfromdate.Text);
        if (RadioButtonList1.SelectedValue == "All Employee Raw")
        {
            

            var st = from s in db.EOT_Hour_Views
                     where Convert.ToDateTime(s.PunchDate) == d && s.UnitID == projectid
                     orderby s.Section_Info
                     select new { s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, InsertType = "", s.PunchDate, InTime = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.EOT_hour.Value.Hour + ":" + s.EOT_hour.Value.Minute, IntimeBuf = "", OutTimeBuf = "", EOT_hourBuf = "" };
            GridMainView.DataSource = st;
            GridMainView.DataBind();

        }
        else if (RadioButtonList1.SelectedValue == "Mispunch Raw")
        {

            var st = from s in db.EOT_Hour_Views
                     where Convert.ToDateTime(s.PunchDate) == d && s.EOT_hour.Value.Hour < 1 && s.EOT_hour.Value.Minute < 1 && s.UnitID == projectid
                     orderby s.Section_Info
                     select new { s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, InsertType = "", s.PunchDate, InTime = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.EOT_hour.Value.Hour + ":" + s.EOT_hour.Value.Minute, IntimeBuf = "", OutTimeBuf = "", EOT_hourBuf = "" };
            GridMainView.DataSource = st;
            GridMainView.DataBind();

        }
        else if (RadioButtonList1.SelectedValue == "Mispunch Raw Department Wise")
        {

            var st = from s in db.EOT_Hour_Views
                     where Convert.ToDateTime(s.PunchDate) == d && s.EOT_hour.Value.Hour < 1 && s.EOT_hour.Value.Minute < 1 && s.UnitID == projectid
                     orderby s.Section_Info
                     select new { s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, InsertType = "", s.PunchDate, InTime = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.EOT_hour.Value.Hour + ":" + s.EOT_hour.Value.Minute, IntimeBuf = "", OutTimeBuf = "", EOT_hourBuf = "" };
            GridMainView.DataSource = st;
            GridMainView.DataBind();

        }
        else if (RadioButtonList1.SelectedValue == "Mispunch Raw Monthly")
        {

            var st = from s in db.EOT_Hour_Views
                     where Convert.ToDateTime(s.PunchDate).Year == d.Year && Convert.ToDateTime(s.PunchDate).Month == d.Month && s.EOT_hour.Value.Hour < 1 && s.EOT_hour.Value.Minute < 1 && s.UnitID == projectid
                     orderby s.Section_Info
                     select new { s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, InsertType = "", s.PunchDate, InTime = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.EOT_hour.Value.Hour + ":" + s.EOT_hour.Value.Minute, IntimeBuf="", OutTimeBuf = "", EOT_hourBuf = "" };
            GridMainView.DataSource = st;
            GridMainView.DataBind();

        }
   
        else if (RadioButtonList1.SelectedValue == "Post Process")
        {
            if (DropDownList1.SelectedValue == "All")
            {
                var st = from s in db.Job_Card_Views
                         where Convert.ToDateTime(s.PunchDate) == d && s.UnitID == projectid
                         orderby s.Section_Info
                         select new { s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.InsertType, s.PunchDate, InTime = s.InTime.ToShortTimeString(), OutTime = s.OutTime.ToShortTimeString(), EOT_hour = s.OTHour.Hour + ":" + s.OTHour.Minute, IntimeBuf= s.InTimeBuf.ToShortTimeString(), OutTimeBuf = s.OutTimeBuf.ToShortTimeString(), EOT_hourBuf = s.OTHourBuf.Hour + ":" + s.OTHourBuf.Minute };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else
            {
                var st = from s in db.Job_Card_Views
                         where Convert.ToDateTime(s.PunchDate) == d && s.InsertType == DropDownList1.SelectedValue && s.UnitID == projectid
                         orderby s.Section_Info
                         select new { s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.InsertType, s.PunchDate, InTime = s.InTime.ToShortTimeString(), OutTime = s.OutTime.ToShortTimeString(), EOT_hour = s.OTHour.Hour + ":" + s.OTHour.Minute, IntimeBuf = s.InTimeBuf.ToShortTimeString(), OutTimeBuf = s.OutTimeBuf.ToShortTimeString(), EOT_hourBuf = s.OTHourBuf.Hour + ":" + s.OTHourBuf.Minute };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }

        }
        else if (RadioButtonList1.SelectedValue == "All Employee Process")
        {

            var st = from s in db.Job_Card_Views
                     where Convert.ToDateTime(s.PunchDate) == d && s.UnitID == projectid
                     orderby s.Section_Info
                     select new { s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.InsertType, s.PunchDate, InTime = s.InTime.ToShortTimeString(), OutTime = s.OutTime.ToShortTimeString(), EOT_hour = s.OTHour.Hour + ":" + s.OTHour.Minute, IntimeBuf = s.InTimeBuf.ToShortTimeString(), OutTimeBuf = s.OutTimeBuf.ToShortTimeString(), EOT_hourBuf = s.OTHourBuf.Hour + ":" + s.OTHourBuf.Minute };
            GridMainView.DataSource = st;
            GridMainView.DataBind();

        }

    }

    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "All Employee Raw")
        {
            lblpunchtype.Visible = false;
            DropDownList1.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Mispunch Raw")
        {
            lblpunchtype.Visible = false;
            DropDownList1.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Mispunch Raw Department Wise")
        {
            lblpunchtype.Visible = false;
            DropDownList1.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Mispunch Raw Monthly")
        {
            lblpunchtype.Visible = false;
            DropDownList1.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Post Process")
        {
            lblpunchtype.Visible = true;
            DropDownList1.Visible = true;
        }
        else if (RadioButtonList1.SelectedValue == "All Employee Process")
        {
            lblpunchtype.Visible = false;
            DropDownList1.Visible = false;
        }
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        Session["fdate"] = DateTime.Parse(txtfromdate.Text);
        Session["radiovalue"] = RadioButtonList1.SelectedValue;
        Session["punchtype"] = DropDownList1.SelectedValue;
        Response.Redirect("MissPunchReportDateWise.aspx");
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
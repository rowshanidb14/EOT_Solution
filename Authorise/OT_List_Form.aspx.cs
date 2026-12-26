using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_OT_List_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string userid = (string)Session["id"];
            if (userid != null)
            {
                lblno.Visible = true;
                lblno.Text = "Display Code";
                txtno.Visible = false;
                ComboDisplayCode.Visible = true;
                ComboEmployeeCode.Visible = false;
                ComboSection.Visible = false;
                ComboDepartment.Visible = false;
                LoadDisplayCode();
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
    void LoadDisplayCode()
    {
        int projectid = (int)Session["projectid"];
        SqlCommand cmd = null;
            cmd = new SqlCommand("SELECT distinct s.DisplayEmployeeCode from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' and UnitID='" + projectid + "'  order by s.DisplayEmployeeCode", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ComboDisplayCode.DataSource = dt;
            ComboDisplayCode.DataTextField = "DisplayEmployeeCode";
            ComboDisplayCode.DataValueField = "DisplayEmployeeCode";
            ComboDisplayCode.DataBind();
        }
    }
    void LoadEmployeeCode()
    {
        int projectid = (int)Session["projectid"];
        SqlCommand cmd = null;
        cmd = new SqlCommand("SELECT distinct  s.EmployeeCode from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' and UnitID='" + projectid + "'  order by s.EmployeeCode", con);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ComboEmployeeCode.DataSource = dt;
            ComboEmployeeCode.DataTextField = "EmployeeCode";
            ComboEmployeeCode.DataValueField = "EmployeeCode";
            ComboEmployeeCode.DataBind();
        }
    }
    void LoadDepartment()
    {
        int projectid = (int)Session["projectid"];
        SqlCommand cmd = null;
         cmd = new SqlCommand("SELECT distinct  s.Department from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' and  UnitID='" + projectid + "'  order by s.Department", con);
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
    void LoadSection()
    {
        int projectid = (int)Session["projectid"];
        SqlCommand cmd = null;
            cmd = new SqlCommand("SELECT distinct  s.[Section Info] as Section  from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' and  UnitID='" + projectid + "' order by s.[Section Info] ", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ComboSection.DataSource = dt;
            ComboSection.DataTextField = "Section";
            ComboSection.DataValueField = "Section";
            ComboSection.DataBind();
        }
    }


    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Card No")
        {
            lblno.Visible = true;
            lblno.Text = "Card No";
            txtno.Visible = true;
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            ComboDepartment.Visible = false;
            LoadDisplayCode();
        }
        else if (RadioButtonList1.SelectedValue == "Display Code")
        {
            lblno.Visible = true;
            lblno.Text = "Display Code";
            txtno.Visible = false;
            ComboDisplayCode.Visible = true;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            ComboDepartment.Visible = false;
            LoadDisplayCode();
        }
        else if (RadioButtonList1.SelectedValue == "Employee Code")
        {
            lblno.Visible = true;
            lblno.Text = "Employee Code";
            txtno.Visible = false;
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = true;
            ComboSection.Visible = false;
            ComboDepartment.Visible = false;
            LoadEmployeeCode();
        }
        else if (RadioButtonList1.SelectedValue == "Section")
        {
            lblno.Visible = true;
            lblno.Text = "Section";
            txtno.Visible = false;
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = true;
            ComboDepartment.Visible = false;
            LoadSection();
        }
        else if (RadioButtonList1.SelectedValue == "Department")
        {
            lblno.Visible = true;
            lblno.Text = "Department";
            txtno.Visible = false;
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            ComboDepartment.Visible = true;
            LoadDepartment();
        }
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            txtno.Visible = false;
            lblno.Visible = false;
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            ComboDepartment.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Date Group")
        {
            txtno.Visible = false;
            lblno.Visible = false;
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            ComboDepartment.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "OT Hour >")
        {
            txtno.Visible = true;
            lblno.Visible = true;
            lblno.Text = "Put Duration";
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            ComboDepartment.Visible = false;

        }

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        int projectid = (int)Session["projectid"];
        if (RadioButtonList1.SelectedValue == "Card No")
        {
            string cardno = txtno.Text;
            DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);

            var st = from o in db.Job_Card_Views
                     where o.PunchCardNo == cardno && o.DOM.Value.Date >= fd && o.DOM.Value.Date <= td &&  o.InsertType !=""
                     select new { o.DisplayEmployeeCode, o.EmployeeCode, o.EmployeeName, o.Department, Section = "", Staff_Category = "", Date = o.DOM.Value.ToShortDateString(), InTime = o.InTimeBuf.Hour + "-" + o.InTimeBuf.Minute, OutTime = o.OutTimeBuf.Hour + "-" + o.OutTimeBuf.Minute, EOT_hour = "["+o.OTHourBuf.Hour + "-" + o.OTHourBuf.Minute + "]", o.PunchCardNo,o.InsertType };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Display Code")
        {
            string discode = ComboDisplayCode.SelectedValue;
            DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
            var st = from o in db.Job_Card_Views
                     where o.DisplayEmployeeCode == discode && o.DOM.Value.Date >= fd && o.DOM.Value.Date <= td && o.InsertType != ""
                     select new { o.DisplayEmployeeCode, o.EmployeeCode, o.EmployeeName, o.Department, Section = "", Staff_Category = "", Date = o.DOM.Value.ToShortDateString(), InTime = o.InTimeBuf.Hour + "-" + o.InTimeBuf.Minute, OutTime = o.OutTimeBuf.Hour + "-" + o.OutTimeBuf.Minute, EOT_hour = "[" + o.OTHourBuf.Hour + "-" + o.OTHourBuf.Minute + "]", o.PunchCardNo, o.InsertType };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Employee Code")
        {
            string empcode = ComboEmployeeCode.SelectedValue;
            DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);


            var st = from o in db.Job_Card_Views
                     where o.EmployeeCode == empcode && o.DOM.Value.Date >= fd && o.DOM.Value.Date <= td && o.InsertType != ""
                     select new { o.DisplayEmployeeCode, o.EmployeeCode, o.EmployeeName, o.Department, Section = "", Staff_Category = "", Date = o.DOM.Value.ToShortDateString(), InTime = o.InTimeBuf.Hour + "-" + o.InTimeBuf.Minute, OutTime = o.OutTimeBuf.Hour + "-" + o.OutTimeBuf.Minute, EOT_hour = "[" + o.OTHourBuf.Hour + "-" + o.OTHourBuf.Minute + "]", o.PunchCardNo, o.InsertType };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Department")
        {
            string dept = ComboDepartment.SelectedValue;
            DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
            var st = from o in db.Job_Card_Views
                     where o.Department == dept && o.DOM.Value.Date >= fd && o.DOM.Value.Date <= td && o.InsertType != ""
                     select new { o.DisplayEmployeeCode, o.EmployeeCode, o.EmployeeName, o.Department, Section = "", Staff_Category = "", Date = o.DOM.Value.ToShortDateString(), InTime = o.InTimeBuf.Hour + "-" + o.InTimeBuf.Minute, OutTime = o.OutTimeBuf.Hour + "-" + o.OutTimeBuf.Minute, EOT_hour = "[" + o.OTHourBuf.Hour + "-" + o.OTHourBuf.Minute + "]", o.PunchCardNo, o.InsertType };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Section")
        {
            string section = ComboSection.SelectedValue;
            DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);

            var st = from o in db.Job_Card_Views
                     where o.Section_Info == section && o.DOM.Value.Date >= fd && o.DOM.Value.Date <= td && o.InsertType != ""
                     select new { o.DisplayEmployeeCode, o.EmployeeCode, o.EmployeeName, o.Department, Section = "", Staff_Category = "", Date = o.DOM.Value.ToShortDateString(), InTime = o.InTimeBuf.Hour + "-" + o.InTimeBuf.Minute, OutTime = o.OutTimeBuf.Hour + "-" + o.OutTimeBuf.Minute, EOT_hour = "[" + o.OTHourBuf.Hour + "-" + o.OTHourBuf.Minute + "]", o.PunchCardNo, o.InsertType };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
            var st = from o in db.Job_Card_Views
                     where o.DOM.Value.Date >= fd && o.DOM.Value.Date <= td && o.InsertType != ""
                     select new { o.DisplayEmployeeCode, o.EmployeeCode, o.EmployeeName, o.Department, Section = "", Staff_Category = "", Date = o.DOM.Value.ToShortDateString(), InTime = o.InTimeBuf.Hour + "-" + o.InTimeBuf.Minute, OutTime = o.OutTimeBuf.Hour + "-" + o.OutTimeBuf.Minute, EOT_hour = "[" + o.OTHourBuf.Hour + "-" + o.OTHourBuf.Minute + "]", o.PunchCardNo, o.InsertType };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "OT Hour >")
        {
            double eothour = double.Parse(txtno.Text);
            DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
            var st = from o in db.Job_Card_Views
                     where o.OTMinute >= eothour / 60 && o.DOM.Value.Date >= fd && o.DOM.Value.Date <= td && o.InsertType != ""
                     select new { o.DisplayEmployeeCode, o.EmployeeCode, o.EmployeeName, o.Department, Section = "", Staff_Category = "", Date = o.DOM.Value.ToShortDateString(), InTime = o.InTimeBuf.Hour + "-" + o.InTimeBuf.Minute, OutTime = o.OutTimeBuf.Hour + "-" + o.OutTimeBuf.Minute, EOT_hour = "[" + o.OTHourBuf.Hour + "-" + o.OTHourBuf.Minute + "]", o.PunchCardNo, o.InsertType };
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
        //// ১. গ্রিডভিউ এর ডাটা দিয়ে একটি DataTable তৈরি করুন
        //DataTable dt = new DataTable("GridView_Data");

        //foreach (TableCell cell in GridMainView.HeaderRow.Cells)
        //{
        //    dt.Columns.Add(cell.Text);
        //}

        //foreach (GridViewRow row in GridMainView.Rows)
        //{
        //    DataRow dr = dt.NewRow();
        //    for (int i = 0; i < row.Cells.Count; i++)
        //    {
        //        dr[i] = HttpUtility.HtmlDecode(row.Cells[i].Text.Trim());
        //    }
        //    dt.Rows.Add(dr);
        //}

        //// ২. ClosedXML দিয়ে রিয়েল .xlsx ফাইল জেনারেট করুন
        //using (XLWorkbook wb = new XLWorkbook())
        //{
        //    wb.Worksheets.Add(dt);

        //    Response.Clear();
        //    Response.Buffer = true;
        //    Response.Charset = "";

        //    // আসল .xlsx এর জন্য সঠিক ContentType
        //    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //    Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xlsx");

        //    using (MemoryStream MyMemoryStream = new MemoryStream())
        //    {
        //        wb.SaveAs(MyMemoryStream);
        //        MyMemoryStream.WriteTo(Response.OutputStream);
        //        Response.Flush();
        //        Response.End();
        //    }
        //}



        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        //Response.ContentType = "application/ms-excel";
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

    protected void Button2_Click(object sender, EventArgs e)
    {
        string radiovalue = RadioButtonList1.SelectedValue;
        Session["fdate"] = DateTime.Parse(txtfromdate.Text);
        Session["radiovalue"] = RadioButtonList1.SelectedValue;
       
        if (radiovalue == "Card No")
        {
            Session["discode"] = txtno.Text;
        }
        else if (radiovalue == "Display Code")
        {
            Session["discode"] = ComboDisplayCode.SelectedValue;
        }
        else if (radiovalue == "Employee Code")
        {
            Session["empcode"] = ComboEmployeeCode.SelectedValue;
        }
        else if (radiovalue == "Department")
        {
            Session["department"] = ComboDepartment.SelectedValue;
        }
        else if (radiovalue == "Section")
        {
            Session["section"] = ComboSection.SelectedValue;
        }
        else if (radiovalue == "Date")
        {

        }
        else if (radiovalue == "OT Hour >")
        {
            Session["othour"] = int.Parse(txtno.Text);
        }
       
        Response.Redirect("JobCardReportViewForm.aspx");
    }
}
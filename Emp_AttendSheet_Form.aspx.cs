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

public partial class Emp_AttendSheet_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadDisplayCode();
            lblno.Visible = true;
            lblno.Text = "Display Code";
            txtno.Visible = false;
            ComboDisplayCode.Visible = true;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            ComboDepartment.Visible = false;
        }
    }
    Class1 cls = new Class1();

    DataClassesDataContext db = new DataClassesDataContext();
    //s.DisplayEmployeeCode, s.EmployeeCode , s.EmployeeName , s.Department , s.[Section Info] , s.[Staff Category] , s.EmployeeState , s.EmployeeStatus
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString());
    void LoadDisplayCode()
    {
        int projectid = int.Parse(dropprojectid.SelectedValue); 
         SqlCommand cmd = null;
        cmd = new SqlCommand("SELECT distinct s.DisplayEmployeeCode from EmployeePIMS_Salary_Deltex_View s where s.UnitID = '" + projectid + "' order by s.DisplayEmployeeCode", con);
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
    void LoadDisplayCodeNew()
    {
        int projectid = int.Parse(dropprojectid.SelectedValue);
        SqlCommand cmd = null;

        cmd = new SqlCommand("SELECT distinct s.DisplayEmployeeCode +'~'+ s.EmployeeName as Descrip, s.DisplayEmployeeCode , s.EmployeeCode from EmployeePIMS_Salary_Deltex_View s  order by s.DisplayEmployeeCode ASC", con); //where   s.UnitID = '" + projectid + "'


        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ComboDisplayCodeNew.DataSource = dt;
            ComboDisplayCodeNew.DataTextField = "Descrip";
            ComboDisplayCodeNew.DataValueField = "EmployeeCode";
            ComboDisplayCodeNew.DataBind();
        }
    }
    void LoadEmployeeCode()
    {
        int projectid = int.Parse(dropprojectid.SelectedValue);
        SqlCommand cmd = null;
        cmd = new SqlCommand("SELECT distinct  s.EmployeeCode from EmployeePIMS_Salary_Deltex_View s where  s.UnitID = '" + projectid + "' order by s.EmployeeCode", con);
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
        int projectid = int.Parse(dropprojectid.SelectedValue);
        SqlCommand cmd = null;
        cmd = new SqlCommand("SELECT distinct  s.Department from EmployeePIMS_Salary_Deltex_View s where s.UnitID = '" + projectid + "' order by s.Department", con);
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
        int projectid = int.Parse(dropprojectid.SelectedValue);
        SqlCommand cmd = null;

        cmd = new SqlCommand("SELECT distinct  s.[Section Info] as Section  from EmployeePIMS_Salary_Deltex_View s where  s.UnitID = '" + projectid + "'  order by s.[Section Info] ", con);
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
        else if (RadioButtonList1.SelectedValue == "Mispunch")
        {
            txtno.Visible = false;
            lblno.Visible = false;
            lblno.Text = "Put Duration";
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            ComboDepartment.Visible = false;

        }
        else if (RadioButtonList1.SelectedValue == "Less Than Hour")
        {
            txtno.Visible = false;
            lblno.Visible = false;
            lblno.Text = "Put Duration";
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            ComboDepartment.Visible = false;

        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        GC.Collect();
        int projectid = int.Parse(dropprojectid.SelectedValue);
        DateTime fd = DateTime.Parse(txtfromdate.Text);
        DateTime td = DateTime.Parse(txttodate.Text);
        if (RadioButtonList2.SelectedValue== "List Mode")
        {
          
            if (RadioButtonList1.SelectedValue == "Card No")
            {
                string cardno = txtno.Text;

                var st = from s in db.InOut_OT_Tabs
                         join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                         where o.PunchCardNo == cardno && s.PunchDate >= fd && s.PunchDate <= td && s.UnitID == projectid
                         select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, o.Designation, Staff_Category = o.Staff_Category, o.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), EOT_hourA = s.OTHour.Value.Hour, EOT_MinuteA = s.OTHour.Value.Minute, InH = s.InTimeBuffer.Value.ToShortTimeString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hourBuf = s.OTHourBuffer.Value.Hour, EOT_MinuteBuf = s.OTHourBuffer.Value.Minute, TotEOT_Buf= s.OTHourBuffer.Value.Hour +":"+ s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo, o.Line_Info };
                GridMainView2.DataSource = st;
                GridMainView2.DataBind();

            }
            else if (RadioButtonList1.SelectedValue == "Display Code")
            {
                string discode = ComboDisplayCode.SelectedValue;
                var st = from s in db.InOut_OT_Tabs
                         join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                         where o.DisplayEmployeeCode == discode && s.PunchDate >= fd && s.PunchDate <= td && s.UnitID == projectid
                         select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, o.Designation, Staff_Category = o.Staff_Category, o.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), EOT_hourA = s.OTHour.Value.Hour, EOT_MinuteA = s.OTHour.Value.Minute, InH = s.InTimeBuffer.Value.ToShortTimeString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hourBuf = s.OTHourBuffer.Value.Hour, EOT_MinuteBuf = s.OTHourBuffer.Value.Minute, TotEOT_Buf = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo, o.Line_Info };
                GridMainView2.DataSource = st;
                GridMainView2.DataBind();

            }
            else if (RadioButtonList1.SelectedValue == "Employee Code")
            {
                string empcode = ComboEmployeeCode.SelectedValue;
                var st = from s in db.InOut_OT_Tabs
                         join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                         where s.EmployeeCode == empcode && s.PunchDate >= fd && s.PunchDate <= td && s.UnitID == projectid
                         select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, o.Designation, Staff_Category = o.Staff_Category, o.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), EOT_hourA = s.OTHour.Value.Hour, EOT_MinuteA = s.OTHour.Value.Minute, InH = s.InTimeBuffer.Value.ToShortTimeString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hourBuf = s.OTHourBuffer.Value.Hour, EOT_MinuteBuf = s.OTHourBuffer.Value.Minute, TotEOT_Buf = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo, o.Line_Info };
                GridMainView2.DataSource = st;
                GridMainView2.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Department")
            {
                string dept = ComboDepartment.SelectedValue;
                var st = from s in db.InOut_OT_Tabs
                         join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                         where o.Department == dept && s.PunchDate >= fd && s.PunchDate <= td && s.UnitID == projectid
                         select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, o.Designation, Staff_Category = o.Staff_Category, o.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), EOT_hourA = s.OTHour.Value.Hour, EOT_MinuteA = s.OTHour.Value.Minute, InH = s.InTimeBuffer.Value.ToShortTimeString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hourBuf = s.OTHourBuffer.Value.Hour, EOT_MinuteBuf = s.OTHourBuffer.Value.Minute, TotEOT_Buf = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo, o.Line_Info };
                GridMainView2.DataSource = st;
                GridMainView2.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Section")
            {
                string section = ComboSection.SelectedValue;
                var st = from s in db.InOut_OT_Tabs
                         join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                         where o.Section_Info == section && s.PunchDate >= fd && s.PunchDate <= td && s.UnitID == projectid
                         select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, o.Designation, Staff_Category = o.Staff_Category, o.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), EOT_hourA = s.OTHour.Value.Hour, EOT_MinuteA = s.OTHour.Value.Minute, InH = s.InTimeBuffer.Value.ToShortTimeString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hourBuf = s.OTHourBuffer.Value.Hour, EOT_MinuteBuf = s.OTHourBuffer.Value.Minute, TotEOT_Buf = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo, o.Line_Info };
                GridMainView2.DataSource = st;
                GridMainView2.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Date")
            {
                var st = from s in db.InOut_OT_Tabs
                         join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                         where s.PunchDate >= fd && s.PunchDate <= td && s.UnitID == projectid
                         orderby o.EmployeeName ascending
                         select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, o.Designation, Staff_Category = o.Staff_Category, o.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), EOT_hourA = s.OTHour.Value.Hour, EOT_MinuteA = s.OTHour.Value.Minute, InH = s.InTimeBuffer.Value.ToShortTimeString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hourBuf = s.OTHourBuffer.Value.Hour, EOT_MinuteBuf = s.OTHourBuffer.Value.Minute, TotEOT_Buf = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo, o.Line_Info };
                GridMainView2.DataSource = st;
                GridMainView2.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Mispunch")
            {
                var st = from s in db.InOut_OT_Tabs
                         join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                         where s.PunchDate >= fd && s.PunchDate <= td && s.UnitID == projectid && s.OTHourBuffer.Value.Hour == 0 && s.OTHourBuffer.Value.Minute == 0
                         orderby o.EmployeeName ascending
                         select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, o.Designation, Staff_Category = o.Staff_Category, o.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), EOT_hourA = s.OTHour.Value.Hour, EOT_MinuteA = s.OTHour.Value.Minute, InH = s.InTimeBuffer.Value.ToShortTimeString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hourBuf = s.OTHourBuffer.Value.Hour, EOT_MinuteBuf = s.OTHourBuffer.Value.Minute, TotEOT_Buf = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo, o.Line_Info };
                GridMainView2.DataSource = st;
                GridMainView2.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Less Than Hour")
            {
                var st = from s in db.InOut_OT_Tabs
                         join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                         where s.PunchDate >= fd && s.PunchDate <= td && s.UnitID == projectid && s.OTHourBuffer.Value.Hour == 0 && s.OTHourBuffer.Value.Minute > 0 && s.OTHourBuffer.Value.Minute <= 59
                         orderby o.EmployeeName ascending
                         select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, o.Designation, Staff_Category = o.Staff_Category, o.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), EOT_hourA = s.OTHour.Value.Hour, EOT_MinuteA = s.OTHour.Value.Minute, InH = s.InTimeBuffer.Value.ToShortTimeString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hourBuf = s.OTHourBuffer.Value.Hour, EOT_MinuteBuf = s.OTHourBuffer.Value.Minute, TotEOT_Buf = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo, o.Line_Info };
                GridMainView2.DataSource = st;
                GridMainView2.DataBind();
            }
        }
        else
        {
            if (RadioButtonList1.SelectedValue == "Card No")
            {
                string cardno = txtno.Text;
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.PunchCardNo == cardno && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + ":" + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Display Code")
            {
                string discode = ComboDisplayCode.SelectedValue;
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.DisplayEmployeeCode == discode && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + ":" + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Employee Code")
            {
                string empcode = ComboEmployeeCode.SelectedValue;
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.EmployeeCode == empcode && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + ":" + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }

            else if (RadioButtonList1.SelectedValue == "Department")
            {
                string dept = ComboDepartment.SelectedValue;
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.Department == dept && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + ":" + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Section")
            {
                string section = ComboSection.SelectedValue;
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.Section_Info == section && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + ":" + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Date")
            {
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.Y == fd.Year && s.M == fd.Month
                         orderby s.Department
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + ":" + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
        }
    }

    protected void GridMainView2_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        // this is required for avoid error (control must be placed inside form tag)
    }
    protected void linkbtnexcel_Click(object sender, EventArgs e)
    {
        if (RadioButtonList2.SelectedValue == "List Mode")
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ContentType = "application/ms-excel";
            Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xls", "selectedrows"));
            Response.Charset = "";

            System.IO.StringWriter stringwriter = new StringWriter();
            HtmlTextWriter htmlwriter = new HtmlTextWriter(stringwriter);

            GridMainView2.RenderControl(htmlwriter);
            string style = @"<style> .textmode { } </style>";
            Response.Write(style);
            Response.Output.Write(stringwriter.ToString());

            Response.End();
        }
        else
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

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        Response.Redirect("Login_Form.aspx");
    }

    protected void RadioButtonList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(RadioButtonList2.SelectedValue == "List Mode")
        {
            GridMainView.DataSource = "";
            GridMainView.DataBind();
        }
        else
        {
            GridMainView2.DataSource = "";
            GridMainView2.DataBind();
        }
    }

   
}
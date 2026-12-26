using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_Save_Attendance_Form : System.Web.UI.Page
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
                              where s.UserName == userid && o.FormName == "OT Process" && o.Persission == "Yes"
                              select o.ID;
                if (stexist.Count() > 0)
                {
                    LoadDisplayCode();
                    lblno.Visible = true;
                    lblno.Text = "Display Code";
                    txtno.Visible = false;
                    ComboDisplayCode.Visible = true;
                    ComboEmployeeCode.Visible = false;
                    ComboSection.Visible = false;
                    ComboDepartment.Visible = false;
                    Button5.Visible = false;
                    Button3.Visible = false;
                    Button4.Visible = false;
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

    DataClassesDataContext db = new DataClassesDataContext();
    //s.DisplayEmployeeCode, s.EmployeeCode , s.EmployeeName , s.Department , s.[Section Info] , s.[Staff Category] , s.EmployeeState , s.EmployeeStatus
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString());
    void LoadDisplayCode()
    {
        int projectid = (int)Session["projectid"];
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
        int projectid = (int)Session["projectid"];
        SqlCommand cmd = null;

        cmd = new SqlCommand("SELECT distinct s.DisplayEmployeeCode +'~'+ s.EmployeeName as Descrip, s.DisplayEmployeeCode , s.EmployeeCode from EmployeePIMS_Salary_Deltex_View s where UnitID ='"+ projectid+"'  order by s.DisplayEmployeeCode ASC", con);

        //cmd = new SqlCommand("SELECT distinct s.DisplayEmployeeCode +'~'+ s.EmployeeName as Descrip, s.DisplayEmployeeCode , s.EmployeeCode from EmployeePIMS_Salary_Deltex_View s  order by s.DisplayEmployeeCode ASC", con); //where   s.UnitID = '" + projectid + "'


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
        int projectid = (int)Session["projectid"];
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
        int projectid = (int)Session["projectid"];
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
        int projectid = (int)Session["projectid"];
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
        GC.Collect();
        int projectid = (int)Session["projectid"];
        if (txtfromdate.Text != "")
        {
            if (RadioButtonList2.SelectedValue == "Process")
            {
                var stexistshieft = from s in db.Shieft_Setup_Pending_Views
                                    where s.UnitID == projectid
                                    select s.EmployeeCode;
                if (stexistshieft.Count() > 0)
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Please setup shieft.');", true);
                }
                else
                {
                    if (RadioButtonList1.SelectedValue == "Card No")
                    {
                        string cardno = txtno.Text;
                        DateTime fd = DateTime.Parse(txtfromdate.Text);
                        var st = from s in db.EOT_Hour_Shieft_Views
                                 where s.PunchCardNo == cardno && Convert.ToDateTime(s.PunchDate) == fd && s.UnitID == projectid
                                 select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Staff_Category = s.Staff_Category, s.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InH = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.EOT_hour.Value.Hour + ":" + s.EOT_hour.Value.Minute, s.Amount, s.ShieftID, ISL = 0, Status = "", s.PunchCardNo };
                        GridMainView.DataSource = st;
                        GridMainView.DataBind();

                    }
                    else if (RadioButtonList1.SelectedValue == "Display Code")
                    {
                        string discode = ComboDisplayCode.SelectedValue;
                        DateTime fd = DateTime.Parse(txtfromdate.Text);
                        var st = from s in db.EOT_Hour_Shieft_Views
                                 where s.DisplayEmployeeCode == discode && Convert.ToDateTime(s.PunchDate) == fd && s.UnitID == projectid
                                 select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Staff_Category = s.Staff_Category, s.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InH = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.EOT_hour.Value.Hour + ":" + s.EOT_hour.Value.Minute, s.Amount, s.ShieftID, ISL = 0, Status = "", s.PunchCardNo };
                        GridMainView.DataSource = st;
                        GridMainView.DataBind();

                    }
                    else if (RadioButtonList1.SelectedValue == "Employee Code")
                    {
                        string empcode = ComboEmployeeCode.SelectedValue;
                        DateTime fd = DateTime.Parse(txtfromdate.Text);
                        var st = from s in db.EOT_Hour_Shieft_Views
                                 where s.EmployeeCode == empcode && Convert.ToDateTime(s.PunchDate) == fd && s.UnitID == projectid
                                 select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Staff_Category = s.Staff_Category, s.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InH = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.EOT_hour.Value.Hour + ":" + s.EOT_hour.Value.Minute, s.Amount, s.ShieftID, ISL = 0, Status = "", s.PunchCardNo };
                        GridMainView.DataSource = st;
                        GridMainView.DataBind();
                    }

                    else if (RadioButtonList1.SelectedValue == "Department")
                    {
                        string dept = ComboDepartment.SelectedValue;
                        DateTime fd = DateTime.Parse(txtfromdate.Text);
                        var st = from s in db.EOT_Hour_Shieft_Views
                                 where s.Department == dept && Convert.ToDateTime(s.PunchDate) == fd && s.UnitID == projectid
                                 select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Staff_Category = s.Staff_Category, s.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InH = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.EOT_hour.Value.Hour + ":" + s.EOT_hour.Value.Minute, s.Amount, s.ShieftID, ISL = 0, Status = "", s.PunchCardNo };
                        GridMainView.DataSource = st;
                        GridMainView.DataBind();
                    }
                    else if (RadioButtonList1.SelectedValue == "Section")
                    {
                        string section = ComboSection.SelectedValue;
                        DateTime fd = DateTime.Parse(txtfromdate.Text);
                        var st = from s in db.EOT_Hour_Shieft_Views
                                 where s.Section_Info == section && Convert.ToDateTime(s.PunchDate) == fd && s.UnitID == projectid
                                 select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Staff_Category = s.Staff_Category, s.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InH = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.EOT_hour.Value.Hour + ":" + s.EOT_hour.Value.Minute, s.Amount, s.ShieftID, ISL = 0, Status = "", s.PunchCardNo };
                        GridMainView.DataSource = st;
                        GridMainView.DataBind();
                    }
                    else if (RadioButtonList1.SelectedValue == "Date")
                    {
                        db.CommandTimeout = 300;
                        DateTime fd = Convert.ToDateTime(txtfromdate.Text).Date;
                        var st = from s in db.EOT_Hour_Shieft_Views
                                  //where Convert.ToDateTime(s.PunchDate).Year == fd.Year && Convert.ToDateTime(s.PunchDate).Month == fd.Month && Convert.ToDateTime(s.PunchDate).Day == fd.Day && s.UnitID == projectid
                                 where s.PunchDate == fd.ToString("MM/dd/yyyy") && s.UnitID == projectid
                                 //where Convert.ToDateTime(s.PunchDate) == fd && s.UnitID == projectid

                                 orderby s.EmployeeName ascending
                                 select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Staff_Category = s.Staff_Category, s.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InH = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.EOT_hour.Value.Hour + ":" + s.EOT_hour.Value.Minute, s.Amount, s.ShieftID, ISL = 0, Status = "", s.PunchCardNo };
                        GridMainView.DataSource = st.ToList();
                        GridMainView.DataBind();
                    }
                }
            }
            else if (RadioButtonList2.SelectedValue == "Update")
            {
                if (RadioButtonList1.SelectedValue == "Card No")
                {
                    string cardno = txtno.Text;
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where o.PunchCardNo == cardno && s.PunchDate == fd && s.UnitID == projectid
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate= s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID,  s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();

                }
                else if (RadioButtonList1.SelectedValue == "Display Code")
                {
                    string discode = ComboDisplayCode.SelectedValue;
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where o.DisplayEmployeeCode == discode && s.PunchDate == fd && s.UnitID == projectid
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();

                }
                else if (RadioButtonList1.SelectedValue == "Employee Code")
                {
                    string empcode = ComboEmployeeCode.SelectedValue;
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where s.EmployeeCode == empcode && s.PunchDate == fd && s.UnitID == projectid
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();
                }
                else if (RadioButtonList1.SelectedValue == "Department")
                {
                    string dept = ComboDepartment.SelectedValue;
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where o.Department == dept && s.PunchDate == fd && s.UnitID == projectid
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();
                }
                else if (RadioButtonList1.SelectedValue == "Section")
                {
                    string section = ComboSection.SelectedValue;
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where o.Section_Info == section && s.PunchDate == fd && s.UnitID == projectid
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();
                }
                else if (RadioButtonList1.SelectedValue == "Date")
                {
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where s.PunchDate == fd && s.UnitID == projectid 
                             orderby o.EmployeeName ascending
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();
                }
                else if (RadioButtonList1.SelectedValue == "OT Hour >")
                {
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where s.PunchDate.Value.Year == fd.Year &&  s.PunchDate.Value.Month == fd.Month && s.UnitID == projectid  && s.InsertType !="A" && s.OTHourBuffer.Value.Hour >= int.Parse(txtno.Text)
                             orderby o.EmployeeName ascending
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();
                }
            }
            else if (RadioButtonList2.SelectedValue == "Delete")
            {
                if (RadioButtonList1.SelectedValue == "Card No")
                {
                    string cardno = txtno.Text;
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where o.PunchCardNo == cardno && s.InTime.Value.Date == fd && s.UnitID == projectid
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();

                }
                else if (RadioButtonList1.SelectedValue == "Display Code")
                {
                    string discode = ComboDisplayCode.SelectedValue;
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where o.DisplayEmployeeCode == discode && s.InTime.Value.Date == fd && s.UnitID == projectid
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();

                }
                else if (RadioButtonList1.SelectedValue == "Employee Code")
                {
                    string empcode = ComboEmployeeCode.SelectedValue;
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where s.EmployeeCode == empcode && s.InTime == fd && s.UnitID == projectid
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();
                }
                else if (RadioButtonList1.SelectedValue == "Department")
                {
                    string dept = ComboDepartment.SelectedValue;
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where o.Department == dept && s.InTime == fd && s.UnitID == projectid
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();
                }
                else if (RadioButtonList1.SelectedValue == "Section")
                {
                    string section = ComboSection.SelectedValue;
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where o.Section_Info == section && s.InTime == fd && s.UnitID == projectid
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();
                }
                else if (RadioButtonList1.SelectedValue == "Date")
                {
                    DateTime fd = DateTime.Parse(txtfromdate.Text);
                    var st = from s in db.InOut_OT_Tabs
                             join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                             where s.PunchDate == fd && s.UnitID == projectid && s.InsertType == "M"
                             select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, InHA = s.InTime.Value.ToShortTimeString(), OutTimeA = s.OutTime.Value.ToShortTimeString(), Date = s.InTime.Value.ToShortDateString(), InH = s.InTimeBuffer.Value.ToShortTimeString(), OutDate = s.OutTimeBuffer.Value.ToShortDateString(), OutTime = s.OutTimeBuffer.Value.ToShortTimeString(), EOT_hour = s.OTHourBuffer.Value.Hour + ":" + s.OTHourBuffer.Value.Minute, s.ShiftID, s.ISL, Status = "", o.PunchCardNo };
                    GridMainView2.DataSource = st;
                    GridMainView2.DataBind();
                }
            }
            else if (RadioButtonList2.SelectedValue == "Add New")
            {
                GridMainView2.DataSource = "";
                GridMainView2.DataBind();
                GridMainView.DataSource = "";
                GridMainView.DataBind();
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Date can not be blank');", true);
        }
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {

            string employeecode = "", intimeM = "", outtimeM = "", outtimeampm = "", intimeampm = "", punchcardno = ""; DateTime d = DateTime.Now, pdate = DateTime.Now, Lockmonth = DateTime.Now, intime = DateTime.Now, outtime = DateTime.Now, outtimebuffer = DateTime.Now, intimebuffer = DateTime.Now; int isl = 0, shiftid=0, projectid = (int)Session["projectid"], meal = 0, outtimeminute = 0, outhour = 0, inhour = 0, inminute = 0;
            char[] star = { ':' }; char[] spac = { ' ' };


            for (int i = 0; i < GridMainView.Rows.Count; i++)
            {
                CheckBox chbox = ((CheckBox)GridMainView.Rows[i].FindControl("chb1"));
                if (chbox.Checked == true)
                {
                    isl = Convert.ToInt32(GridMainView.Rows[i].Cells[11].Text);
                    shiftid = Convert.ToInt32(GridMainView.Rows[i].Cells[9].Text);
                    employeecode = GridMainView.Rows[i].Cells[2].Text;
                    pdate = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text);
                    punchcardno = GridMainView.Rows[i].Cells[12].Text;
                    string LockStatus = cls.LockedStatus(pdate.Year, pdate.Month);
                    if (LockStatus == "Locked")
                    {
                        GridMainView.Rows[i].Cells[10].Text = "Locked";

                    }
                    else
                    {
                        intimeM = ((TextBox)GridMainView.Rows[i].FindControl("txtinhour")).Text;

                        string[] strArrin = intimeM.Split(spac);
                        intimeM = strArrin[0]; intimeampm = strArrin[1];

                        string[] strArrInT = intimeM.Split(star);
                        inhour = Convert.ToInt32(strArrInT[0]);
                        inminute = Convert.ToInt32(strArrInT[1]);


                        intime = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text + " " + ((TextBox)GridMainView.Rows[i].FindControl("txtinhour")).Text);
                        intimebuffer = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text + " " + ((TextBox)GridMainView.Rows[i].FindControl("txtinhour")).Text);
                        outtime = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text + " " + ((TextBox)GridMainView.Rows[i].FindControl("txtouthour")).Text);
                        outtimebuffer = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text + " " + ((TextBox)GridMainView.Rows[i].FindControl("txtouthour")).Text);

                        outtimeM = ((TextBox)GridMainView.Rows[i].FindControl("txtouthour")).Text;

                        string[] strArr = outtimeM.Split(spac);
                        outtimeM = strArr[0]; outtimeampm = strArr[1];

                        string[] strArr1 = outtimeM.Split(star);
                        outtimeminute = Convert.ToInt32(strArr1[1]);
                        outhour = Convert.ToInt32(strArr1[0]);
                        if (intime != outtime)
                        {
                            if (inminute < 21)
                            {

                                intimebuffer = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text + " " + inhour + ":00 " + intimeampm);
                            }
                            else if (inminute > 44)
                            {
                                inhour = inhour + 1;
                                intimebuffer = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text + " " + inhour + ":00 " + intimeampm);
                            }

                            if (outtimeminute < 21)
                            {
                                if (inhour != outhour)
                                {
                                    outtimebuffer = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text + " " + outhour + ":00 " + outtimeampm);
                                }
                                else
                                {
                                    if (intimeampm != outtimeampm)
                                    {
                                        outtimebuffer = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text + " " + outhour + ":00 " + outtimeampm);
                                    }
                                    else
                                    {
                                        outtimebuffer = intimebuffer;
                                    }
                                }
                            }
                        }
                        else
                        {
                            intimebuffer = intime;
                            outtimebuffer = intime;
                        }
                        if (RadioButtonList2.SelectedValue == "Process")
                        {

                            var stexist = from s in db.InOut_OT_Tabs where s.EmployeeCode == employeecode && s.PunchDate == pdate select s.EmployeeCode;
                            if (stexist.Count() < 1)
                            {
                                var st = new InOut_OT_Tab
                                {
                                    EmployeeCode = employeecode,
                                    PunchDate = pdate,
                                    InTime = intime,
                                    OutTime = outtime,
                                    Remarks = "",
                                    InsertType = "A",
                                    OutTimeBuffer = outtimebuffer,
                                    InTimeBuffer = intimebuffer,
                                    MonthName = DateTime.Parse(pdate.Month + "/1/" + pdate.Year),
                                    UnitID = projectid,
                                    PunchCardNo = punchcardno,
                                    InsertUser = (string)Session["id"],
                                    InsertDate = DateTime.Now,
                                    ShiftID= shiftid,
                                };
                                db.InOut_OT_Tabs.InsertOnSubmit(st);
                                db.SubmitChanges();
                                GridMainView.Rows[i].Cells[10].Text = "Success";
                            }
                            else
                            {
                                GridMainView.Rows[i].Cells[10].Text = "Alredy Exist";
                            }

                        }

                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + "');", true);
        }
    }

    protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
    {
        bool a = ((CheckBox)GridMainView.HeaderRow.FindControl("chkSelectAll")).Checked;
        for (int i = 0; i <= GridMainView.Rows.Count - 1; i++)
        {

            if (a == true)
            {
                ((CheckBox)GridMainView.Rows[i].FindControl("chb1")).Checked = true;
            }
            else if (a == false)
            {
                ((CheckBox)GridMainView.Rows[i].FindControl("chb1")).Checked = false;
            }
        }
    }

    protected void RadioButtonList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridMainView.DataSource = "";
        GridMainView.DataBind();
        GridMainView2.DataSource = "";
        GridMainView2.DataBind();
        if (RadioButtonList2.SelectedValue == "Add New")
        {
            Button2.Visible = false;
            Button3.Visible = false;
            Button4.Visible = false;
            Button5.Visible = false;
            LoadDisplayCodeNew();
            mpe.Show();
        }
        else if (RadioButtonList2.SelectedValue == "Process")
        {
            Button2.Visible = true;
            Button3.Visible = false;
            Button4.Visible = false;
            Button5.Visible = false;
        }
        else if (RadioButtonList2.SelectedValue == "Update")
        {
            Button2.Visible = false;
            Button3.Visible = true;
            Button4.Visible = false;
            Button5.Visible = false;
        }
        else if (RadioButtonList2.SelectedValue == "Delete")
        {
            Button2.Visible = false;
            Button3.Visible = false;
            Button4.Visible = true;
            Button5.Visible = false;
        }
    }
    protected void btnsenditem_Click(object sender, EventArgs e)
    {
        string employeecode = ComboDisplayCodeNew.SelectedValue;
        DateTime pdate = DateTime.Parse(txtpunchdate.Text), intime = DateTime.Parse(txtpunchdate.Text + ' ' + txtintime.Text), outtime = DateTime.Parse(txtpunchdateout.Text + ' ' + txtouttime.Text); int isl = 0, projectid = (int)Session["projectid"];
        string LockStatus = cls.LockedStatus(pdate.Year, pdate.Month);
        if (LockStatus == "Locked")
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('This month is already locked.');", true);
        }
        else
        {
            if (txtuserremarks.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Remarks can not be blank.');", true);
            }
            else
            {
                var stexistProcess = from s in db.InOut_OT_Tabs where s.PunchDate == pdate select s.EmployeeCode;
                if (stexistProcess.Count() > 0)
                {
                    if (employeecode != "")
                    {
                        var stexist = from s in db.InOut_OT_Tabs where s.EmployeeCode == employeecode && s.PunchDate == pdate select s.EmployeeCode;
                        if (stexist.Count() < 1)
                        {
                            char[] star = { ':' }; char[] spac = { ' ' };

                            string intimeM = "", outtimeM = txtouttime.Text, intimeampm = "", outtimeampm = ""; int inhour = 0, inminute = 0, outtimeminute = 0, outhour = 0; DateTime outtimebuffer = DateTime.Now, intimebuffer = DateTime.Now;

                            intimeM = txtintime.Text;

                            string[] strArrin = intimeM.Split(spac);
                            intimeM = strArrin[0]; intimeampm = strArrin[1];

                            string[] strArrInT = intimeM.Split(star);
                            inhour = Convert.ToInt32(strArrInT[0]);
                            inminute = Convert.ToInt32(strArrInT[1]);


                            string[] strArr = outtimeM.Split(spac);
                            outtimeM = strArr[0]; outtimeampm = strArr[1];

                            string[] strArr1 = outtimeM.Split(star);
                            outtimeminute = Convert.ToInt32(strArr1[1]);
                            outhour = Convert.ToInt32(strArr1[0]);

                            intimebuffer = intime;
                            outtimebuffer = outtime;

                            if (inminute < 21)
                            {
                                intimebuffer = Convert.ToDateTime(txtpunchdate.Text + " " + inhour + ":00 " + intimeampm);
                            }
                            else if (inminute > 44)
                            {
                                inhour = inhour + 1;
                                intimebuffer = Convert.ToDateTime(txtpunchdate.Text + " " + inhour + ":00 " + intimeampm);
                            }
                            if (outtimeminute < 21)
                            {
                                outtimebuffer = Convert.ToDateTime(txtpunchdateout.Text + " " + outhour + ":00 " + outtimeampm);
                            }
                            //will be enabled when meal will be managed daily basis
                            //int meal = 0, breakhour = 0;
                            //if (RadioButtonList3.SelectedValue != "Only Meal") { meal = 1; breakhour = 0; }
                            //else if (RadioButtonList3.SelectedValue != "No Meal") { meal = 0; breakhour = 0; }
                            //else { meal = 1; breakhour = 1; }

                            if (intimebuffer > outtimebuffer)
                            {
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Cannot grater inT');", true);
                            }
                            else
                            {
                                var st = new InOut_OT_Tab
                                {
                                    EmployeeCode = employeecode,
                                    PunchDate = pdate,
                                    InTime = intime,
                                    OutTime = outtime,
                                    Remarks = txtuserremarks.Text,
                                    InsertType = "M",
                                    InTimeBuffer = intimebuffer,
                                    OutTimeBuffer = outtimebuffer,
                                    //Meal = meal,
                                    //BreakHour = breakhour,
                                    MonthName = DateTime.Parse(pdate.Month + "/1/" + pdate.Year),
                                    UnitID = projectid,
                                    InsertUser = (string)Session["id"],
                                    InsertDate = DateTime.Now,
                                };
                                db.InOut_OT_Tabs.InsertOnSubmit(st);
                                db.SubmitChanges();
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Success');", true);
                            }
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Already Exist.');", true);
                        }
                        LoadAddedNew();
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Select Employee.');", true);
                    }
            }

                else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Manual Entry can not be allowed before process.');", true);
            }
        }
        }
        mpe.Show();
    }

    void LoadAddedNew()
    {
        int projectid = (int)Session["projectid"];
        if (projectid == 3995)
        {
            var st = from s in db.InOut_OT_Tabs
                     join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                     where s.Remarks != ""
                     orderby s.ISL descending
                     select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Staff_Category = o.Staff_Category, o.EmployeeState, Date = s.InTime.Value.ToShortDateString(), InH = s.InTime.Value.ToShortTimeString(), OutTime = s.OutTime.Value.ToShortTimeString(), EOT_hour = s.OTHour.Value.Hour + ":" + s.OTHour.Value.Minute, s.ISL };
            GridbillsendView.DataSource = st.Take(20);
            GridbillsendView.DataBind();
        }
   
    }

    protected void lkbtntempdelete_Click(object sender, EventArgs e)
    {
        int rowIndex = ((GridViewRow)((sender as Control)).NamingContainer).RowIndex;


        int isl = int.Parse(GridbillsendView.Rows[rowIndex].Cells[0].Text);

        DateTime d = DateTime.Now;
        DateTime monthname = DateTime.Parse(d.Month + "/1/" + d.Year);
        int projectid = (int)Session["projectid"];
        if (projectid == 3995)
        {
            var stdelete = (from s in db.InOut_OT_Tabs where s.ISL == isl select s).First();
            if (stdelete.PunchDate >= monthname)
            {
                db.InOut_OT_Tabs.DeleteOnSubmit(stdelete);
                db.SubmitChanges();
                LoadAddedNew();
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Can not delete previous data.');", true);
            }
        }
        
        mpe.Show();
    }

    protected void GridMainView_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //int i = 0;
        //e.Row.Cells[7].Visible = false;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox lblSerial = (CheckBox)e.Row.FindControl("chb1");
            lblSerial.Text = ((GridMainView.PageIndex * GridMainView.PageSize) + e.Row.RowIndex + 1).ToString();
        }
    }

    protected void Button3_Click(object sender, EventArgs e)
    {
        try
        {
            string employeecode = "", intimeM="", outtimeM = "", outtimewithoutam = "", outtimeampm = "", intimeampm="", IntimeHour = ""; DateTime pdate = DateTime.Now, intime = DateTime.Now, outtime = DateTime.Now, outtimebuffer = DateTime.Now, intimebuffer = DateTime.Now;
            int isl = 0, meal = 0, inminute=0, outtimeminute = 0, outhour = 0, inhour = 0;
            char[] star = { ':' }, spac = { ' ' };
           
            
                for (int i = 0; i < GridMainView2.Rows.Count; i++)
                {
                    CheckBox chbox = ((CheckBox)GridMainView2.Rows[i].FindControl("chb2"));
                    if (chbox.Checked == true)
                    {
                        isl = Convert.ToInt32(GridMainView2.Rows[i].Cells[15].Text);
                        employeecode = GridMainView2.Rows[i].Cells[2].Text;

                        intimeM = ((TextBox)GridMainView2.Rows[i].FindControl("txtinhour2")).Text;

                        string[] strArrin = intimeM.Split(spac);
                        intimeM = strArrin[0]; intimeampm = strArrin[1];

                        string[] strArrInT = intimeM.Split(star);
                        inhour = Convert.ToInt32(strArrInT[0]);
                        inminute = Convert.ToInt32(strArrInT[1]);


                        pdate = Convert.ToDateTime(GridMainView2.Rows[i].Cells[8].Text);
                        intime = Convert.ToDateTime(GridMainView2.Rows[i].Cells[8].Text + " " + ((TextBox)GridMainView2.Rows[i].FindControl("txtinhourA")).Text);
                        intimebuffer = Convert.ToDateTime(GridMainView2.Rows[i].Cells[8].Text + " " + ((TextBox)GridMainView2.Rows[i].FindControl("txtinhour2")).Text);
                        outtime = Convert.ToDateTime(GridMainView2.Rows[i].Cells[8].Text + " " + ((TextBox)GridMainView2.Rows[i].FindControl("txtouthourA")).Text);
                        outtimebuffer = Convert.ToDateTime(((TextBox)GridMainView2.Rows[i].FindControl("txtoutdate")).Text + " " + ((TextBox)GridMainView2.Rows[i].FindControl("txtouthour2")).Text);
                        outtimeM = ((TextBox)GridMainView2.Rows[i].FindControl("txtouthour2")).Text;
                    string LockStatus = cls.LockedStatus(pdate.Year,pdate.Month);
                    if (LockStatus == "Locked")
                    {
                        GridMainView2.Rows[i].Cells[13].Text = "Locked";

                    }
                    else
                    {

                        string[] strArr = outtimeM.Split(spac);
                        outtimewithoutam = strArr[0];
                        outtimeampm = strArr[1];
                        string[] strArr1 = outtimewithoutam.Split(star);
                        outhour = Convert.ToInt32(strArr1[0]); outtimeminute = Convert.ToInt32(strArr1[1]);

                        if (inminute < 21)
                        {
                            intimebuffer = Convert.ToDateTime(GridMainView2.Rows[i].Cells[8].Text + " " + inhour + ":00 " + intimeampm);
                        }
                        else if (inminute > 44)
                        {
                            inhour = inhour + 1;
                            intimebuffer = Convert.ToDateTime(GridMainView2.Rows[i].Cells[8].Text + " " + inhour + ":00 " + intimeampm);
                        }
                        if (outtimeminute < 21)
                        {
                            if (inhour != outhour)
                            {
                                outtimebuffer = Convert.ToDateTime(((TextBox)GridMainView2.Rows[i].FindControl("txtoutdate")).Text + " " + outhour + ":00 " + outtimeampm);
                            }
                            else
                            {
                                if (intimeampm != outtimeampm)
                                {
                                    outtimebuffer = Convert.ToDateTime(((TextBox)GridMainView2.Rows[i].FindControl("txtoutdate")).Text + " " + outhour + ":00 " + outtimeampm);
                                }
                                else
                                {
                                    outtimebuffer = intimebuffer;
                                }
                            }
                        }
                        if (RadioButtonList2.SelectedValue == "Update")
                        {
                            if (intimebuffer > outtimebuffer)
                            {
                                GridMainView2.Rows[i].Cells[14].Text = "Cannot grater inT";
                            }
                            else
                            {
                                var stexist = from s in db.InOut_OT_Tabs where s.ISL == isl select s.EmployeeCode;
                                if (stexist.Count() > 0)
                                {
                                    var stupdate = (from s in db.InOut_OT_Tabs where s.ISL == isl select s).First();
                                    if (stupdate.InsertType != "M")
                                    {
                                        //stupdate.PunchDate = pdate;
                                        //stupdate.InTime = intime;
                                        //stupdate.OutTime = outtime;
                                        stupdate.Remarks = "";
                                        stupdate.InsertType = "Change";
                                        stupdate.InTimeBuffer = intimebuffer;
                                        stupdate.OutTimeBuffer = outtimebuffer;
                                        stupdate.UpdateUser = (string)Session["id"];
                                        stupdate.UpdateDate = DateTime.Now;
                                        db.SubmitChanges();
                                        GridMainView2.Rows[i].Cells[14].Text = "Success";
                                    }
                                    else
                                    {
                                        GridMainView2.Rows[i].Cells[14].Text = "Failed";
                                    }
                                }
                                else
                                {
                                    GridMainView2.Rows[i].Cells[14].Text = "Failed";
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + "');", true);
        }
    }

    protected void chkSelectAll2_CheckedChanged(object sender, EventArgs e)
    {
        bool a = ((CheckBox)GridMainView2.HeaderRow.FindControl("chkSelectAll2")).Checked;
        for (int i = 0; i <= GridMainView2.Rows.Count - 1; i++)
        {

            if (a == true)
            {
                ((CheckBox)GridMainView2.Rows[i].FindControl("chb2")).Checked = true;
            }
            else if (a == false)
            {
                ((CheckBox)GridMainView2.Rows[i].FindControl("chb2")).Checked = false;
            }
        }
    }

    protected void GridMainView2_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //int i = 0;
        //e.Row.Cells[7].Visible = false;
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            CheckBox lblSerial = (CheckBox)e.Row.FindControl("chb2");
            lblSerial.Text = ((GridMainView2.PageIndex * GridMainView2.PageSize) + e.Row.RowIndex + 1).ToString();
        }
    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        try
        {
            string employeecode = ""; DateTime pdate = DateTime.Now, intime = DateTime.Now, outtime = DateTime.Now; int isl = 0, projectid = (int)Session["projectid"];

            for (int i = 0; i < GridMainView2.Rows.Count; i++)
            {
                CheckBox chbox = ((CheckBox)GridMainView2.Rows[i].FindControl("chb2"));
                if (chbox.Checked == true)
                {
                    pdate = Convert.ToDateTime(GridMainView2.Rows[i].Cells[8].Text);
                    DateTime d = DateTime.Now;
                    isl = Convert.ToInt32(GridMainView2.Rows[i].Cells[15].Text);
                    if (RadioButtonList2.SelectedValue == "Delete")
                    {
                        string LockStatus = cls.LockedStatus(pdate.Year, pdate.Month);
                        if (LockStatus == "Locked")
                        {
                            GridMainView2.Rows[i].Cells[14].Text = "Locked";

                        }
                        else
                        {
                            if (projectid == 3995)
                            {
                                //var stdatecheck = from s in db.InOut_OT_Tabs where s.EmployeeCode == employeecode && s.ISL==isl select s.EmployeeCode; // && s.PunchDate <= pdate.AddDays(+2)
                                //if (stdatecheck.Count() < 1)
                                //{
                                var stexist = from s in db.InOut_OT_Tabs where s.InsertType == "M" && s.ISL == isl && s.PunchDate.Value.Year == pdate.Year && s.PunchDate.Value.Month == pdate.Month select s.EmployeeCode;
                                if (stexist.Count() > 0)
                                {
                                    var stdelete = (from s in db.InOut_OT_Tabs where s.InsertType == "M" && s.ISL == isl select s).First();
                                    db.InOut_OT_Tabs.DeleteOnSubmit(stdelete);

                                    db.SubmitChanges();
                                    GridMainView2.Rows[i].Cells[13].Text = "Deleted";
                                }
                                else
                                {
                                    GridMainView2.Rows[i].Cells[14].Text = "Failed";
                                }
                                //}
                                //else
                                //{
                                //    GridMainView.Rows[i].Cells[9].Text = "Update Time Expired.";
                                //}
                            }
                        }

                    }
                }

            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + "');", true);
        }
    }
  

    protected void Button5_Click(object sender, EventArgs e)
    {
        /*try
        {
            string employeecode = "", outtimeM = "", outtimewithoutam = "", outtimeampm = "", IntimeHour = ""; DateTime pdate = DateTime.Now, intime = DateTime.Now, outtime = DateTime.Now, outtimebuffer=DateTime.Now;
            int isl = 0, projectid = (int)Session["projectid"], meal = 0, outtimeminute = 0, outhour = 0, inhour = 0;
            char[] star = { ':' }, spac = { ' ' };
            string LockStatus = cls.LockedStatus(); 
            if (LockStatus == "Locked")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('This month is already locked.');", true);
            }
            else
            {
                for (int i = 0; i < GridMainView2.Rows.Count; i++)
                {
                    CheckBox chbox = ((CheckBox)GridMainView2.Rows[i].FindControl("chb2"));
                    if (chbox.Checked == true)
                    {
                        isl = Convert.ToInt32(GridMainView2.Rows[i].Cells[11].Text);
                        employeecode = GridMainView2.Rows[i].Cells[2].Text;

                        IntimeHour = ((TextBox)GridMainView2.Rows[i].FindControl("txtinhour2")).Text;

                        string[] strArrIn = IntimeHour.Split(star);
                        inhour = Convert.ToInt32(strArrIn[0]);

                        pdate = Convert.ToDateTime(GridMainView2.Rows[i].Cells[6].Text);
                        intime = Convert.ToDateTime(GridMainView2.Rows[i].Cells[6].Text + " " + ((TextBox)GridMainView2.Rows[i].FindControl("txtinhour2")).Text);
                        outtime = Convert.ToDateTime(GridMainView2.Rows[i].Cells[6].Text + " " + ((TextBox)GridMainView2.Rows[i].FindControl("txtouthour2")).Text);

                        outtimebuffer = Convert.ToDateTime(GridMainView2.Rows[i].Cells[6].Text + " " + ((TextBox)GridMainView2.Rows[i].FindControl("txtouthour2")).Text);
                        outtimeM = ((TextBox)GridMainView2.Rows[i].FindControl("txtouthour2")).Text;
                        string[] strArr = outtimeM.Split(spac);
                        outtimewithoutam = strArr[0];
                        outtimeampm = strArr[1];
                        string[] strArr1 = outtimewithoutam.Split(star);
                        outhour = Convert.ToInt32(strArr1[0]); outtimeminute = Convert.ToInt32(strArr1[1]);
                        if (outtimeminute < 20)
                        {
                            if (inhour != outhour)
                            {
                                outtimebuffer = Convert.ToDateTime(GridMainView2.Rows[i].Cells[6].Text + " " + outhour + ":00 " + outtimeampm);
                            }
                            else
                            {
                                outtimebuffer = intime;
                            }
                        }

                        if (RadioButtonList2.SelectedValue == "Update")
                        {
                            if (projectid == 3995)
                            {
                                //var stdatecheck = from s in db.InOut_OT_Tabs where s.EmployeeCode == employeecode && s.ISL==isl select s.EmployeeCode; // && s.PunchDate <= pdate.AddDays(+2)
                                //if (stdatecheck.Count() < 1)
                                //{
                                var stexist = from s in db.InOut_OT_Tabs where s.ISL == isl select s.EmployeeCode;
                                if (stexist.Count() > 0)
                                {
                                    var stupdate = (from s in db.InOut_OT_Tabs where s.ISL == isl select s).First();
                                    if (stupdate.InsertType != "M")
                                    {
                                        stupdate.PunchDate = pdate;
                                        stupdate.InTime = intime;
                                        stupdate.Remarks = "round";
                                        stupdate.OutTimeBuffer = outtimebuffer;
                                        db.SubmitChanges();
                                        GridMainView2.Rows[i].Cells[10].Text = "Success";
                                    }

                                    else
                                    {
                                        GridMainView2.Rows[i].Cells[10].Text = "Failed";
                                    }
                                }
                                else
                                {
                                    GridMainView2.Rows[i].Cells[10].Text = "Failed";
                                }
                                //}
                                //else
                                //{
                                //    GridMainView.Rows[i].Cells[9].Text = "Update Time Expired.";
                                //}
                            }
                           
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + "');", true);
        }*/
    }

    protected void txtpunchdate_TextChanged(object sender, EventArgs e)
    {
        txtpunchdateout.Text = txtpunchdate.Text;
        mpe.Show();
    }
}

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_Emp_ShieftSetup_Form : System.Web.UI.Page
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
                    LoadShieftInfo();
                    LoadDisplayCode();
                    lblno.Visible = true;
                    lblno.Text = "Display Code";
                    txtno.Visible = false;
                    ComboDisplayCode.Visible = true;
                    ComboEmployeeCode.Visible = false;
                    ComboSection.Visible = false;
                    ComboDepartment.Visible = false;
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
    void LoadShieftInfo()
    {
        SqlCommand cmd = null;
        cmd = new SqlCommand("SELECT distinct s.ShieftID, s.ShieftName +' # '+ Format(s.SStartTime, 'hh:mm:ss')  +' ~ '+  Format(s.SEndTime, 'hh:mm:ss') +' ~ '+ Convert(varchar(3),s.WorkingHour) as Descrip from Shieft_Info_Tab s  order by s.ShieftID", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            DropShift.DataSource = dt;
            DropShift.DataTextField = "Descrip";
            DropShift.DataValueField = "ShieftID";
            DropShift.DataBind();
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

        cmd = new SqlCommand("SELECT distinct s.DisplayEmployeeCode from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' and   s.UnitID = '" + projectid + "' order by s.DisplayEmployeeCode", con);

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
        cmd = new SqlCommand("SELECT distinct  s.EmployeeCode from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' and   s.UnitID = '" + projectid + "' order by s.EmployeeCode", con);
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
        cmd = new SqlCommand("SELECT distinct  s.Department from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' and   s.UnitID = '" + projectid + "' order by s.Department", con);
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
        cmd = new SqlCommand("SELECT distinct  s.[Section Info] as Section  from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' and   s.UnitID = '" + projectid + "' order by s.[Section Info] ", con);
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
        
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            string employeecode = "", lineinfo = ""; DateTime d = DateTime.Now;
            int Shieftid = int.Parse(DropShift.SelectedValue);

            for (int i = 0; i < GridMainView.Rows.Count; i++)
            {
                CheckBox chbox = ((CheckBox)GridMainView.Rows[i].FindControl("chb1"));
                if (chbox.Checked == true)
                {
                    employeecode = GridMainView.Rows[i].Cells[2].Text;
                    lineinfo = GridMainView.Rows[i].Cells[2].Text;
                    var stexist = from s in db.EmployeeShieftDefine_Tabs where s.EmployeeCode == employeecode select s.EmployeeCode;
                    if (stexist.Count() > 0)
                    {
                        var stupdate = (from s in db.EmployeeShieftDefine_Tabs where s.EmployeeCode == employeecode select s).First();
                        stupdate.ShieftID = Shieftid;
                        stupdate.UserName = (string)Session["id"];
                        stupdate.InsertDate = d;
                        var st = new EmployeeShieftHistory_Tab
                        {
                            EmployeeCode = employeecode,
                            ShieftID = Shieftid,
                            UserName = (string)Session["id"],
                            InsertDate = d,
                        };
                        db.EmployeeShieftHistory_Tabs.InsertOnSubmit(st);
                        db.SubmitChanges();
                        GridMainView.Rows[i].Cells[9].Text = "Success";
                    }
                    else
                    {
                        var sthistory = new EmployeeShieftHistory_Tab
                        {
                            EmployeeCode = employeecode,
                            ShieftID = Shieftid,
                            UserName = (string)Session["id"],
                            InsertDate = d,
                        };
                        db.EmployeeShieftHistory_Tabs.InsertOnSubmit(sthistory);
                        var st = new EmployeeShieftDefine_Tab
                        {
                            EmployeeCode = employeecode,
                            ShieftID = Shieftid,
                            UserName = (string)Session["id"],
                            InsertDate = d,
                            Line_Info = lineinfo,
                        };
                        db.EmployeeShieftDefine_Tabs.InsertOnSubmit(st);
                        db.SubmitChanges();
                        GridMainView.Rows[i].Cells[9].Text = "Success";
                    }

                }
            }

        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + "');", true);
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        if (RadioButtonList2.SelectedValue == "New")
        {
            int projectid = (int)Session["projectid"];
            SqlCommand cmd = null;

            cmd = new SqlCommand("select s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section_Info=s.[Section Info], '' as ShieftName, '' as SStartTime, '' as SEndTime , s.PunchCardNo, '' as Status from EmployeePIMS_Info_View s where Not EXISTS( select distinct o.EmployeeCode from  EmployeeShieftDefine_Tab o where o.EmployeeCode = s.EmployeeCode) and s.UnitID='" + projectid+"'", con);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            GridMainView.DataSource = dt;
            GridMainView.DataBind();
        }
        else
        {
            if (RadioButtonList1.SelectedValue == "Card No")
            {
                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         where s.PunchCardNo == txtno.Text
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.ShieftName, SStartTime = $"{s.SStartTime:MM/dd/yyyy hh-mm tt}", SEndTime = $"{s.SEndTime:MM/dd/yyyy hh-mm tt}", s.PunchCardNo, Status = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Display Code")
            {
                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         where s.DisplayEmployeeCode == ComboDisplayCode.SelectedValue
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.ShieftName, SStartTime = $"{s.SStartTime:MM/dd/yyyy hh-mm tt}", SEndTime = $"{s.SEndTime:MM/dd/yyyy hh-mm tt}", s.PunchCardNo, Status = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Employee Code")
            {
                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         where s.EmployeeCode == ComboEmployeeCode.SelectedValue
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.ShieftName, SStartTime = $"{s.SStartTime:MM/dd/yyyy hh-mm tt}", SEndTime = $"{s.SEndTime:MM/dd/yyyy hh-mm tt}", s.PunchCardNo, Status = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Department")
            {
                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         where s.Department == ComboDepartment.SelectedValue
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.ShieftName, SStartTime = $"{s.SStartTime:MM/dd/yyyy hh-mm tt}", SEndTime = $"{s.SEndTime:MM/dd/yyyy hh-mm tt}", s.PunchCardNo, Status = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Setion")
            {
                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         where s.Section_Info == ComboSection.SelectedValue
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.ShieftName, SStartTime = $"{s.SStartTime:MM/dd/yyyy hh-mm tt}", SEndTime = $"{s.SEndTime:MM/dd/yyyy hh-mm tt}", s.PunchCardNo, Status = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            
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

    protected void LinkButton1_Click(object sender, EventArgs e)
    {
        int projectid = (int)Session["projectid"];
        SqlCommand cmd = null;

        cmd = new SqlCommand("select o.EmployeeCode, o.DisplayEmployeeCode,o.EmployeeName,o.Department,o.[Section Info] from EmployeePIMS_Info_View o where Not EXISTS( select distinct s.EmployeeCode from  EmployeeShieftDefine_Tab s where s.EmployeeCode = o.EmployeeCode) and o.UnitID=3995", con);

        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        GridView1.DataSource = dt;
        GridView1.DataBind();
    }



    protected void RadioButtonList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList2.SelectedValue == "New")
        {
            RadioButtonList1.Visible = false;
            ComboDisplayCode.Visible = false;
            txtno.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboDepartment.Visible = false;
            ComboSection.Visible = false;
            lblno.Text = "";
        }
        else
        {
            RadioButtonList1.Visible = true;
        }
    }

    protected void linkbtnline_Click(object sender, EventArgs e)
    {
        for (int i=0; i< GridMainView.Rows.Count; i++)
        {
            ((DropDownList)GridMainView.Rows[i].FindControl("DropLine1")).SelectedValue = DropLine.SelectedValue;
        }
    }
}
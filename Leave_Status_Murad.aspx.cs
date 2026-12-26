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

public partial class Leave_Status_Murad : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblno.Visible = true;
            lblno.Text = "Designation";
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboDepartment.Visible = false;
            ComboDesignation.Visible = true;
            //Button1.Visible = false;
            LoadDesignation();
        }
    }
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString());
    void LoadDesignation()
    {
        SqlCommand cmd = null;
        cmd = new SqlCommand("SELECT distinct  s.Designation from EmployeePIMS_Salary_Deltex_View s order by s.Designation", con);
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {
            ComboDesignation.DataSource = dt;
            ComboDesignation.DataTextField = "Designation";
            ComboDesignation.DataValueField = "Designation";
            ComboDesignation.DataBind();
        }
    }
    void Loaddisplaycode()
    {
        SqlCommand cmd = null;
        cmd = new SqlCommand("SELECT distinct  s.DisplayEmployeeCode from EmployeePIMS_Salary_Deltex_View s order by s.DisplayEmployeeCode", con);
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
    void Loademployeecode()
    {
        SqlCommand cmd = null;
        cmd = new SqlCommand("SELECT distinct  s.EmployeeCode from EmployeePIMS_Salary_Deltex_View s order by s.EmployeeCode", con);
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
    void Loaddepartment()
    {
        SqlCommand cmd = null;
        cmd = new SqlCommand("SELECT distinct  s.Department from EmployeePIMS_Salary_Deltex_View s order by s.Department", con);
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
    DataClassesDataContext db = new DataClassesDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (RadioButtonListtype.SelectedValue == "Leave")
        {
            if (ComboDesignation.SelectedValue != "")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
                var st = from s in db.Employee_PIMS_Leaved_View_Murads
                         where s.Designation == ComboDesignation.SelectedValue && s.FromDate >= fd && s.ToDate <= td
                         select new { s.Unit, s.EmployeeCode, s.EmployeeName, s.Department, s.Designation, s.LeaveType, FromDate = s.FromDate.Value.ToShortDateString(), s.ToDate, LeaveDays = Convert.ToInt32(s.LeaveDays) };

                //GridMainView2.DataSource = st;
                //GridMainView2.DataBind();
                GridView gv = new GridView();
                gv.DataSource = st;
                gv.DataBind();

                DataTable dt = new DataTable("EMP");
                dt.Columns.Add("Unit", typeof(string));
                dt.Columns.Add("EmployeeCode", typeof(string));
                dt.Columns.Add("EmployeeName", typeof(string));
                dt.Columns.Add("Department", typeof(string));
                dt.Columns.Add("Designation", typeof(string));
                dt.Columns.Add("LeaveType", typeof(string));
                dt.Columns.Add("FromDate", typeof(string));
                dt.Columns.Add("ToDate", typeof(string));
                dt.Columns.Add("LeaveDays", typeof(int));

                double LeaveDays = 0; string Unit = "", EmployeeCode = "", EmployeeName = "", Department = "", Designation = "", LeaveType = ""; DateTime FromDate = DateTime.Now, ToDate = DateTime.Now;

                for (int i = 0; i < gv.Rows.Count; i++)
                {
                    Unit = gv.Rows[i].Cells[0].Text;
                    EmployeeCode = gv.Rows[i].Cells[1].Text;
                    EmployeeName = gv.Rows[i].Cells[2].Text;
                    Department = gv.Rows[i].Cells[3].Text;
                    Designation = gv.Rows[i].Cells[4].Text;
                    LeaveType = gv.Rows[i].Cells[5].Text;
                    FromDate = Convert.ToDateTime(gv.Rows[i].Cells[6].Text);
                    ToDate = Convert.ToDateTime(gv.Rows[i].Cells[7].Text);
                    LeaveDays = Convert.ToInt32(gv.Rows[i].Cells[8].Text);

                    for (int j = 0; j < LeaveDays; j++)
                    {

                        DataRow newRow = dt.NewRow();
                        newRow["Unit"] = Unit;
                        newRow["EmployeeCode"] = EmployeeCode;
                        newRow["EmployeeName"] = EmployeeName;
                        newRow["Department"] = Department;
                        newRow["Designation"] = Designation;
                        newRow["LeaveType"] = LeaveType;
                        newRow["FromDate"] = FromDate;
                        newRow["ToDate"] = FromDate;
                        newRow["LeaveDays"] = 1;
                        dt.Rows.Add(newRow);
                        FromDate = FromDate.AddDays(1);
                    }

                }
                GridMainView2.DataSource = dt;
                GridMainView2.DataBind();
            }
            else if (ComboDisplayCode.SelectedValue != "")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
                var st = from s in db.Employee_PIMS_Leaved_View_Murads
                         where s.DisplayEmployeeCode == ComboDisplayCode.SelectedValue && s.FromDate >= fd && s.ToDate <= td
                         select new { s.Unit, s.EmployeeCode, s.EmployeeName, s.Department, s.Designation, s.LeaveType, FromDate = s.FromDate.Value.ToShortDateString(), s.ToDate, LeaveDays = Convert.ToInt32(s.LeaveDays) };

                //GridMainView2.DataSource = st;
                //GridMainView2.DataBind();
                GridView gv = new GridView();
                gv.DataSource = st;
                gv.DataBind();

                DataTable dt = new DataTable("EMP");
                dt.Columns.Add("Unit", typeof(string));
                dt.Columns.Add("EmployeeCode", typeof(string));
                dt.Columns.Add("EmployeeName", typeof(string));
                dt.Columns.Add("Department", typeof(string));
                dt.Columns.Add("Designation", typeof(string));
                dt.Columns.Add("LeaveType", typeof(string));
                dt.Columns.Add("FromDate", typeof(string));
                dt.Columns.Add("ToDate", typeof(string));
                dt.Columns.Add("LeaveDays", typeof(int));

                double LeaveDays = 0; string Unit = "", EmployeeCode = "", EmployeeName = "", Department = "", Designation = "", LeaveType = ""; DateTime FromDate = DateTime.Now, ToDate = DateTime.Now;

                for (int i = 0; i < gv.Rows.Count; i++)
                {
                    Unit = gv.Rows[i].Cells[0].Text;
                    EmployeeCode = gv.Rows[i].Cells[1].Text;
                    EmployeeName = gv.Rows[i].Cells[2].Text;
                    Department = gv.Rows[i].Cells[3].Text;
                    Designation = gv.Rows[i].Cells[4].Text;
                    LeaveType = gv.Rows[i].Cells[5].Text;
                    FromDate = Convert.ToDateTime(gv.Rows[i].Cells[6].Text);
                    ToDate = Convert.ToDateTime(gv.Rows[i].Cells[7].Text);
                    LeaveDays = Convert.ToInt32(gv.Rows[i].Cells[8].Text);

                    for (int j = 0; j < LeaveDays; j++)
                    {

                        DataRow newRow = dt.NewRow();
                        newRow["Unit"] = Unit;
                        newRow["EmployeeCode"] = EmployeeCode;
                        newRow["EmployeeName"] = EmployeeName;
                        newRow["Department"] = Department;
                        newRow["Designation"] = Designation;
                        newRow["LeaveType"] = LeaveType;
                        newRow["FromDate"] = FromDate;
                        newRow["ToDate"] = FromDate;
                        newRow["LeaveDays"] = 1;
                        dt.Rows.Add(newRow);
                        FromDate = FromDate.AddDays(1);
                    }

                }
                GridMainView2.DataSource = dt;
                GridMainView2.DataBind();
            }
            else if (ComboEmployeeCode.SelectedValue != "")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
                var st = from s in db.Employee_PIMS_Leaved_View_Murads
                         where s.EmployeeCode == ComboEmployeeCode.SelectedValue && s.FromDate >= fd && s.ToDate <= td
                         select new { s.Unit, s.EmployeeCode, s.EmployeeName, s.Department, s.Designation, s.LeaveType, FromDate = s.FromDate.Value.ToShortDateString(), s.ToDate, LeaveDays = Convert.ToInt32(s.LeaveDays) };

                //GridMainView2.DataSource = st;
                //GridMainView2.DataBind();
                GridView gv = new GridView();
                gv.DataSource = st;
                gv.DataBind();

                DataTable dt = new DataTable("EMP");
                dt.Columns.Add("Unit", typeof(string));
                dt.Columns.Add("EmployeeCode", typeof(string));
                dt.Columns.Add("EmployeeName", typeof(string));
                dt.Columns.Add("Department", typeof(string));
                dt.Columns.Add("Designation", typeof(string));
                dt.Columns.Add("LeaveType", typeof(string));
                dt.Columns.Add("FromDate", typeof(string));
                dt.Columns.Add("ToDate", typeof(string));
                dt.Columns.Add("LeaveDays", typeof(int));

                double LeaveDays = 0; string Unit = "", EmployeeCode = "", EmployeeName = "", Department = "", Designation = "", LeaveType = ""; DateTime FromDate = DateTime.Now, ToDate = DateTime.Now;

                for (int i = 0; i < gv.Rows.Count; i++)
                {
                    Unit = gv.Rows[i].Cells[0].Text;
                    EmployeeCode = gv.Rows[i].Cells[1].Text;
                    EmployeeName = gv.Rows[i].Cells[2].Text;
                    Department = gv.Rows[i].Cells[3].Text;
                    Designation = gv.Rows[i].Cells[4].Text;
                    LeaveType = gv.Rows[i].Cells[5].Text;
                    FromDate = Convert.ToDateTime(gv.Rows[i].Cells[6].Text);
                    ToDate = Convert.ToDateTime(gv.Rows[i].Cells[7].Text);
                    LeaveDays = Convert.ToInt32(gv.Rows[i].Cells[8].Text);

                    for (int j = 0; j < LeaveDays; j++)
                    {

                        DataRow newRow = dt.NewRow();
                        newRow["Unit"] = Unit;
                        newRow["EmployeeCode"] = EmployeeCode;
                        newRow["EmployeeName"] = EmployeeName;
                        newRow["Department"] = Department;
                        newRow["Designation"] = Designation;
                        newRow["LeaveType"] = LeaveType;
                        newRow["FromDate"] = FromDate;
                        newRow["ToDate"] = FromDate;
                        newRow["LeaveDays"] = 1;
                        dt.Rows.Add(newRow);
                        FromDate = FromDate.AddDays(1);
                    }

                }
                GridMainView2.DataSource = dt;
                GridMainView2.DataBind();
            }
            else if (ComboDepartment.SelectedValue != "")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
                var st = from s in db.Employee_PIMS_Leaved_View_Murads
                         where s.Department == ComboDepartment.SelectedValue && s.FromDate >= fd && s.ToDate <= td
                         select new { s.Unit, s.EmployeeCode, s.EmployeeName, s.Department, s.Designation, s.LeaveType, FromDate = s.FromDate.Value.ToShortDateString(), s.ToDate, LeaveDays = Convert.ToInt32(s.LeaveDays) };

                //GridMainView2.DataSource = st;
                //GridMainView2.DataBind();
                GridView gv = new GridView();
                gv.DataSource = st;
                gv.DataBind();

                DataTable dt = new DataTable("EMP");
                dt.Columns.Add("Unit", typeof(string));
                dt.Columns.Add("EmployeeCode", typeof(string));
                dt.Columns.Add("EmployeeName", typeof(string));
                dt.Columns.Add("Department", typeof(string));
                dt.Columns.Add("Designation", typeof(string));
                dt.Columns.Add("LeaveType", typeof(string));
                dt.Columns.Add("FromDate", typeof(string));
                dt.Columns.Add("ToDate", typeof(string));
                dt.Columns.Add("LeaveDays", typeof(int));

                double LeaveDays = 0; string Unit = "", EmployeeCode = "", EmployeeName = "", Department = "", Designation = "", LeaveType = ""; DateTime FromDate = DateTime.Now, ToDate = DateTime.Now;

                for (int i = 0; i < gv.Rows.Count; i++)
                {
                    Unit = gv.Rows[i].Cells[0].Text;
                    EmployeeCode = gv.Rows[i].Cells[1].Text;
                    EmployeeName = gv.Rows[i].Cells[2].Text;
                    Department = gv.Rows[i].Cells[3].Text;
                    Designation = gv.Rows[i].Cells[4].Text;
                    LeaveType = gv.Rows[i].Cells[5].Text;
                    FromDate = Convert.ToDateTime(gv.Rows[i].Cells[6].Text);
                    ToDate = Convert.ToDateTime(gv.Rows[i].Cells[7].Text);
                    LeaveDays = Convert.ToInt32(gv.Rows[i].Cells[8].Text);

                    for (int j = 0; j < LeaveDays; j++)
                    {

                        DataRow newRow = dt.NewRow();
                        newRow["Unit"] = Unit;
                        newRow["EmployeeCode"] = EmployeeCode;
                        newRow["EmployeeName"] = EmployeeName;
                        newRow["Department"] = Department;
                        newRow["Designation"] = Designation;
                        newRow["LeaveType"] = LeaveType;
                        newRow["FromDate"] = FromDate;
                        newRow["ToDate"] = FromDate;
                        newRow["LeaveDays"] = 1;
                        dt.Rows.Add(newRow);
                        FromDate = FromDate.AddDays(1);
                    }

                }
                GridMainView2.DataSource = dt;
                GridMainView2.DataBind();
            }
            else
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
                var st = from s in db.Employee_PIMS_Leaved_View_Murads
                         where s.FromDate >= fd && s.ToDate <= td
                         select new { s.Unit, s.EmployeeCode, s.EmployeeName, s.Department, s.Designation, s.LeaveType, FromDate = s.FromDate.Value.ToShortDateString(), s.ToDate, LeaveDays = Convert.ToInt32(s.LeaveDays) };

                //GridMainView2.DataSource = st;
                //GridMainView2.DataBind();
                GridView gv = new GridView();
                gv.DataSource = st;
                gv.DataBind();

                DataTable dt = new DataTable("EMP");
                dt.Columns.Add("Unit", typeof(string));
                dt.Columns.Add("EmployeeCode", typeof(string));
                dt.Columns.Add("EmployeeName", typeof(string));
                dt.Columns.Add("Department", typeof(string));
                dt.Columns.Add("Designation", typeof(string));
                dt.Columns.Add("LeaveType", typeof(string));
                dt.Columns.Add("FromDate", typeof(string));
                dt.Columns.Add("ToDate", typeof(string));
                dt.Columns.Add("LeaveDays", typeof(int));

                double LeaveDays = 0; string Unit = "", EmployeeCode = "", EmployeeName = "", Department = "", Designation = "", LeaveType = ""; DateTime FromDate = DateTime.Now, ToDate = DateTime.Now;

                for (int i = 0; i < gv.Rows.Count; i++)
                {
                    Unit = gv.Rows[i].Cells[0].Text;
                    EmployeeCode = gv.Rows[i].Cells[1].Text;
                    EmployeeName = gv.Rows[i].Cells[2].Text;
                    Department = gv.Rows[i].Cells[3].Text;
                    Designation = gv.Rows[i].Cells[4].Text;
                    LeaveType = gv.Rows[i].Cells[5].Text;
                    FromDate = Convert.ToDateTime(gv.Rows[i].Cells[6].Text);
                    ToDate = Convert.ToDateTime(gv.Rows[i].Cells[7].Text);
                    LeaveDays = Convert.ToInt32(gv.Rows[i].Cells[8].Text);

                    for (int j = 0; j < LeaveDays; j++)
                    {

                        DataRow newRow = dt.NewRow();
                        newRow["Unit"] = Unit;
                        newRow["EmployeeCode"] = EmployeeCode;
                        newRow["EmployeeName"] = EmployeeName;
                        newRow["Department"] = Department;
                        newRow["Designation"] = Designation;
                        newRow["LeaveType"] = LeaveType;
                        newRow["FromDate"] = FromDate;
                        newRow["ToDate"] = FromDate;
                        newRow["LeaveDays"] = 1;
                        dt.Rows.Add(newRow);
                        FromDate = FromDate.AddDays(1);
                    }

                }
                GridMainView2.DataSource = dt;
                GridMainView2.DataBind();
            }
        }
        else
        {
            if (RadioButtonList1.SelectedValue == "Display Code")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
                var st = from s in db.Employee_PIMS_Indication_View_Murads
                         where s.DisplayEmployeeCode== ComboDisplayCode.SelectedValue && s.WorkDate >= fd && s.WorkDate <= td
                         select new { s.Unit, s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, s.Designation, s.WorkDate, s.ApprovedPTime,s.PunchType,s.IsManual, Msg = "", s.ShiftID,s.ShiftType };

                GridMainView.DataSource = st;
                GridMainView.DataBind();

            }
            else if (RadioButtonList1.SelectedValue == "Employee Code")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
                var st = from s in db.Employee_PIMS_Indication_View_Murads
                         where s.EmployeeCode == ComboDisplayCode.SelectedValue && s.WorkDate >= fd && s.WorkDate <= td
                         select new { s.Unit, s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, s.Designation, s.WorkDate, s.ApprovedPTime, s.PunchType, s.IsManual, Msg = "", s.ShiftID, s.ShiftType };

                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Department")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
                var st = from s in db.Employee_PIMS_Indication_View_Murads
                         where s.Department == ComboDisplayCode.SelectedValue && s.WorkDate >= fd && s.WorkDate <= td
                         select new { s.Unit, s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, s.Designation, s.WorkDate, s.ApprovedPTime, s.PunchType, s.IsManual, Msg = "", s.ShiftID, s.ShiftType };

                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Designation")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text), td = DateTime.Parse(txttodate.Text);
                var st = from s in db.Employee_PIMS_Indication_View_Murads
                         where s.Designation == ComboDisplayCode.SelectedValue && s.WorkDate >= fd && s.WorkDate <= td
                         select new { s.Unit, s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, s.Designation, s.WorkDate, s.ApprovedPTime, s.PunchType, s.IsManual, Msg="", s.ShiftID, s.ShiftType };

                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }

        }

    }
    //public override void VerifyRenderingInServerForm(Control control)
    //{
    //    // this is required for avoid error (control must be placed inside form tag)
    //}
    protected void linkbtnexcel_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "application/ms-excel";
        Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xls", "LeaveDateWise"));
        Response.Charset = "";

        System.IO.StringWriter stringwriter = new StringWriter();
        HtmlTextWriter htmlwriter = new HtmlTextWriter(stringwriter);

        GridMainView2.RenderControl(htmlwriter);
        string style = @"<style> .textmode { } </style>";
        Response.Write(style);
        Response.Output.Write(stringwriter.ToString());

        Response.End();
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        Button1.Visible = false;
        if(TextBox1.Text =="Murad809")
        {
            Button1.Visible = true;
        }
        else
        {
            Button1.Visible = false;
        }
    }

    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Display Code")
        {
            lblno.Visible = true;
            lblno.Text = "Display Code";
            ComboDisplayCode.Visible = true;
            ComboEmployeeCode.Visible = false;
            ComboDepartment.Visible = false;
            ComboDesignation.Visible = false;
            Loaddisplaycode();
        }
        else if (RadioButtonList1.SelectedValue == "Employee Code")
        {
            lblno.Visible = true;
            lblno.Text = "Employee Code";
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = true;
            ComboDepartment.Visible = false;
            ComboDesignation.Visible = false;
            Loademployeecode();
        }
        
        else if (RadioButtonList1.SelectedValue == "Department")
        {
            lblno.Visible = true;
            lblno.Text = "Department";
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboDepartment.Visible = true;
            ComboDesignation.Visible = false;
            Loaddepartment();
        }
        else if (RadioButtonList1.SelectedValue == "Designation")
        {
            lblno.Visible = true;
            lblno.Text = "Designation";
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboDepartment.Visible = false;
            ComboDesignation.Visible = true;
            LoadDesignation();
        }
    }

 

    protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
    {

    }

    protected void RadioButtonListtype_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridMainView.DataSource = "";
        GridMainView.DataBind();
        GridMainView2.DataSource = "";
        GridMainView2.DataBind();
    }
    SqlConnection conhrms = new SqlConnection(@"Data Source = BONDSERVER\BONDSERVER; Initial Catalog = HRMS5HO; Persist Security Info=True;User ID = sa; Password=row@129");
    protected void btn_save_Click(object sender, EventArgs e)
    {
        try
        {
            string empcode = "", punchtype = "",shiftid="",shifttype=""; DateTime punchdate = DateTime.Now; bool ismanual = false;
            
            for (int i=0; i<GridMainView.Rows.Count; i++)
            {
                CheckBox chbox = ((CheckBox)GridMainView.Rows[i].FindControl("chb1"));
                if (chbox.Checked == true)
                {
                    empcode = GridMainView.Rows[i].Cells[3].Text;
                    punchtype = GridMainView.Rows[i].Cells[9].Text;
                    punchdate = Convert.ToDateTime(GridMainView.Rows[i].Cells[8].Text);
                    //ismanual = Convert.ToBoolean(GridMainView.Rows[i].Cells[10].Text);
                    shiftid = GridMainView.Rows[i].Cells[12].Text;
                    shifttype = GridMainView.Rows[i].Cells[13].Text;
                    conhrms.Open();
                    SqlCommand comd = new SqlCommand("update DailyAttendance  set IsManual='False' where EmployeeCode = '" + empcode + "' and PunchType = '" + punchtype + "' and WorkDate = '" + punchdate + "' and ShiftID = '" + shiftid + "' and ShiftType = '" + shifttype + "'", conhrms);
                    //comd.ExecuteNonQuery();
                    GridMainView.Rows[i].Cells[11].Text = "Success";
                    conhrms.Close();
                }
            }
           
        }
        catch(Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('"+ex.Message+"');", true);
        }
    }
}
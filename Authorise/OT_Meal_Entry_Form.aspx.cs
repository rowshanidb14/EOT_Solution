using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OT_Meal_Entry_Form : System.Web.UI.Page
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

    protected void Button1_Click(object sender, EventArgs e)
    {
        int projectid = (int)Session["projectid"];

        if (RadioButtonList2.SelectedValue == "Insert")
        {
            if (RadioButtonList1.SelectedValue == "Card No")
            {
                string cardno = txtno.Text;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.OT_PaymentSheet_Views
                         where s.PunchCardNo == cardno && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = s.M + "/1/" + s.Y, s.Total_Meal, MSL = 0, Status = "", s.PunchCardNo, MealType = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();

            }
            else if (RadioButtonList1.SelectedValue == "Display Code")
            {
                string discode = ComboDisplayCode.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.OT_PaymentSheet_Views
                         where s.DisplayEmployeeCode == discode && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = s.M + "/1/" + s.Y, s.Total_Meal, MSL = 0, Status = "", s.PunchCardNo, MealType = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();

            }
            else if (RadioButtonList1.SelectedValue == "Employee Code")
            {
                string empcode = ComboEmployeeCode.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.OT_PaymentSheet_Views
                         where s.EmployeeCode == empcode && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = s.M + "/1/" + s.Y, s.Total_Meal, MSL = 0, Status = "", s.PunchCardNo, MealType = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();

            }

            else if (RadioButtonList1.SelectedValue == "Department")
            {
                string dept = ComboDepartment.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.OT_PaymentSheet_Views
                         where s.Department == dept && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = s.M + "/1/" + s.Y, s.Total_Meal, MSL = 0, Status = "", s.PunchCardNo, MealType = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Section")
            {
                string section = ComboSection.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.OT_PaymentSheet_Views
                         where s.Section_Info == section && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = s.M + "/1/" + s.Y, s.Total_Meal, MSL = 0, Status = "", s.PunchCardNo, MealType = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Month")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text);

                var st = from s in db.OT_PaymentSheet_Views
                         where s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = s.M + "/1/" + s.Y, s.Total_Meal, MSL = 0, Status = "", s.PunchCardNo, MealType = "" };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Date")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                string dept = ComboDepartment.SelectedValue;
                var st = from s in db.InOut_OT_Tabs
                         join o in db.EmployeePIMS_Salary_Deltex_Views on s.EmployeeCode equals o.EmployeeCode
                         where s.PunchDate == fd && s.UnitID == projectid && o.Department == dept
                         orderby o.EmployeeName ascending
                         select new { o.DisplayEmployeeCode, s.EmployeeCode, o.EmployeeName, o.Department, Section = o.Section_Info, Date = s.MonthName.Value.ToShortDateString(), Total_Meal = "", MSL = 0, Status = "", s.PunchCardNo, MealType = "" };

                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
        }
        else if (RadioButtonList2.SelectedValue == "Update")
        {
            if (RadioButtonList1.SelectedValue == "Card No")
            {
                string cardno = txtno.Text;
                DateTime fd = DateTime.Parse(txtfromdate.Text);

                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         join o in db.Meal_Info_Tabs on s.EmployeeCode equals o.EmployeeCode
                         where s.PunchCardNo == cardno && o.MealOfMonth.Value.Year == fd.Year && o.MealOfMonth.Value.Month == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = o.MealOfMonth.Value.ToShortDateString(), o.Total_Meal, MSL = o.MSL, Status = "", s.PunchCardNo, MealType = o.MealType };
                GridMainView.DataSource = st;
                GridMainView.DataBind();

            }
            else if (RadioButtonList1.SelectedValue == "Display Code")
            {
                string discode = ComboDisplayCode.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);

                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         join o in db.Meal_Info_Tabs on s.EmployeeCode equals o.EmployeeCode
                         where s.DisplayEmployeeCode == discode && o.MealOfMonth.Value.Year == fd.Year && o.MealOfMonth.Value.Month == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = o.MealOfMonth.Value.ToShortDateString(), o.Total_Meal, MSL = o.MSL, Status = "", s.PunchCardNo, MealType = o.MealType };
                GridMainView.DataSource = st;
                GridMainView.DataBind();

                //var st = from s in db.OT_PaymentSheet_Views
                //         where s.DisplayEmployeeCode == discode && s.Y == fd.Year && s.M == fd.Month
                //         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = s.M + "/1/" + s.Y, s.Total_Meal, MSL = s.MSL, Status = "", s.PunchCardNo };
                //GridMainView.DataSource = st;
                // GridMainView.DataBind();

            }
            else if (RadioButtonList1.SelectedValue == "Employee Code")
            {
                string empcode = ComboEmployeeCode.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         join o in db.Meal_Info_Tabs on s.EmployeeCode equals o.EmployeeCode
                         where s.EmployeeCode == empcode && o.MealOfMonth.Value.Year == fd.Year && o.MealOfMonth.Value.Month == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = o.MealOfMonth.Value.ToShortDateString(), o.Total_Meal, MSL = o.MSL, Status = "", s.PunchCardNo, MealType = o.MealType };
                GridMainView.DataSource = st;
                GridMainView.DataBind();

            }

            else if (RadioButtonList1.SelectedValue == "Department")
            {
                string dept = ComboDepartment.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         join o in db.Meal_Info_Tabs on s.EmployeeCode equals o.EmployeeCode
                         where s.Department == dept && o.MealOfMonth.Value.Year == fd.Year && o.MealOfMonth.Value.Month == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = o.MealOfMonth.Value.ToShortDateString(), o.Total_Meal, MSL = o.MSL, Status = "", s.PunchCardNo, MealType = o.MealType };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Section")
            {
                string section = ComboSection.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         join o in db.Meal_Info_Tabs on s.EmployeeCode equals o.EmployeeCode
                         where s.Section_Info == section && o.MealOfMonth.Value.Year == fd.Year && o.MealOfMonth.Value.Month == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = o.MealOfMonth.Value.ToShortDateString(), o.Total_Meal, MSL = o.MSL, Status = "", s.PunchCardNo, MealType = o.MealType };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Month")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         join o in db.Meal_Info_Tabs on s.EmployeeCode equals o.EmployeeCode
                         where o.MealOfMonth.Value.Year == fd.Year && o.MealOfMonth.Value.Month == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = o.MealOfMonth.Value.ToShortDateString(), o.Total_Meal, MSL = o.MSL, Status = "", s.PunchCardNo, MealType = o.MealType };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Date")
            {
                string dept = ComboDepartment.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EmployeePIMS_Salary_Deltex_Views
                         join o in db.Meal_Info_Tabs on s.EmployeeCode equals o.EmployeeCode
                         where o.MealOfMonth.Value.Year == fd.Year && o.MealOfMonth.Value.Month == fd.Month && s.Department == dept
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Date = o.MealOfMonth.Value.ToShortDateString(), o.Total_Meal, MSL = o.MSL, Status = "", s.PunchCardNo, MealType = o.MealType };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
        }

    }

    protected void RadioButtonList2_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridMainView.DataSource = "";
        GridMainView.DataBind();

        if (RadioButtonList2.SelectedValue == "Insert")
        {
            Button2.Visible = true;
            Button3.Visible = false;
            Button4.Visible = false;
        }
        else if (RadioButtonList2.SelectedValue == "Update")
        {
            Button2.Visible = false;
            Button3.Visible = true;
            Button4.Visible = true;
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
        else if (RadioButtonList1.SelectedValue == "Month")
        {
            txtno.Visible = false;
            lblno.Visible = false;
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            ComboDepartment.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            txtno.Visible = false;
            lblno.Visible = true;
            lblno.Text = "Department";
            ComboDepartment.Visible = true;
            ComboDisplayCode.Visible = false;
            ComboEmployeeCode.Visible = false;
            ComboSection.Visible = false;
            LoadDepartment();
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

    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            string employeecode = "", mealtype = ""; DateTime pdate = DateTime.Now; int isl = 0, projectid = (int)Session["projectid"], meal = 0; double breakhour = 0;

            for (int i = 0; i < GridMainView.Rows.Count; i++)
            {
                CheckBox chbox = ((CheckBox)GridMainView.Rows[i].FindControl("chb1"));
                if (chbox.Checked == true)
                {
                    breakhour = 0;
                    isl = Convert.ToInt32(GridMainView.Rows[i].Cells[9].Text);
                    employeecode = GridMainView.Rows[i].Cells[2].Text;
                    pdate = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text);
                    mealtype = ((DropDownList)GridMainView.Rows[i].FindControl("DropMealType")).SelectedValue;
                    meal = Convert.ToInt32(((TextBox)GridMainView.Rows[i].FindControl("txttotmeal")).Text);
                    string LockStatus = cls.LockedStatus(pdate.Year, pdate.Month);
                    if (LockStatus == "Locked")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('This month is already locked.');", true);
                    }
                    else
                    {
                        if (meal > 0)
                        {
                            var steotexist = from s in db.InOut_OT_Tabs where s.EmployeeCode == employeecode && s.PunchDate.Value.Month == pdate.Month && s.PunchDate.Value.Year == pdate.Year select s.EmployeeCode;
                            if (steotexist.Count() > 0)
                            {
                                if (mealtype == "M With 60")
                                {
                                    breakhour = meal;
                                }
                                else if (mealtype == "M With 30")
                                {
                                    breakhour = meal * .5;
                                }
                                else if (mealtype == "30 Only")
                                {
                                    breakhour = .5;
                                    meal = 0;
                                }
                                else if (mealtype == "1 HH Only")
                                {
                                    breakhour = 1;
                                    meal = 0;
                                }
                                else if (mealtype == "Meal Only")
                                {
                                    breakhour = 0;
                                }

                                if (RadioButtonList2.SelectedValue == "Insert")
                                {

                                    var stexist = from s in db.Meal_Info_Tabs where s.EmployeeCode == employeecode && s.MealOfMonth == pdate && s.MealType == mealtype select s.EmployeeCode;
                                    if (stexist.Count() < 1)
                                    {
                                        var st = new Meal_Info_Tab
                                        {
                                            EmployeeCode = employeecode,
                                            MealOfMonth = pdate,
                                            MealType = mealtype,
                                            BreakHour = breakhour,
                                            Total_Meal = meal,
                                            Remarks = "",
                                            InsertUser = (string)Session["id"],
                                            InsertDate = DateTime.Now,
                                            UnitID = projectid,
                                        };
                                        db.Meal_Info_Tabs.InsertOnSubmit(st);
                                        db.SubmitChanges();
                                        GridMainView.Rows[i].Cells[8].Text = "Success";
                                    }
                                    else
                                    {
                                        GridMainView.Rows[i].Cells[8].Text = "Alredy Exist";
                                    }
                                }
                            }
                            else
                            {
                                GridMainView.Rows[i].Cells[8].Text = "No EOT";
                            }
                        }
                        else
                        {
                            GridMainView.Rows[i].Cells[8].Text = "Failed";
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

    protected void Button3_Click(object sender, EventArgs e)
    {
        try
        {
            string employeecode = "", mealtype = ""; DateTime pdate = DateTime.Now; int msl = 0, projectid = (int)Session["projectid"], meal = 0; double breakhour = 0;

            for (int i = 0; i < GridMainView.Rows.Count; i++)
            {
                CheckBox chbox = ((CheckBox)GridMainView.Rows[i].FindControl("chb1"));
                if (chbox.Checked == true)
                {
                    breakhour = 0;
                    msl = Convert.ToInt32(GridMainView.Rows[i].Cells[9].Text);
                    employeecode = GridMainView.Rows[i].Cells[2].Text;
                    pdate = Convert.ToDateTime(GridMainView.Rows[i].Cells[5].Text);
                    mealtype = ((DropDownList)GridMainView.Rows[i].FindControl("DropMealType")).Text;
                    meal = Convert.ToInt32(((TextBox)GridMainView.Rows[i].FindControl("txttotmeal")).Text);
                    string LockStatus = cls.LockedStatus(pdate.Year, pdate.Month);
                    if (LockStatus == "Locked")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('This month is already locked.');", true);
                    }
                    else
                    {
                        if (meal > 0)
                        {
                            if (mealtype == "M With 60")
                            {
                                breakhour = meal;
                            }
                            else if (mealtype != "M With 30")
                            {
                                breakhour = meal * .5;
                            }
                            else if (mealtype == "30 Only")
                            {
                                breakhour = .5;
                                meal = 0;
                            }
                            else if (mealtype == "1 HH Only")
                            {
                                breakhour = 1;
                                meal = 0;
                            }
                            else if (mealtype == "Meal Only")
                            {
                                breakhour = 0;
                            }

                            if (RadioButtonList2.SelectedValue == "Update")
                            {
                                var stexist = from s in db.Meal_Info_Tabs where s.EmployeeCode == employeecode && s.MSL == msl select s.EmployeeCode;
                                if (stexist.Count() > 0)
                                {
                                    var stmealupdate = (from s in db.Meal_Info_Tabs where s.EmployeeCode == employeecode && s.MSL == msl select s).First();
                                    stmealupdate.MealType = mealtype;
                                    stmealupdate.Total_Meal = meal;
                                    stmealupdate.BreakHour = breakhour;
                                    stmealupdate.UpdateUser = (string)Session["id"];
                                    stmealupdate.UpdateDate = DateTime.Now;
                                    db.SubmitChanges();
                                    GridMainView.Rows[i].Cells[8].Text = "Success";
                                }
                                else
                                {
                                    GridMainView.Rows[i].Cells[8].Text = "Alredy Exist";
                                }
                            }
                        }
                        else
                        {
                            GridMainView.Rows[i].Cells[8].Text = "Failed";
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

    protected void GridMainView_RowDataBound(object sender, GridViewRowEventArgs e)
    {

    }

    protected void linkbtngettype_Click(object sender, EventArgs e)
    {
        for (int i = 0; i <= GridMainView.Rows.Count - 1; i++)
        {
            ((DropDownList)GridMainView.Rows[i].FindControl("DropMealType")).SelectedValue = DropMealTypeChk.SelectedValue;
        }
    }

    protected void linkbtnnumberofmeal_Click(object sender, EventArgs e)
    {
        for (int i = 0; i <= GridMainView.Rows.Count - 1; i++)
        {
            ((TextBox)GridMainView.Rows[i].FindControl("txttotmeal")).Text = txtnumberofmeal.Text;
        }
    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        try
        {
            string employeecode = "", mealtype = ""; DateTime pdate = DateTime.Now; int msl = 0, projectid = (int)Session["projectid"], meal = 0; double breakhour = 0;

            for (int i = 0; i < GridMainView.Rows.Count; i++)
            {
                CheckBox chbox = ((CheckBox)GridMainView.Rows[i].FindControl("chb1"));
                if (chbox.Checked == true)
                {
                    msl = Convert.ToInt32(GridMainView.Rows[i].Cells[9].Text);
                    employeecode = GridMainView.Rows[i].Cells[2].Text;
                    string LockStatus = cls.LockedStatus(pdate.Year, pdate.Month);
                    if (LockStatus == "Locked")
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('This month is already locked.');", true);
                    }
                    else
                    {


                        if (RadioButtonList2.SelectedValue == "Update")
                        {
                            var stexist = from s in db.Meal_Info_Tabs where s.EmployeeCode == employeecode && s.MSL == msl select s.EmployeeCode;
                            if (stexist.Count() > 0)
                            {
                                var stmealdelete = (from s in db.Meal_Info_Tabs where s.EmployeeCode == employeecode && s.MSL == msl select s).First();
                                db.Meal_Info_Tabs.DeleteOnSubmit(stmealdelete);
                                db.SubmitChanges();
                                GridMainView.Rows[i].Cells[8].Text = "Success";
                            }
                            else
                            {
                                GridMainView.Rows[i].Cells[8].Text = "Alredy Exist";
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
}
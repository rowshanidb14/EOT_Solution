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

public partial class Authorise_PaymentSheetFreezeForm : System.Web.UI.Page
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
                    Button3.Visible = false;
                    lbldisplaycode.Visible = false;
                    ComboDisplayCode.Visible = false;
                }
                else
                {
                    Response.Redirect("PermissionDenied.aspx");
                }
            }
            else
            {
                Response.Redirect("~/Login_Form.aspx");
            }
        }
    }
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
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {
            string employeecode = "", DisplayCode = "", Employeename = "", Department = "", Section = "", designation="";
            int y = 0, m = 0, totothourbuf = 0, otminutebuf = 0, totalmeal = 0, totalamtbuf = 0, breakamt = 0, payablewithoutmeal = 0, projectid = (int)Session["projectid"], unitid=0, unitidot=0; double basic = 0, otrateperhh = 0;
            DateTime d = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.PaymentSheetFreezeTabs where s.Y == d.Year && s.M == d.Month && s.UnitID_OT == projectid select s.M;
            if (st.Count() > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Already Freezed Selected Month.');", true);
            }
            else
            {
                for (int i = 0; i < GridMainView.Rows.Count; i++)//GridMainView.Rows.Count
                {
                    y = Convert.ToInt32(GridMainView.Rows[i].Cells[5].Text);
                    m = Convert.ToInt32(GridMainView.Rows[i].Cells[6].Text);

                    employeecode = GridMainView.Rows[i].Cells[0].Text;
                    DisplayCode = GridMainView.Rows[i].Cells[1].Text;
                    Employeename = GridMainView.Rows[i].Cells[2].Text;
                    Department = GridMainView.Rows[i].Cells[3].Text;
                    Section = GridMainView.Rows[i].Cells[4].Text;

                    totothourbuf = Convert.ToInt32(GridMainView.Rows[i].Cells[7].Text);
                    otminutebuf = Convert.ToInt32(GridMainView.Rows[i].Cells[8].Text);

                    basic = Convert.ToDouble(GridMainView.Rows[i].Cells[9].Text);
                    otrateperhh = Convert.ToDouble(GridMainView.Rows[i].Cells[10].Text);

                    totalmeal = Convert.ToInt32(GridMainView.Rows[i].Cells[11].Text);
                    totalamtbuf = Convert.ToInt32(GridMainView.Rows[i].Cells[12].Text);
                    breakamt = Convert.ToInt32(GridMainView.Rows[i].Cells[13].Text);
                    payablewithoutmeal = Convert.ToInt32(GridMainView.Rows[i].Cells[14].Text);
                    unitid = Convert.ToInt32(GridMainView.Rows[i].Cells[16].Text);
                    unitidot = Convert.ToInt32(GridMainView.Rows[i].Cells[17].Text);
                    designation = GridMainView.Rows[i].Cells[18].Text;
                    if (i == 0)
                    {
                        var stLock = (from s in db.Lock_Transaction_Tabs where s.MonthName.Value.Year == y && s.MonthName.Value.Month == m select s).First();
                        stLock.LockStatus = "Locked";
                    }


                    var stfreez = new PaymentSheetFreezeTab
                    {
                        EmployeeCode = employeecode,
                        DisplayEmployeeCode = DisplayCode,
                        EmployeeName = Employeename,
                        Department = Department,
                        Section_Info = Section,
                        Y = y,
                        M = m,
                        Total_OTHourBuf = totothourbuf,
                        OTMinuteBuf = otminutebuf,
                        Basic = basic,
                        OT_Rate_P_H = otrateperhh,
                        Total_Meal = totalmeal,
                        TotalAmountBuf = totalamtbuf,
                        BreakAmount = breakamt,
                        PayableWithoutMeal = payablewithoutmeal,
                        InsertDate = DateTime.Now,
                        UnitID = unitid,
                        UnitID_OT=unitidot,
                        UnitID_OT_Back = unitidot,
                        Designation =designation,
                    };
                    db.PaymentSheetFreezeTabs.InsertOnSubmit(stfreez);
                    db.SubmitChanges();
                    GridMainView.Rows[i].Cells[19].Text = "Success";

                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + "');", true);
        }
    }
    DataClassesDataContext db = new DataClassesDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        int projectid = (int)Session["projectid"];
        if (RadioButtonList1.SelectedValue == "New")
        {
            
            DateTime d = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.OT_PaymentSheet_Views
                     where s.Y == d.Year && s.M == d.Month  && s.Staff_Category !="OFFICER"
                     select new { s.EmployeeCode, s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.Y, s.M, s.Total_OTHourBuf, s.OTMinuteBuf, s.Basic, s.OT_Rate_P_H, s.Total_Meal, s.TotalAmountBuf, s.Break_hour_amt, s.PayableWithoutMeal,Payable= s.PayableWithoutMeal - (s.Total_Meal*6), s.UnitID,s.UnitID_OT,s.Designation, MSG = "" };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
            txtfromdate.Enabled = false;
        }
        else if (RadioButtonList1.SelectedValue == "Get Freezed")
        {
            DateTime d = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.PaymentSheetFreezeTabs
                     where s.Y == d.Year && s.M == d.Month 
                     select new { s.EmployeeCode, s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.Y, s.M, s.Total_OTHourBuf, s.OTMinuteBuf, s.Basic, s.OT_Rate_P_H, s.Total_Meal, s.TotalAmountBuf, Break_hour_amt= s.BreakAmount, s.PayableWithoutMeal, Payable=s.PayableAmount, s.UnitID, s.UnitID_OT,s.Designation, MSG = "" };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Get Individual")
        {
            DateTime d = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.PaymentSheetFreezeTabs
                     where s.DisplayEmployeeCode == ComboDisplayCode.SelectedValue && s.Y == d.Year && s.M == d.Month && s.UnitID == projectid
                     select new { s.EmployeeCode, s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.Y, s.M, s.Total_OTHourBuf, s.OTMinuteBuf, s.Basic, s.OT_Rate_P_H, s.Total_Meal, s.TotalAmountBuf, Break_hour_amt = s.BreakAmount, s.PayableWithoutMeal, Payable = s.PayableAmount, s.UnitID, s.UnitID_OT,s.Designation, MSG = "" };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
    }

    protected void Button3_Click(object sender, EventArgs e)
    {
        try
        {
            /*string employeecode = "", DisplayCode = "", Employeename = "", Department = "", Section = "";
            int y = 0, m = 0, totothourbuf = 0, otminutebuf = 0, totalmeal = 0, totalamtbuf = 0, breakamt = 0, payablewithoutmeal = 0; double basic = 0, otrateperhh = 0;
            DateTime d = DateTime.Parse(txtfromdate.Text); int projectid = (int)Session["projectid"];
            var st = from s in db.PaymentSheetFreezeTabs where s.Y == d.Year && s.M == d.Month select s.M;
            if (st.Count() > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('Already Freezed Selected Month.');", true);
            }
            else
            {
                for (int i = 0; i < GridMainView.Rows.Count; i++)//GridMainView.Rows.Count
                {
                    employeecode = GridMainView.Rows[i].Cells[0].Text;
                    DisplayCode = GridMainView.Rows[i].Cells[1].Text;
                    Employeename = GridMainView.Rows[i].Cells[2].Text;
                    Department = GridMainView.Rows[i].Cells[3].Text;
                    Section = GridMainView.Rows[i].Cells[4].Text;
                    y = Convert.ToInt32(GridMainView.Rows[i].Cells[5].Text);
                    m = Convert.ToInt32(GridMainView.Rows[i].Cells[6].Text);
                    totothourbuf = Convert.ToInt32(GridMainView.Rows[i].Cells[7].Text);
                    otminutebuf = Convert.ToInt32(GridMainView.Rows[i].Cells[8].Text);

                    basic = Convert.ToDouble(GridMainView.Rows[i].Cells[9].Text);
                    otrateperhh = Convert.ToDouble(GridMainView.Rows[i].Cells[10].Text);

                    totalmeal = Convert.ToInt32(GridMainView.Rows[i].Cells[11].Text);
                    totalamtbuf = Convert.ToInt32(GridMainView.Rows[i].Cells[12].Text);
                    breakamt = Convert.ToInt32(GridMainView.Rows[i].Cells[13].Text);
                    payablewithoutmeal = Convert.ToInt32(GridMainView.Rows[i].Cells[14].Text);

                    if (projectid == 3995)
                    {
                        var stupdate = (from s in db.PaymentSheetFreezeTabs where s.EmployeeCode == employeecode && s.M == m select s).First();
                        stupdate.Total_OTHourBuf = totothourbuf;
                        //db.SubmitChanges();
                        GridMainView.Rows[i].Cells[18].Text = "Success";
                    }
                }
            }*/
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + "');", true);
        }
    }

    protected void LinkButton1_Click(object sender, EventArgs e)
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

    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridMainView.DataSource = "";
        GridMainView.DataBind();


        if (RadioButtonList1.SelectedValue == "New")
        {
            lbldisplaycode.Visible = false;
            ComboDisplayCode.Visible = false;
            Button2.Visible = true;
        }
        else if(RadioButtonList1.SelectedValue == "Get Freezed")
        {
            lbldisplaycode.Visible = false;
            ComboDisplayCode.Visible = false;
            Button2.Visible = true;
        }
        else
        {
            txtfromdate.Enabled = true;
            lbldisplaycode.Visible = true;
            ComboDisplayCode.Visible = true;
            Button2.Visible = false;

            LoadDisplayCode();
        }
    }
}
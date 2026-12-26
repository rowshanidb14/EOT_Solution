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

public partial class Authorise_OT_List_PaymentSheet_Form : System.Web.UI.Page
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
                Button2.Visible = false;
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
            cmd = new SqlCommand("SELECT distinct s.DisplayEmployeeCode from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' and UnitID='"+projectid+"' order by s.DisplayEmployeeCode", con);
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
      
            cmd = new SqlCommand("SELECT distinct  s.Department from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active'  and UnitID='" + projectid + "' order by s.Department", con);
       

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
        SqlCommand cmd = new SqlCommand("SELECT distinct  s.[Section Info] as Section  from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active'  order by s.[Section Info] ", con);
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
        else if (RadioButtonList1.SelectedValue == "Top 10 OT")
        {
            txtno.Visible = false;
            lblno.Visible = false;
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
            DateTime fd = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.OT_PaymentSheet_Views
                     where s.PunchCardNo == cardno && s.Y == fd.Year && s.M == fd.Month && s.TotalAmountBuf > 0 && s.UnitID == projectid
                     select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s.Basic, OT_Hour = s.Total_OTHourBuf, OT_Minute = s.OTMinuteBuf, OT_Rte = s.OT_Rate_P_H, OT_Amount = s.TotalAmountBuf, s.Total_Meal, Meal_Amount = s.Total_Meal * 6, Break_Amount = s.Break_hour_amt, Payable = s.TotalAmountBuf - ((s.Total_Meal * 6) + s.Break_hour_amt) };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Display Code")
        {
            string discode = ComboDisplayCode.SelectedValue;
            DateTime fd = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.OT_PaymentSheet_Views
                     where s.DisplayEmployeeCode == discode && s.Y == fd.Year && s.M == fd.Month && s.TotalAmountBuf > 0 && s.UnitID == projectid
                     select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s.Basic, OT_Hour = s.Total_OTHourBuf, OT_Minute = s.OTMinuteBuf, OT_Rte = s.OT_Rate_P_H, OT_Amount = s.TotalAmountBuf, s.Total_Meal, Meal_Amount = s.Total_Meal * 6, Break_Amount = s.Break_hour_amt, Payable = s.TotalAmountBuf - ((s.Total_Meal * 6) + s.Break_hour_amt) };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Employee Code")
        {
            string empcode = ComboEmployeeCode.SelectedValue;
            DateTime fd = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.OT_PaymentSheet_Views
                     where s.EmployeeCode == empcode && s.Y == fd.Year && s.M == fd.Month && s.TotalAmountBuf > 0 && s.UnitID == projectid
                     select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s.Basic, OT_Hour = s.Total_OTHourBuf, OT_Minute = s.OTMinuteBuf, OT_Rte = s.OT_Rate_P_H, OT_Amount = s.TotalAmountBuf, s.Total_Meal, Meal_Amount = s.Total_Meal * 6, Break_Amount = s.Break_hour_amt, Payable = s.TotalAmountBuf - ((s.Total_Meal * 6) + s.Break_hour_amt) };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }

        else if (RadioButtonList1.SelectedValue == "Department")
        {
            string dept = ComboDepartment.SelectedValue;
            DateTime fd = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.OT_PaymentSheet_Views
                     where s.Department == dept && s.Y == fd.Year && s.M == fd.Month && s.TotalAmountBuf > 0 && s.UnitID == projectid
                     select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s.Basic, OT_Hour = s.Total_OTHourBuf, OT_Minute = s.OTMinuteBuf, OT_Rte = s.OT_Rate_P_H, OT_Amount = s.TotalAmountBuf, s.Total_Meal, Meal_Amount = s.Total_Meal * 6, Break_Amount = s.Break_hour_amt, Payable = s.TotalAmountBuf - ((s.Total_Meal * 6) + s.Break_hour_amt) };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Section")
        {
            string section = ComboSection.SelectedValue;
            DateTime fd = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.OT_PaymentSheet_Views
                     where s.Section_Info == section && s.Y == fd.Year && s.M == fd.Month && s.TotalAmountBuf > 0 && s.UnitID == projectid
                     select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s.Basic, OT_Hour = s.Total_OTHourBuf, OT_Minute = s.OTMinuteBuf, OT_Rte = s.OT_Rate_P_H, OT_Amount = s.TotalAmountBuf, s.Total_Meal, Meal_Amount = s.Total_Meal * 6, Break_Amount = s.Break_hour_amt, Payable = s.TotalAmountBuf - ((s.Total_Meal * 6) + s.Break_hour_amt) };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Date")
        {
            DateTime fd = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.OT_PaymentSheet_Views
                     where s.Y == fd.Year && s.M == fd.Month && s.TotalAmountBuf > 0 && s.UnitID == projectid
                     select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s.Basic, OT_Hour = s.Total_OTHourBuf, OT_Minute = s.OTMinuteBuf, OT_Rte = s.OT_Rate_P_H, OT_Amount = s.TotalAmountBuf, s.Total_Meal, Meal_Amount = s.Total_Meal * 6, Break_Amount = s.Break_hour_amt, Payable = s.TotalAmountBuf - ((s.Total_Meal * 6) + s.Break_hour_amt) };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Top 10 OT")
        {
            DateTime fd = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.OT_PaymentSheet_Views
                     where s.Y == fd.Year && s.M == fd.Month && s.TotalAmountBuf > 0 && s.UnitID == projectid
                     orderby s.Total_OTMinute descending
                     select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s.Basic, OT_Hour = s.Total_OTHourBuf, OT_Minute = s.OTMinuteBuf, OT_Rte = s.OT_Rate_P_H, OT_Amount = s.TotalAmountBuf, s.Total_Meal, Meal_Amount = s.Total_Meal * 6, Break_Amount = s.Break_hour_amt, Payable = s.TotalAmountBuf - ((s.Total_Meal * 6) + s.Break_hour_amt) };
            GridMainView.DataSource = st.Take(10);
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

    protected void Button2_Click(object sender, EventArgs e)
    {
        string radiovalue = RadioButtonList1.SelectedValue;
        Session["fdate"] = DateTime.Parse(txtfromdate.Text);
        Session["radiovalue"] = RadioButtonList1.SelectedValue;
        if (radiovalue == "Card No")
        {
            Session["cardno"] = txtno.Text;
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
        else if (radiovalue == "Top 10 OT")
        {

        }
        Response.Redirect("OT_Payment_Sheet_Form.aspx");
    }


    protected void Button3_Click(object sender, EventArgs e)
    {
        string radiovalue = RadioButtonList1.SelectedValue;
        Session["fdate"] = DateTime.Parse(txtfromdate.Text);
        Session["radiovalue"] = RadioButtonList1.SelectedValue;
        if (radiovalue == "Card No")
        {
            Session["cardno"] = txtno.Text;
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
        else if (radiovalue == "Top 10 OT")
        {

        }
        Response.Redirect("OT_Payment_Sheet_Freeze_Form.aspx");
    }

    protected void LinkButton7_Click(object sender, EventArgs e)
    {
        Response.Redirect("PaymentSheetChangeFactoryForm.aspx");
    }
}
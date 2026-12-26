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

public partial class Authorise_OT_List_Monthly_Form : System.Web.UI.Page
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
        SqlCommand cmd=null;
        if (projectid == 3995)
        {
            cmd = new SqlCommand("SELECT distinct s.DisplayEmployeeCode from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' order by s.DisplayEmployeeCode", con);
        }
        else
        {
            cmd = new SqlCommand("SELECT distinct s.DisplayEmployeeCode from EmployeeQLTX_Salary_Deltex_View s where s.EmployeeStatus='Active' order by s.DisplayEmployeeCode", con);
        }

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
        if (projectid == 3995)
        {
            cmd = new SqlCommand("SELECT distinct  s.EmployeeCode from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' order by s.EmployeeCode", con);
        }
        else
        {
            cmd = new SqlCommand("SELECT distinct  s.EmployeeCode from EmployeeQLTX_Salary_Deltex_View s where s.EmployeeStatus='Active' order by s.EmployeeCode", con);
        }
            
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
        if (projectid == 3995)
        {
            cmd = new SqlCommand("SELECT distinct  s.Department from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' order by s.Department", con);
        }
        else
        {
            cmd = new SqlCommand("SELECT distinct  s.Department from EmployeeQLTX_Salary_Deltex_View s where s.EmployeeStatus='Active' order by s.Department", con);
        }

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
        SqlCommand cmd = new SqlCommand("SELECT distinct  s.[Section Info] as Section  from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' order by s.[Section Info] ", con);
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
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.PunchCardNo == cardno && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + " ~ " + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Display Code")
            {
                string discode = ComboDisplayCode.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.DisplayEmployeeCode == discode && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + " ~ " + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Employee Code")
            {
                string empcode = ComboEmployeeCode.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.EmployeeCode == empcode && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + " ~ " + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }

            else if (RadioButtonList1.SelectedValue == "Department")
            {
                string dept = ComboDepartment.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.Department == dept && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + " ~ " + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Section")
            {
                string section = ComboSection.SelectedValue;
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.Section_Info == section && s.Y == fd.Year && s.M == fd.Month
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + " ~ " + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Date")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.Y == fd.Year && s.M == fd.Month
                         orderby s.Department
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + " ~ " + s.Total_M };
                GridMainView.DataSource = st;
                GridMainView.DataBind();
            }
            else if (RadioButtonList1.SelectedValue == "Top 10 OT")
            {
                DateTime fd = DateTime.Parse(txtfromdate.Text);
                var st = from s in db.EOT_Sheet_Monthly_Views
                         where s.Y == fd.Year && s.M == fd.Month
                         orderby s.Total_H*60+s.Total_M descending
                         select new { s.DisplayEmployeeCode, s.EmployeeCode, s.EmployeeName, s.Department, Section = s.Section_Info, Month = s.M + "/" + s.Y, s._1, s._2, s._3, s._4, s._5, s._6, s._7, s._8, s._9, s._10, s._11, s._12, s._13, s._14, s._15, s._16, s._17, s._18, s._19, s._20, s._21, s._22, s._23, s._24, s._25, s._26, s._27, s._28, s._29, s._30, s._31, Total = s.Total_H + " ~ " + s.Total_M };
                GridMainView.DataSource = st.Take(5);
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
        Response.Redirect("OT_Report_View_Form.aspx");
    }
}
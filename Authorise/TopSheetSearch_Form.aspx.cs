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

public partial class Authorise_TopSheetSearch_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string userid = (string)Session["id"];
            if (userid != null)
            {
                ComboDepartment.Visible = false;
                lbldepartment.Visible = false;
                //Button1.Visible = false;
            }
            else
            {
                Response.Redirect("~/Login_Form.aspx");
            }
        }
    }
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString());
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
    protected void Button1_Click(object sender, EventArgs e)
    {
        Session["radioval"] = RadioButtonList1.SelectedValue;
        Session["fdate"] = DateTime.Parse(txtfromdate.Text);
        if (RadioButtonList1.SelectedValue == "ALL Unfreeze")
        {
            Response.Redirect("TopSheetReport_ViewForm.aspx");
        }
        else if (RadioButtonList1.SelectedValue == "ALL Freezed")
        {
            Response.Redirect("TopSheetReport_ViewFreezeForm.aspx");
        }
        else if (RadioButtonList1.SelectedValue == "Department Unfreeze")
        {
            Session["dept"] = ComboDepartment.SelectedValue;
            Response.Redirect("TopSheetReport_ViewForm.aspx");
        }
        else  if (RadioButtonList1.SelectedValue == "Department Freezed")
            {
            
            Session["dept"] = ComboDepartment.SelectedValue;
            Response.Redirect("TopSheetReport_ViewFreezeForm.aspx");
        }
       
        

    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        Session["fdate"] = DateTime.Parse(txtfromdate.Text);

        Response.Redirect("TopSheetReport_ViewFreezeForm.aspx");
    }

    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(RadioButtonList1.SelectedValue == "ALL Unfreeze")
        {
            ComboDepartment.Visible = false;
            lbldepartment.Visible = false;
        }
        else if (RadioButtonList1.SelectedValue == "ALL Freezed")
        {
            ComboDepartment.Visible = false;
            lbldepartment.Visible = false;
        }
        else
        {
            ComboDepartment.Visible = true;
            lbldepartment.Visible = true;
            LoadDepartment();
        }
    }
    DataClassesDataContext db = new DataClassesDataContext();
    protected void Button3_Click(object sender, EventArgs e)
    {
        int projectid = (int)Session["projectid"];
        if (RadioButtonList1.SelectedValue == "ALL Unfreeze")
        {
            DateTime d = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.EOT_SummarySection_Views
                     where s.Y == d.Year && s.M == d.Month && s.UnitID == projectid
                     select new {s.Department,s.Section_Info,s.Basic,TotHour=s.Total_OTHourBuf, TotMinutes = s.OTMinuteBuf, s.TotalAmount,s.TotalMeal,MealAmt=s.TotalMeal*6, s.BreakAmt,PayableAmt= s.PayableWithoutMeal-(s.TotalMeal * 6) };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "ALL Freezed")
        {
            DateTime d = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.EOT_SummarySection_FreezeViews
                     where s.Y == d.Year && s.M == d.Month && s.UnitID == projectid
                     select new { s.Department, s.Section_Info, s.Basic, TotHour = s.Total_OTHourBuf, TotMinutes = s.OTMinuteBuf, s.TotalAmount, s.TotalMeal, MealAmt = s.TotalMeal * 6, s.BreakAmt, PayableAmt = s.PayableWithoutMeal - (s.TotalMeal * 6) };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Department Unfreeze")
        {
            DateTime d = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.EOT_SummarySection_Views
                     where s.Y == d.Year && s.M == d.Month && s.UnitID == projectid && s.Department == ComboDepartment.SelectedValue
                     select new { s.Department, s.Section_Info, s.Basic, TotHour = s.Total_OTHourBuf, TotMinutes = s.OTMinuteBuf, s.TotalAmount, s.TotalMeal, MealAmt = s.TotalMeal * 6, s.BreakAmt, PayableAmt = s.PayableWithoutMeal - (s.TotalMeal * 6) };
            GridView1.DataSource = st;
            GridView1.DataBind();
        }
        else if (RadioButtonList1.SelectedValue == "Department Freezed")
        {
            DateTime d = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.EOT_SummarySection_FreezeViews
                     where s.Y == d.Year && s.M == d.Month && s.UnitID == projectid && s.Department == ComboDepartment.SelectedValue
                     select new { s.Department, s.Section_Info, s.Basic, TotHour = s.Total_OTHourBuf, TotMinutes = s.OTMinuteBuf, s.TotalAmount, s.TotalMeal, MealAmt = s.TotalMeal * 6, s.BreakAmt, PayableAmt = s.PayableWithoutMeal - (s.TotalMeal * 6) };
            GridView1.DataSource = st;
            GridView1.DataBind();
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

        GridView1.RenderControl(htmlwriter);
        string style = @"<style> .textmode { } </style>";
        Response.Write(style);
        Response.Output.Write(stringwriter.ToString());

        Response.End();
    }
    public override void VerifyRenderingInServerForm(Control control)
    {
        // this is required for avoid error (control must be placed inside form tag)
    }

}
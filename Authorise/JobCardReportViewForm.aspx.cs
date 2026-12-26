using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_JobCardReportViewForm : System.Web.UI.Page
{
    ReportDocument crystalReport = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        SqlConnection conn = new SqlConnection();
        conn.ConnectionString = ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString();
        conn.Open();

        if (Session["projectid"] == null)
        {
            Response.Redirect("~/Login_Form.aspx");
        }
        else
        {

            int projectid = (int)Session["projectid"];
            string sqlstring = "";
            //step 2
            DateTime d = (DateTime)Session["fdate"];
            string radiovalue = (string)Session["radiovalue"];

            crystalReport.Load(Server.MapPath("JobCardReportBuf.rpt"));
            if (radiovalue == "Card No")
            {
                string cardno = (string)Session["cardno"];
                sqlstring = "select * from Job_Card_View where   PunchCardNo ='" + cardno + "' and Y = '" + d.Year + "' and M= '" + d.Month + "' order by DOM ASC";
                SqlCommand comm = new SqlCommand(sqlstring, conn);

                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

                adapter.Fill(ds, "Job_Card_View");
                DataTable dt = ds.Tables["Job_Card_View"];
                crystalReport.SetDataSource(dt);
                //crystalReport.SetParameterValue("WONo", id);
                Session.Add("Report", crystalReport);
                CrystalReportViewer1.ReportSource = crystalReport;
                CrystalReportViewer1.DataBind();
            }
            else if (radiovalue == "Display Code")
            {
                string discode = (string)Session["discode"];
                sqlstring = "select * from Job_Card_View where  DisplayEmployeeCode='" + discode + "' and datepart(yyyy, DOM) = '" + d.Year + "' and  datepart(MM, DOM) = '" + d.Month + "' order by DOM ASC";
                SqlCommand comm = new SqlCommand(sqlstring, conn);

                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

                adapter.Fill(ds, "Job_Card_View");
                DataTable dt = ds.Tables["Job_Card_View"];
                crystalReport.SetDataSource(dt);
                //crystalReport.SetParameterValue("WONo", id);
                Session.Add("Report", crystalReport);
                CrystalReportViewer1.ReportSource = crystalReport;
                CrystalReportViewer1.DataBind();
            }
            else if (radiovalue == "Employee Code")
            {
                string empcode = (string)Session["empcode"];
                sqlstring = "select * from Job_Card_View where  EmployeeCode='" + empcode + "' and datepart(yyyy, DOM) = '" + d.Year + "' and  datepart(MM, DOM) = '" + d.Month + "' order by DOM ASC";
                SqlCommand comm = new SqlCommand(sqlstring, conn);

                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

                adapter.Fill(ds, "Job_Card_View");
                DataTable dt = ds.Tables["Job_Card_View"];
                crystalReport.SetDataSource(dt);
                //crystalReport.SetParameterValue("WONo", id);
                Session.Add("Report", crystalReport);
                CrystalReportViewer1.ReportSource = crystalReport;
                CrystalReportViewer1.DataBind();
            }
            else if (radiovalue == "Department")
            {
                string dept = (string)Session["department"];
                sqlstring = "select * from Job_Card_View where UnitID = '" + projectid + "' and Department='" + dept + "' and datepart(yyyy, DOM) = '" + d.Year + "' and  datepart(MM, DOM) = '" + d.Month + "' order by EmployeeName ASC";
                SqlCommand comm = new SqlCommand(sqlstring, conn);

                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

                adapter.Fill(ds, "Job_Card_View");
                DataTable dt = ds.Tables["Job_Card_View"];
                crystalReport.SetDataSource(dt);
                //crystalReport.SetParameterValue("WONo", id);
                Session.Add("Report", crystalReport);
                CrystalReportViewer1.ReportSource = crystalReport;
                CrystalReportViewer1.DataBind();
            }
            else if (radiovalue == "Section")
            {
                string section = (string)Session["section"];
                sqlstring = "select * from Job_Card_View where UnitID = '" + projectid + "' and [Section Info]='" + section + "' and datepart(yyyy, DOM) = '" + d.Year + "' and  datepart(MM, DOM) = '" + d.Month + "' order by EmployeeName ASC";
                SqlCommand comm = new SqlCommand(sqlstring, conn);

                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

                adapter.Fill(ds, "Job_Card_View");
                DataTable dt = ds.Tables["Job_Card_View"];
                crystalReport.SetDataSource(dt);
                //crystalReport.SetParameterValue("WONo", id);
                Session.Add("Report", crystalReport);
                CrystalReportViewer1.ReportSource = crystalReport;
                CrystalReportViewer1.DataBind();
            }
            else if (radiovalue == "Date")
            {
                crystalReport.Load(Server.MapPath("JobCardDateWiseReport.rpt"));
                string section = (string)Session["section"];
                sqlstring = "select distinct * from Job_Card_View where UnitID = '" + projectid + "' and OTMinute > 0 and datepart(yyyy, DOM) = '" + d.Year + "' and datepart(MM, DOM) = '" + d.Month + "' and  datepart(DD, DOM) = '" + d.Day + "' order by EmployeeName ASC";
                SqlCommand comm = new SqlCommand(sqlstring, conn);

                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

                adapter.Fill(ds, "Job_Card_View");
                DataTable dt = ds.Tables["Job_Card_View"];
                crystalReport.SetDataSource(dt);
                //crystalReport.SetParameterValue("WONo", id);
                Session.Add("Report", crystalReport);
                CrystalReportViewer1.ReportSource = crystalReport;
                CrystalReportViewer1.DataBind();
            }
            else if (radiovalue == "Date Group")
            {
                crystalReport.Load(Server.MapPath("JobCardDateWiseGroupReport.rpt"));
                sqlstring = "select distinct * from Job_Card_View where UnitID = '" + projectid + "' and OTMinute > 0 and datepart(yyyy, DOM) = '" + d.Year + "' and datepart(MM, DOM) = '" + d.Month + "' order by Department ASC";
                SqlCommand comm = new SqlCommand(sqlstring, conn);

                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

                adapter.Fill(ds, "Job_Card_View");
                DataTable dt = ds.Tables["Job_Card_View"];
                crystalReport.SetDataSource(dt);
                //crystalReport.SetParameterValue("WONo", id);
                Session.Add("Report", crystalReport);
                CrystalReportViewer1.ReportSource = crystalReport;
                CrystalReportViewer1.DataBind();
            }
            else if (radiovalue == "OT Hour >")
            {
                string othour = (string)Session["othour"];
                sqlstring = "select * from Job_Card_View where UnitID = '" + projectid + "' and datepart(yyyy, DOM) = '" + d.Year + "' and  datepart(MM, DOM) = '" + d.Month + "' order by EmployeeName ASC";
                SqlCommand comm = new SqlCommand(sqlstring, conn);

                DataSet ds = new DataSet();
                SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

                adapter.Fill(ds, "Job_Card_View");
                DataTable dt = ds.Tables["Job_Card_View"];
                crystalReport.SetDataSource(dt);
                //crystalReport.SetParameterValue("WONo", id);
                Session.Add("Report", crystalReport);
                CrystalReportViewer1.ReportSource = crystalReport;
                CrystalReportViewer1.DataBind();
            }
        }
    }

    protected void CrystalReportViewer1_Unload(object sender, EventArgs e)
    {
        crystalReport.Close();
        crystalReport.Dispose();
    }
}
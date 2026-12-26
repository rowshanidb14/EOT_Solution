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

public partial class Authorise_TopSheetReport_ViewFreezeForm : System.Web.UI.Page
{
    ReportDocument crystalReport = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        int projectid = (int)Session["projectid"];

        SqlConnection conn = new SqlConnection();
        conn.ConnectionString = ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString();
        conn.Open();

        string sqlstring = "";
        //step 2
        DateTime d = (DateTime)Session["fdate"];

        crystalReport.Load(Server.MapPath("OT_TopSheet_SectionReport_Freeze.rpt"));

        string cardno = (string)Session["cardno"];
        sqlstring = "select * from EOT_SummarySection_FreezeView where UnitID_OT='" + projectid + "' and Y  ='" + d.Year + "' and  M  ='" + d.Month + "' order by Department, Section_Info"; //Department = 'Stitching'";//
        SqlCommand comm = new SqlCommand(sqlstring, conn);

        DataSet ds = new DataSet();
        SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

        adapter.Fill(ds, "EOT_SummarySection_FreezeView");
        DataTable dt = ds.Tables["EOT_SummarySection_FreezeView"];
        crystalReport.SetDataSource(dt);
        //crystalReport.SetParameterValue("WONo", id);
        Session.Add("Report", crystalReport);
        CrystalReportViewer1.ReportSource = crystalReport;
        CrystalReportViewer1.DataBind();
    }
}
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

public partial class Authorise_OT_Payment_Sheet_Freeze_Form : System.Web.UI.Page
{
    ReportDocument crystalReport = new ReportDocument();
    protected void Page_Load(object sender, EventArgs e)
    {
        int projectid = 3995;// (int)Session["projectid"];

        SqlConnection conn = new SqlConnection();
        conn.ConnectionString = ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString();
        conn.Open();

        string sqlstring = "";
        //step 2
        DateTime d = (DateTime)Session["fdate"];
        string radiovalue = (string)Session["radiovalue"];

        crystalReport.Load(Server.MapPath("OT_Payment_Sheet_Buf_Freeze.rpt"));
        if (radiovalue == "Card No")
        {
            string cardno = (string)Session["cardno"];
            sqlstring = "select * from PaymentSheetFreezeTab where UnitID_OT='" + projectid + "' and PunchCardNo ='" + cardno + "' and Y = '" + d.Year + "' and M='" + d.Month + "'";
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "PaymentSheetFreezeTab");
            DataTable dt = ds.Tables["PaymentSheetFreezeTab"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();
        }
        else if (radiovalue == "Display Code")
        {
            string discode = (string)Session["discode"];
            sqlstring = "select * from PaymentSheetFreezeTab where UnitID_OT='" + projectid + "' and DisplayEmployeeCode='" + discode + "'and Y = '" + d.Year + "' and M='" + d.Month + "'";
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "PaymentSheetFreezeTab");
            DataTable dt = ds.Tables["PaymentSheetFreezeTab"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();
        }
        else if (radiovalue == "Employee Code")
        {
            string empcode = (string)Session["empcode"];
            sqlstring = "select * from PaymentSheetFreezeTab where  UnitID_OT='" + projectid + "' and EmployeeCode='" + empcode + "' and Y = '" + d.Year + "' and M='" + d.Month + "'";
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "PaymentSheetFreezeTab");
            DataTable dt = ds.Tables["PaymentSheetFreezeTab"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();
        }

        else if (radiovalue == "Department")
        {
            string dept = (string)Session["department"];
            sqlstring = "select * from PaymentSheetFreezeTab where UnitID_OT='" + projectid + "' and Department='" + dept + "' and Y = '" + d.Year + "' and M='" + d.Month + "' and TotalAmountBuf > 0";
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "PaymentSheetFreezeTab");
            DataTable dt = ds.Tables["PaymentSheetFreezeTab"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();
        }
        else if (radiovalue == "Section")
        {
            string section = (string)Session["section"];
            sqlstring = "select * from PaymentSheetFreezeTab where UnitID_OT='" + projectid + "' and Section_Info='" + section + "' and Y = '" + d.Year + "' and M='" + d.Month + "' and TotalAmountBuf > 0";
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "PaymentSheetFreezeTab");
            DataTable dt = ds.Tables["PaymentSheetFreezeTab"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();
        }
        else if (radiovalue == "Date")
        {
            sqlstring = "select * from PaymentSheetFreezeTab where  UnitID_OT='" + projectid + "' and Y = '" + d.Year + "' and M ='" + d.Month + "' and TotalAmountBuf > 0 order by DisplayEmployeeCode ASC";
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "PaymentSheetFreezeTab");
            DataTable dt = ds.Tables["PaymentSheetFreezeTab"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();
        }
        else if (radiovalue == "Top 10 OT")
        {
            sqlstring = "select top 10 * from PaymentSheetFreezeTab where UnitID_OT='" + projectid + "' and  Y = '" + d.Year + "' and M='" + d.Month + "' order by Total_OTMinute DESC";
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "PaymentSheetFreezeTab");
            DataTable dt = ds.Tables["PaymentSheetFreezeTab"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();
        }
    }
}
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

public partial class Authorise_MissPunchReportDateWise : System.Web.UI.Page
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
        string radiovalue = (string)Session["radiovalue"];
        if (radiovalue == "All Employee Raw")
        {

            crystalReport.Load(Server.MapPath("AttendanceReport.rpt"));

            sqlstring = "select * from EOT_Hour_View where  UnitID= '" + projectid + "' and DATEADD(dd, 0, DATEDIFF(dd, 0, PunchDate))  ='" + d + "'"; //Department = 'Stitching'";//
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "EOT_Hour_View");
            DataTable dt = ds.Tables["EOT_Hour_View"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();

        }
        else if (radiovalue == "Mispunch Raw")
        {

            crystalReport.Load(Server.MapPath("MissPunchReport.rpt"));

            sqlstring = "select * from EOT_Hour_View where  UnitID= '" + projectid + "' and DATEADD(dd, 0, DATEDIFF(dd, 0, PunchDate))  ='" + d + "' and datepart(hour, EOT_hour) = 0 and datepart(minute, EOT_hour) = 0 and datepart(second, EOT_hour) < 60"; //Department = 'Stitching'";//
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "EOT_Hour_View");
            DataTable dt = ds.Tables["EOT_Hour_View"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();


        }
        else if (radiovalue == "Mispunch Raw Monthly")
        {

            crystalReport.Load(Server.MapPath("MissPunchReportEmployee.rpt"));

            sqlstring = "select * from EOT_Hour_View where  UnitID= '" + projectid + "' and DATEPART(MM, PunchDate)  ='" + d.Month + "' and DATEPART(yyyy, PunchDate)  ='" + d.Year + "' and datepart(hour, EOT_hour) = 0 and datepart(minute, EOT_hour) = 0 and datepart(second, EOT_hour) < 60"; //Department = 'Stitching'";//
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "EOT_Hour_View");
            DataTable dt = ds.Tables["EOT_Hour_View"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();


        }
        else if (radiovalue == "Mispunch Raw Department Wise")
        {

            //crystalReport.Load(Server.MapPath("MissPunchReportDepartmentWise.rpt"));
            crystalReport.Load(Server.MapPath("MissPunchReportEmployee.rpt"));

            sqlstring = "select * from EOT_Hour_View where  UnitID= '" + projectid + "' and DATEPART(MM, PunchDate)  ='" + d.Month + "' and DATEPART(yyyy, PunchDate)  ='" + d.Year + "' and datepart(hour, EOT_hour) = 0 and datepart(minute, EOT_hour) = 0 and datepart(second, EOT_hour) < 60"; //Department = 'Stitching'";//
            SqlCommand comm = new SqlCommand(sqlstring, conn);

            DataSet ds = new DataSet();
            SqlDataAdapter adapter = new SqlDataAdapter(sqlstring, conn);

            adapter.Fill(ds, "EOT_Hour_View");
            DataTable dt = ds.Tables["EOT_Hour_View"];
            crystalReport.SetDataSource(dt);
            //crystalReport.SetParameterValue("WONo", id);
            Session.Add("Report", crystalReport);
            CrystalReportViewer1.ReportSource = crystalReport;
            CrystalReportViewer1.DataBind();


        }
        else if (radiovalue == "Post Process")
        {
            string punchtype = (string)Session["punchtype"];
            if (punchtype != "All")
            {

                crystalReport.Load(Server.MapPath("JobCardDateWiseReport.rpt"));

                sqlstring = "select distinct * from Job_Card_View where UnitID= '" + projectid + "' and InsertType= '" + punchtype + "' and datepart(DD, DOM) = '" + d.Day + "' and datepart(yyyy, DOM) = '" + d.Year + "' and datepart(MM, DOM) = '" + d.Month + "' order by Department ASC"; // and  datepart(DD, DOM) = '" + d.Day + "'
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
            else
            {

                crystalReport.Load(Server.MapPath("JobCardDateWiseReport.rpt"));

                sqlstring = "select distinct * from Job_Card_View where  UnitID= '" + projectid + "' and OTMinuteBuf > 0 and datepart(DD, DOM) = '" + d.Day + "' and datepart(yyyy, DOM) = '" + d.Year + "' and datepart(MM, DOM) = '" + d.Month + "' order by Department ASC"; // and  datepart(DD, DOM) = '" + d.Day + "'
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
        else if (radiovalue == "All Employee Process")
        {

            crystalReport.Load(Server.MapPath("JobCardDateWiseReport.rpt"));

            string punchtype = (string)Session["punchtype"];
            sqlstring = "select distinct * from Job_Card_View where  UnitID= '" + projectid + "' and OTMinuteBuf > 0  and datepart(yyyy, DOM) = '" + d.Year + "' and datepart(MM, DOM) = '" + d.Month + "' and  datepart(DD, DOM) = '" + d.Day + "' order by EmployeeName ASC";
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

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

public partial class Authorise_RawDataSearchForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string userid = (string)Session["id"];
            if (userid != null)
            {
                LoadPunchCardNo();
            }
            else
            {
                Response.Redirect("~/Login_Form.aspx");
            }
        }

    }
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString());
    void LoadPunchCardNo()
    {
        int projectid = (int)Session["projectid"];
        SqlCommand cmd = null;
        if (projectid == 3995)
        {
            cmd = new SqlCommand("SELECT distinct  s.PunchCardNo from EmployeePIMS_Salary_Deltex_View s where s.EmployeeStatus='Active' order by s.PunchCardNo", con);
        }
        else
        {
            cmd = new SqlCommand("SELECT distinct  s.PunchCardNo from EmployeeQLTX_Salary_Deltex_View s where s.EmployeeStatus='Active' order by s.PunchCardNo", con);
        }
        SqlDataAdapter da = new SqlDataAdapter(cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        if (dt.Rows.Count > 0)
        {

            ComboCardNo.DataSource = dt;
            ComboCardNo.DataTextField = "PunchCardNo";
            ComboCardNo.DataValueField = "PunchCardNo";
            ComboCardNo.DataBind();
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        if (ComboCardNo.SelectedValue != "")
        {
            LoadDataFromSQLDB_RAW(ComboCardNo.SelectedValue, DateTime.Parse(txtfromdate.Text));
        }
        else
        {
            LoadDataFromSQLDB_RAWMonth(DateTime.Parse(txtfromdate.Text));
        }
    }
    SqlConnection Con = new SqlConnection(@"Data Source=172.16.0.31;Initial Catalog=EOTHRMSDB;Persist Security Info=True;User ID=sa;Password=row@129");
    void LoadDataFromSQLDB_RAW(string p_cardno,DateTime fd)
    {
        
        //SqlConnection Con = new SqlConnection("Data Source=Kormee-db;Initial Catalog=EOTHRMSDB;User ID=sa;Password=itadmin@1");
        SqlCommand Cmd = new SqlCommand("select Distinct '1' as doorno, CardNo , Format(PunchTime, 'yyyy/MM/dd') as PunchDate,  Format(PunchTime, 'HH:mm:ss') as PunchTime, sl from InOut_Info_Tab_Backup where CardNo = '"+p_cardno+"' and Datepart(yyyy, PunchTime) = '" + fd.Year + "' and Datepart(MM, PunchTime) = '" + fd.Month + "' order by sl ASC", Con);
        //SqlCommand Cmd = new SqlCommand("select Distinct '4' + '#' + CardNo + '#' + Format(PunchTime, 'yyyy/MM/dd') + '#' + Format(PunchTime, 'HH:mm:ss') as PTime, CardNo from InOut_Info_Tab where Datepart(yyyy, PunchTime) = '" + d.Year + "' and Datepart(MM, PunchTime) = '" + d.Month + "' and Datepart(dd, PunchTime) = '" + d.Day + "' order by Cardno ASC", Con);
        SqlDataAdapter da = new SqlDataAdapter(Cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        GridView1.DataSource = dt;
        GridView1.DataBind();

    }
    void LoadDataFromSQLDB_RAWMonth(DateTime fd)
    {
        
        //SqlConnection Con = new SqlConnection("Data Source=Kormee-db;Initial Catalog=EOTHRMSDB;User ID=sa;Password=itadmin@1");
        SqlCommand Cmd = new SqlCommand("select Distinct '1' as doorno, CardNo , Format(PunchTime, 'yyyy/MM/dd') as PunchDate,  Format(PunchTime, 'HH:mm:ss') as PunchTime, sl from InOut_Info_Tab where Datepart(yyyy, PunchTime) = '" + fd.Year + "' and Datepart(MM, PunchTime) = '" + fd.Month + "' and Datepart(DD, PunchTime) = '" + fd.Day + "' order by sl ASC", Con);
        //SqlCommand Cmd = new SqlCommand("select Distinct '4' + '#' + CardNo + '#' + Format(PunchTime, 'yyyy/MM/dd') + '#' + Format(PunchTime, 'HH:mm:ss') as PTime, CardNo from InOut_Info_Tab where Datepart(yyyy, PunchTime) = '" + d.Year + "' and Datepart(MM, PunchTime) = '" + d.Month + "' and Datepart(dd, PunchTime) = '" + d.Day + "' order by Cardno ASC", Con);
        SqlDataAdapter da = new SqlDataAdapter(Cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        GridView1.DataSource = dt;
        GridView1.DataBind();

    }

    protected void Linkbtnexport_Click(object sender, EventArgs e)
    {
        Response.Clear();
        Response.Buffer = true;
        Response.ContentType = "application/ms-excel";
        Response.AddHeader("content-disposition", string.Format("attachment;filename={0}.xls", "RawData"));
        Response.Charset = "";

        StringWriter str = new StringWriter();
        HtmlTextWriter htw = new HtmlTextWriter(str);

        GridView1.RenderControl(htw);
        Response.Output.Write(str);
        Response.End();
    }

    public override void VerifyRenderingInServerForm(Control control)
    {
        
    }

}
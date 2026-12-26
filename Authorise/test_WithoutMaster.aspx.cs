using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_test_WithoutMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

   
    void LoadDataFromHanduree()
    {
        DateTime d = DateTime.Parse("4/4/2023"); // where Datepart(yyyy, sdate) = '" + d.Year + "' and Datepart(MM, sdate) = '" + d.Month + "' and Datepart(dd, sdate) = '" + d.Day + "'"
        int dd = d.Day, mm = d.Month; string mmf = "", ddf = "";
        if (dd <= 9) { ddf = "0" + dd.ToString(); } else { ddf = dd.ToString(); }
        if (mm <= 9) { mmf = "0" + mm.ToString(); } else { mmf = mm.ToString(); }

        string formatD = d.Year + "/" + mmf + "/" + ddf;
        OleDbConnection con = null; OleDbCommand cmd = null;
        int projectid = (int)Session["projectid"];
        if (projectid == 3995)
        {
            //OleDbConnection con = new OleDbConnection(@"Provider = Microsoft.Jet.OLEDB.4.0; Data Source = F:\software\accesspv\HDTA_a.MDB;Jet OLEDB:Database Password=ACC2583; Persist Security Info = True");
            con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=\\172.26.0.211\hs8000\HDTA_a.MDB; Jet OLEDB:Database Password=ACC2583; Persist Security Info=True");
            
            cmd = new OleDbCommand("select doorno,event_card As CardNo , Format(sdate, 'MM/dd/yyyy') +' '+ stime as CheckTime, ' ' as Status,stime from rsa241 where  sdate= '" + formatD + "' order by stime ASC", con);
          
        }
        else if (projectid == 5)
        {
            //OleDbConnection con = new OleDbConnection(@"Provider = Microsoft.Jet.OLEDB.4.0; Data Source = F:\software\accesspv\HDTA_a.MDB;Jet OLEDB:Database Password=ACC2583; Persist Security Info = True");
            con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=\\172.16.0.41\HS8000\HDTA_a.MDB; Jet OLEDB:Database Password=ACC2583; Persist Security Info=True");
           
            //OleDbConnection con = new OleDbConnection(@"Provider = Microsoft.Jet.OLEDB.4.0; Data Source = D:\AttendanceDataPGA\HS8000\HDTA_a.MDB;Jet OLEDB:Database Password=ACC2583; Persist Security Info = True");
            cmd = new OleDbCommand("select doorno,event_card As CardNo , Format(sdate, 'MM/dd/yyyy') +' '+ stime as CheckTime, ' ' as Status,stime from rsa241 where  sdate= '" + formatD + "' order by stime ASC", con);
           
        }
        OleDbDataAdapter olda = new OleDbDataAdapter(cmd);
        DataTable dt1 = new DataTable();
        olda.Fill(dt1);
        GridView gv = new GridView();
        gv.DataSource = dt1;
        gv.DataBind();
        DataTable dt = new DataTable();
        dt.Columns.Add("doorno");
        dt.Columns.Add("CardNo");
        dt.Columns.Add("CheckTime");
        dt.Columns.Add("Status");

        foreach (GridViewRow row in gv.Rows)
        {
            //{ StoreOfficerDate = s.StoreOfficerDate.Value.ToShortDateString(), s.ChallanID, s.ChallanNo, SupName = s.SupName, Description = s.ItemName, QtyGrn = s.qtygrn };
            int i = row.RowIndex;
            DataRow dr = dt.NewRow();
            dr["doorno"] = gv.Rows[i].Cells[0].Text;
            dr["CardNo"] = gv.Rows[i].Cells[1].Text;
            dr["CheckTime"] = gv.Rows[i].Cells[2].Text;
            dr["Status"] = gv.Rows[i].Cells[3].Text;
            dt.Rows.Add(dr);
        }
        //GridView1.DataSource = dt;
        //GridView1.DataBind();
    }
    void LoadDataFromTextFile()
    {

        string fname = "ptm01.txt";// FileUpload1.PostedFile.FileName;
        DataTable dt = new DataTable();//@"D:\Attendance Data Hunduree\PTL\ptm01.txt"
        using (System.IO.TextReader tr = File.OpenText((@"D:\Attendance Data Hunduree\PTL\" + fname + "")))
        {
            string line;
            //add new list of string arrey
            List<string[]> lststr = new List<string[]>();
            while ((line = tr.ReadLine()) != null)
            {
                string[] items = line.Trim().Split('#');
                lststr.Add(items);
            }
            int col = lststr.Max(x => x.Length);
            if (dt.Columns.Count == 0)
            {
                // Create the data columns for the data table based on the number of items
                // on the first line of the file
                for (int i = 0; i < col; i++)
                    dt.Columns.Add(new DataColumn("Column" + i, typeof(string)));
            }
            // loop the list 
            foreach (string[] item in lststr)
            {
                dt.Rows.Add(item);
            }
        }
        //show it in gridview 
        //this.GridView1.DataSource = dt;
        //this.GridView1.DataBind();
    }
    SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["EOTHRMSDBConnectionString"].ToString());

    DataClassesDataContext db = new DataClassesDataContext();
    void TempTable()
    {
        DateTime fd = DateTime.Parse("1/1/2026"), td = DateTime.Parse("1/30/2026");
        //con.Open();
        //SqlCommand cmd = new SqlCommand(" select * from Employee_PIMS_Leaved_View_Murad where FromDate >= " + fd + " and ToDate <=" + td + "", con);
        //SqlDataAdapter da = new SqlDataAdapter(cmd);
        //DataTable dt = new DataTable();
        //da.Fill(dt);

        var st = from s in db.Employee_PIMS_Leaved_View_Murads where s.FromDate >= fd && s.ToDate <= td select s;
        GridView1.DataSource = st;
        GridView1.DataBind();

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        TempTable();
        //DataTable dt = new DataTable("EMP");

        //dt.Columns.Add("Name", typeof(string));
        //dt.Columns.Add("TotalLeave", typeof(int));
        //var st = from s in db.TestTabs select s;
        //GridView2.DataSource = st;
        //GridView2.DataBind();
        //GridView gv = new GridView();
        //gv.DataSource = st;
        //gv.DataBind();
        //int totalday = 0; string name = "";
        //for (int i = 0; i < gv.Rows.Count; i++)
        //{
        //    name = gv.Rows[i].Cells[1].Text;
        //    totalday = Convert.ToInt32(gv.Rows[i].Cells[3].Text);

        //        for (int j = 0; j < totalday; j++)
        //        { 
        //        DataRow newRow = dt.NewRow();
        //        newRow["Name"] = name;
        //        newRow["TotalLeave"] = 1;
        //            dt.Rows.Add(newRow);
        //        }

        //}
        //GridView1.DataSource = dt;
        //GridView1.DataBind();
    }
}
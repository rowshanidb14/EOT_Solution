using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_Transfer_Attendance_Form : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (!IsPostBack)
        //{
            string userid = (string)Session["id"];
            if (userid != null)
            {

                var stexist = from s in db.UserLogin_Tabs
                              join o in db.UserPermission_Tabs on s.ID equals o.ID
                              where s.UserName == userid && o.FormName == "OT Process" && o.Persission == "Yes"
                              select o.ID;
                if (stexist.Count() > 0)
                {
                Button2.Enabled = true;
                }
                else
                {
                    Response.Redirect("OT_List_Monthly_Form.aspx");
                }
            }
            else
            {
                Response.Redirect("~/Login_Form.aspx");
            }
        //}
    }
    void LoadDataFromHanduree()
    {
        DateTime d = DateTime.Parse(txtdate.Text); // where Datepart(yyyy, sdate) = '" + d.Year + "' and Datepart(MM, sdate) = '" + d.Month + "' and Datepart(dd, sdate) = '" + d.Day + "'"
        int dd = d.Day, mm = d.Month; string mmf = "", ddf = "";
        if (dd <= 9) { ddf = "0" + dd.ToString(); } else { ddf = dd.ToString(); }
        if (mm <= 9) { mmf = "0" + mm.ToString(); } else { mmf = mm.ToString(); }

        string formatD = d.Year + "/" + mmf + "/" + ddf;
        OleDbConnection con = null; OleDbCommand cmd = null;
        int projectid = (int)Session["projectid"];
        if (projectid == 3995)
        {
            //OleDbConnection con = new OleDbConnection(@"Provider = Microsoft.Jet.OLEDB.4.0; Data Source = F:\software\accesspv\HDTA_a.MDB;Jet OLEDB:Database Password=ACC2583; Persist Security Info = True");
            con = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=H:\Attendance Data Hunduree\PTL\hs8000\HDTA_a.MDB; Jet OLEDB:Database Password=ACC2583; Persist Security Info=True");
            con.Open();
            cmd = new OleDbCommand("select doorno,event_card As CardNo , Format(sdate, 'MM/dd/yyyy') +' '+ stime as CheckTime, ' ' as Status,stime from rsa241 where  sdate= '" + formatD + "' order by stime ASC", con);
            con.Close();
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
        GridView1.DataSource = dt;
        GridView1.DataBind();
    }
    void LoadDataFromZK()
    {
        DateTime d = DateTime.Parse(txtdate.Text);
        SqlConnection Con = new SqlConnection("Data Source=Rowshan-PC;Initial Catalog=ZKAtt;User ID=sa;Password=row@129");
        //SqlCommand Cmd = new SqlCommand("select Distinct 4 '' CardNo, Format(CheckTime, 'yyyy/MM/dd') as CheckDate ,Format(CheckTime, 'hh:mm:ss') CheckTime from AttendanceData_View where Datepart(yyyy, CheckTime) = '" + d.Year + "' and Datepart(MM, CheckTime) = '" + d.Month + "' and Datepart(dd, CheckTime) = '" + d.Day + "' and CardNo in (09147220,000355671, 004902830, 000854766, 000163276) order by Cardno ASC", Con);

        SqlCommand Cmd = new SqlCommand("select Distinct  '00'+CardNo as CardNo, Format(CheckTime, 'yyyy/MM/dd HH:mm:ss') as PunchTime, ' ' as Status  from AttendanceData_View where Datepart(yyyy, CheckTime) = '" + d.Year + "' and Datepart(MM, CheckTime) = '" + d.Month + "' and Datepart(dd, CheckTime) = '" + d.Day + "' and CardNo in (01947220, 07581506, 15325649, 01950878) order by CardNo, PunchTime ASC", Con);
        SqlDataAdapter da = new SqlDataAdapter(Cmd);
        DataTable dt = new DataTable();
        da.Fill(dt);
        GridView1.DataSource = dt;
        GridView1.DataBind();
    }
    void LoadDataFromTextFile()
    {

        string fpath = Server.MapPath("~/TempFile/");
        string fname = System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
        DataTable dt = new DataTable();//@"D:\Attendance Data Hunduree\PTL\ptm01.txt"
        using (System.IO.TextReader tr = File.OpenText(fpath + fname))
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
        this.GridView1.DataSource = dt;
        this.GridView1.DataBind();

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Text File")
        {
            string strFilePath = "~/TempFile/" + FileUpload1.FileName;
            if (File.Exists(strFilePath))
            {
                Label1.Text = FileUpload1.FileName + " already exists on the server!";
            }
            else
            {
                //To load data from local drive or network drive do the following
                //Go to Manage > IIS > Select your Website> in the right pan click on virtual directory > add a virtual directory.
                FileUpload1.SaveAs(Server.MapPath("~/TempFile/" + FileUpload1.FileName));
                Label1.Text = "";
                LoadDataFromTextFile();
            }
        }
        else
        {
            LoadDataFromHanduree();
            //LoadDataFromZK();
            //string a = "123456789";
            //Label1.Text = a.Substring(2);
        }
        //RadioButtonList1.Enabled = false;

    }
    DataClassesDataContext db = new DataClassesDataContext();
    protected void Button2_Click(object sender, EventArgs e)
    {
        string cardno = "", cardnoqltx = ""; DateTime pdate = DateTime.Now, intime = DateTime.Now; int projectid = (int)Session["projectid"], userid = (int)Session["userSL"];
        if (RadioButtonList1.SelectedValue == "Text File")
        {
            for (int i = 0; i < GridView1.Rows.Count; i++)
            {
                cardno = GridView1.Rows[i].Cells[1].Text;
                intime = Convert.ToDateTime(GridView1.Rows[i].Cells[2].Text + " " + GridView1.Rows[i].Cells[3].Text);

                var stexist = from s in db.InOut_Info_Tabs where s.CardNo == cardno && s.PunchTime == intime select s.CardNo;
                if (stexist.Count() < 1)
                {
                    var st = new InOut_Info_Tab
                    {
                        CardNo = cardno,
                        PunchTime = intime,
                        UnitID = projectid,
                        Remarks = txtdate.Text,
                        UserID= userid
                    };
                    db.InOut_Info_Tabs.InsertOnSubmit(st);
                    db.SubmitChanges();
                    //GridView1.Rows[i].Cells[3].Text = "Success";
                }
                else
                {
                    GridView1.Rows[i].Cells[3].Text = "Alredy Exist";
                }
            }
            Label1.Text = "Successfully Uploaded";
        }
        else
        {
            for (int i = 0; i < GridView1.Rows.Count; i++)
            {
                cardno = GridView1.Rows[i].Cells[1].Text;
                intime = Convert.ToDateTime(GridView1.Rows[i].Cells[2].Text);

                var stexist = from s in db.InOut_Info_Tabs where s.CardNo == cardno && s.PunchTime == intime select s.CardNo;
                if (stexist.Count() < 1)
                {
                    var st = new InOut_Info_Tab
                    {
                        CardNo = cardno,
                        PunchTime = intime,
                        UnitID = projectid,
                        Remarks = txtdate.Text,
                        UserID = userid
                    };
                    db.InOut_Info_Tabs.InsertOnSubmit(st);
                    db.SubmitChanges();
                    //GridView1.Rows[i].Cells[3].Text = "Success";
                }
                else
                {
                    GridView1.Rows[i].Cells[3].Text = "Alredy Exist";
                }

            }
        }
    }

    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "Text File")
        {
            FileUpload1.Visible = true;
            txtdate.Visible = false;
        }
        else
        {
            FileUpload1.Visible = false;
            txtdate.Visible = true;
        }
    }


}
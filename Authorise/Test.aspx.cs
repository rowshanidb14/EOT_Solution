using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_Test : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    Class1 cls = new Class1();
    protected void Button1_Click(object sender, EventArgs e)
    {
        //Label2.Text = cls.LockedStatus();
        LoadDataFromKormeePIMS();
    }
    void LoadDataFromKormeePIMS()
    {

        string fname = FileUpload1.PostedFile.FileName;
        DataTable dt = new DataTable();//@"D:\Attendance Data Hunduree\PTL\ptm01.txt"
        using (System.IO.TextReader tr = File.OpenText((@"H:\Attendance Data Hunduree\PTL\"+fname+"")))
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

    protected void Button2_Click(object sender, EventArgs e)
    {
        DateTime d = DateTime.Parse("1/1/2027"), d1 = d, d2 = d;
        for (int j = 0; j < 31; j++)
        {

            var st = new DateOfMonth
            {
                DOM = d1,
                MonthName = d2,
            };
            db.DateOfMonths.InsertOnSubmit(st);
            db.SubmitChanges();
            d = d1;
            d1 = d.AddDays(1);
        }
    }
    DataClassesDataContext db = new DataClassesDataContext();
    void InsertIntoEmpInfo_PML()
    {
        string DisplayEmployeeCode="", EmployeeCode = "", EmployeeName = "", Department = "", SectionInfo = "", StaffCategory = "", EmployeeState = "", EmployeeStatus = ""; DateTime doj = DateTime.Now;
        

        for (int i = 0; i < GridView1.Rows.Count; i++)
        {
            if (i == 2)
            {
                break;
            }
            else
            {
                //DisplayEmployeeCode = GridView1.Rows[i].Cells[0].Text;
                //EmployeeCode = GridView1.Rows[i].Cells[1].Text;
                //EmployeeName = GridView1.Rows[i].Cells[2].Text;
                //Department = GridView1.Rows[i].Cells[3].Text;
                //SectionInfo = GridView1.Rows[i].Cells[4].Text;
                //StaffCategory = GridView1.Rows[i].Cells[5].Text;
                //EmployeeState = GridView1.Rows[i].Cells[6].Text;
                //EmployeeStatus = GridView1.Rows[i].Cells[7].Text;
                //doj = Convert.ToDateTime(GridView1.Rows[i].Cells[8].Text);
                //var st = new EmployeePIMSInfo
                //{
                //    DisplayEmployeeCode = DisplayEmployeeCode,
                //    EmployeeCode = EmployeeCode,
                //    EmployeeName = EmployeeName,
                //    Department = Department,
                //    Section_Info = SectionInfo,
                //    Staff_Category = StaffCategory,
                //    EmployeeState = EmployeeState,
                //    EmployeeStatus = EmployeeStatus,
                //    DOJ = doj,
                //};
                //db.EmployeePIMSInfos.InsertOnSubmit(st);
                //db.SubmitChanges();
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_PaymentSheetChangeFactoryForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string userid = (string)Session["id"];
            if (userid != null)
            {
                var stexist = from s in db.UserLogin_Tabs
                              join o in db.UserPermission_Tabs on s.ID equals o.ID
                              where s.UserName == userid && o.FormName == "OT Process" && o.Persission == "Yes"
                              select o.ID;
                if (stexist.Count() > 0)
                {
                    lblno.Visible = false;
                    ComboDisplayCode.Visible = false;
                }
                else
                {
                    Response.Redirect("PermissionDenied.aspx");
                }
            }
            else
            {
                Response.Redirect("~/Login_Form.aspx");
            }
        }
    }
    DataClassesDataContext db = new DataClassesDataContext();
    protected void Button1_Click(object sender, EventArgs e)
    {
        int projectid = (int)Session["projectid"];
        if (RadioButtonList1.SelectedValue == "ALL")
        {
            DateTime d = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.PaymentSheetFreezeTabs
                     where s.Y == d.Year && s.M == d.Month && s.UnitID_OT == projectid && s.UnitID != s.UnitID_OT
                     select new { s.SL, s.EmployeeCode, s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.Y, s.M, s.OT_Rate_P_H, s.Total_Meal, s.TotalAmountBuf, Break_hour_amt = s.BreakAmount, s.PayableWithoutMeal, Payable = s.PayableAmount, s.UnitID, s.UnitID_OT, s.Eligible_Pay, MSG = "" };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }
        else
        {
            DateTime d = DateTime.Parse(txtfromdate.Text);
            var st = from s in db.PaymentSheetFreezeTabs
                     where s.DisplayEmployeeCode == ComboDisplayCode.SelectedValue && s.Y == d.Year && s.M == d.Month && s.UnitID_OT == projectid && s.UnitID != s.UnitID_OT
                     select new { s.SL, s.EmployeeCode, s.DisplayEmployeeCode, s.EmployeeName, s.Department, s.Section_Info, s.Y, s.M, s.OT_Rate_P_H, s.Total_Meal, s.TotalAmountBuf, Break_hour_amt = s.BreakAmount, s.PayableWithoutMeal, Payable = s.PayableAmount, s.UnitID, s.UnitID_OT, s.Eligible_Pay, MSG = "" };
            GridMainView.DataSource = st;
            GridMainView.DataBind();
        }

    }

    protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (RadioButtonList1.SelectedValue == "ALL")
        {
            lblno.Visible = false;
            ComboDisplayCode.Visible = false;
        }
        else
        {
            lblno.Visible = true;
            ComboDisplayCode.Visible = true;
        }
    }
    Class1 cls = new Class1();
    protected void Button2_Click(object sender, EventArgs e)
    {
        try
        {

            string employeecode = ""; DateTime d = DateTime.Now, pdate = DateTime.Now, Lockmonth = DateTime.Now, intime = DateTime.Now, outtime = DateTime.Now, outtimebuffer = DateTime.Now, intimebuffer = DateTime.Now;
            int sl = 0, projectid = (int)Session["projectid"], y = 0, m = 0;

            for (int i = 0; i < GridMainView.Rows.Count; i++)
            {
                CheckBox chbox = ((CheckBox)GridMainView.Rows[i].FindControl("chb1"));
                if (chbox.Checked == true)
                {
                    y = Convert.ToInt32(GridMainView.Rows[i].Cells[7].Text);
                    m = Convert.ToInt32(GridMainView.Rows[i].Cells[8].Text);
                    sl = Convert.ToInt32(GridMainView.Rows[i].Cells[1].Text);
                    string LockStatus = cls.LockedStatus(y, m);
                    if (LockStatus == "Locked")
                    {
                        GridMainView.Rows[i].Cells[17].Text = "Locked";
                    }
                    else
                    {
                        var stexist = from s in db.PaymentSheetFreezeTabs
                                      where s.SL == sl && s.UnitID_OT == projectid && s.UnitID != s.UnitID_OT
                                      select s.EmployeeCode;
                        if (stexist.Count() > 0)
                        {
                            var st = (from s in db.PaymentSheetFreezeTabs
                                      where s.SL == sl && s.UnitID_OT == projectid && s.UnitID != s.UnitID_OT
                                      select s).First();
                            st.UnitID = projectid;
                            st.UnitChangeDate = DateTime.Now;
                            st.InserUser = (string)Session["id"];
                            db.SubmitChanges();
                            GridMainView.Rows[i].Cells[17].Text = "Success";
                        }

                    }
                }
            }
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "script", "alert('" + ex.Message + "');", true);
        }
    }


}
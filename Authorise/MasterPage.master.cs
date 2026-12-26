using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Authorise_MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string userid = (string)Session["id"];
            if (userid != null)
            {
                //lbluserid.Text = userid;
            }
            else
            {
                Response.Redirect("~/Login_Form.aspx");
            }
        }


            //if (!IsPostBack)
            //{
            //    lbluserloginid.Text = Class1.userloginid;
            //    if (Class1.logoutchk == "Logout")
            //    {
            //        lbluserloginid.Text = "";
            //        Response.Redirect("~/Login_Form.aspx");
            //    }
            //    else
            //    {
            //        if (lbluserloginid.Text == "")
            //        {
            //            lbluserloginid.Text = "";
            //            Response.Redirect("~/Login_Form.aspx");
            //        }
            //        else
            //        {


            //            if (Class1.userloginid != "")
            //            {
            //                lbluserloginid.Text = Class1.userloginid;
            //                lbldept.Text = Class1.dept;
            //                Session["id"] = lbluserloginid.Text;
            //                Session["dept"] = lbldept.Text;
            //            }
            //            else if (Class1.userloginid == "")
            //            {
            //                Class1.userloginid = lbluserloginid.Text;
            //                Class1.dept = lbldept.Text;
            //                Session["id"] = lbluserloginid.Text;
            //                Session["dept"] = lbldept.Text;
            //            }
            //            else
            //            {
            //                Response.Redirect("~/Login_Form.aspx");
            //            }
            //        }
            //    }
            //}
        }
    protected void Linkbtnlogout_Click(object sender, EventArgs e)
    {
        if (Class1.userloginid != null)
        {
            //var st = (from s in db.UserInformations where s.BoothIDNO == (string)Session["boothidno"] select s).First();
            //st.LoginStatus = false; db.SubmitChanges();
            Class1.userloginid = "";
            Class1.logoutchk = "logout";
            HttpContext.Current.Response.Cookies.Remove(FormsAuthentication.FormsCookieName);
            HttpContext.Current.Session.Clear();
            HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            HttpContext.Current.Response.Cache.SetExpires(DateTime.Now.AddSeconds(-1));
            HttpContext.Current.Response.Cache.SetNoStore();
            HttpContext.Current.Response.AppendHeader("Pragma", "no-cache");
            Response.Buffer = true;
            Response.ExpiresAbsolute = DateTime.Now.AddDays(-1);
            // set expiry date in the past 
            Response.Expires = -1;
            Response.CacheControl = "no-cache";
            Response.Cache.SetNoStore();
            Response.AppendHeader("Pragma", "no-cache");
            Response.AppendHeader("Cache-Control", "no-cache");
            Response.CacheControl = "no-cache";
            Response.Expires = -1;
            Response.ExpiresAbsolute = new DateTime(1900, 1, 1);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Redirect("~/Login_Form.aspx");
        }
        else
        {
            Response.Redirect("~/Login_Form.aspx");
        }
    }

    protected void btnCatalogMaster_Click(object sender, EventArgs e)
    {
        Response.Redirect(Request.RawUrl.ToString());
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

/// <summary>
/// Summary description for Class1
/// </summary>
public class Class1
{
    public static string userloginid;

    public static string logoutchk;
    public static string dept;

    DataClassesDataContext db = new DataClassesDataContext();
    public string LockedStatus(int Y, int M)
    {
        string LStatus = "";
        var stlock = (from s in db.Lock_Transaction_Tabs where s.MonthName.Value.Month == M && s.MonthName.Value.Year == Y select s).First();
        LStatus = stlock.LockStatus;

        return LStatus;

    }
}


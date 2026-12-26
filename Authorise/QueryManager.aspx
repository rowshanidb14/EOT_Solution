<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="QueryManager.aspx.cs" Inherits="Authorise_QueryManager" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <div align="center" style="font-size:larger">
         Query Manager</div>
    <hr />

    <table style="width:100%">
        <tr>
            <td align="right" style="width:80%">
                <asp:TextBox ID="TextBox1" runat="server" Height="77px" TextMode="MultiLine" 
         Width="781px">select EmployeeCode, PunchDate, InTime, OutTime, DATEPART(Hour,OTHour) as OTHour,InTimeBuffer, OutTimeBuffer, Datepart(Hour,OTHourBuffer) as OTHourBuffer  from InOut_OT_Tab where DATEPART(MM, PunchDate)=12 and DATEPART(yyyy, PunchDate)=2023 and DATEPART(HOUR , InTimeBuffer)<8 and DATEPART(hour,OTHourBuffer) + DATEPART(MINUTE,OTHourBuffer) =0 and InsertType='A' order by EmployeeCode, PunchDate</asp:TextBox>
            </td>
            <td style="width:20%">
                <asp:Button ID="Button1" runat="server" Text="Search" Font-Bold="True" Height="60px" Width="93px" OnClick="Button1_Click" />
            </td>
        </tr>
    </table>
  
    <hr />
    <div align="center">
     
        <asp:Label ID="Label1" runat="server"></asp:Label>
        <asp:GridView ID="GridView1" runat="server"></asp:GridView>
    </div>
</asp:Content>


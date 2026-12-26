<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="MissPunchReportDateSearchForm.aspx.cs" Inherits="Authorise_MissPunchReportDateSearchForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
   
            <div align="center" style="background-color: #D4D4D4; font-size: large;" >Daily Attendance Report Search Form</div>

            <br />
    <div align="center">
        <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" Width="1031px" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged" AutoPostBack="True">
            <asp:ListItem>All Employee Raw</asp:ListItem>
            <asp:ListItem Selected="True">Mispunch Raw</asp:ListItem>
            <asp:ListItem>Mispunch Raw Monthly</asp:ListItem>
            <asp:ListItem>Post Process</asp:ListItem>
            <asp:ListItem>All Employee Process</asp:ListItem>
            <asp:ListItem>Mispunch Raw Department Wise</asp:ListItem>
        </asp:RadioButtonList></div>
            <br />
            <div align="center">
                <asp:Label ID="lblpunchtype" runat="server" Text="Punch Type"></asp:Label>
                <asp:DropDownList ID="DropDownList1" runat="server">
                    <asp:ListItem>All</asp:ListItem>
                    <asp:ListItem>A</asp:ListItem>
                    <asp:ListItem>Change</asp:ListItem>
                    <asp:ListItem>M</asp:ListItem>
                </asp:DropDownList>
                <asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
                        &nbsp; &nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="140px"></asp:TextBox>
                        &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtfromdate" />
                &nbsp;
                <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="SEARCH" Width="112px" onclick="Button1_Click" BackColor="#000066" ForeColor="White" />
                        
                &nbsp;
                <asp:Button ID="Button2" runat="server" Font-Bold="True" Font-Size="Medium" OnClick="Button2_Click" Text="Report" Width="99px" />
                        
                <br />
                <div runat="server" style="overflow:scroll; height: 361px; width:1100px">
                     <asp:GridView ID="GridMainView" runat="server" AutoGenerateColumns="False" Width="980px">
                            <Columns>
                                <asp:BoundField DataField="DisplayEmployeeCode" HeaderText="DisplayCode" />
                                <asp:BoundField DataField="EmployeeName" HeaderText="EmployeeName" />
                                <asp:BoundField DataField="Department" HeaderText="Department" />
                               <asp:BoundField DataField="Section_Info" HeaderText="Section_Info" />
                                <asp:BoundField DataField="InsertType" HeaderText="InsertType" />
                                <asp:BoundField DataField="PunchDate" HeaderText="Date" />
                                <asp:BoundField DataField="InTime" HeaderText="InTime" />
                                <asp:BoundField DataField="OutTime" HeaderText="OutTime" />
                                <asp:BoundField DataField="EOT_hour" HeaderText="EOT_hour" />
                                <asp:BoundField DataField="IntimeBuf" HeaderText="IntimeBuf" />
                                <asp:BoundField DataField="OutTimeBuf" HeaderText="OutTimeBuf" />
                                <asp:BoundField DataField="EOT_hourBuf" HeaderText="EOT_hourBuf" />
                               <%-- <asp:BoundField DataField="Amount" HeaderText="Amount" />--%>

                            </Columns>
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                        </asp:GridView>   
                    </div>
                <div><asp:LinkButton ID="LinkButton5" runat="server" Font-Bold="True" 
                            onclick="LinkButton5_Click">Export To Excel</asp:LinkButton></div>
            </div>
      
</asp:Content>


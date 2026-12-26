<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="TopSheetSearch_Form.aspx.cs" Inherits="Authorise_TopSheetSearch_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
   
            <div align="center" style="background-color: #D4D4D4; font-size: large;" >Daily Attendance TopSheet Form</div>

            <br />
            <br />
    <div align="center">
        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" Font-Size="Small" onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" RepeatDirection="Horizontal" Width="644px">
            <asp:ListItem Selected="True">ALL Unfreeze</asp:ListItem>                
            <asp:ListItem >ALL Freezed</asp:ListItem>
                        <asp:ListItem>Department Unfreeze</asp:ListItem>
            <asp:ListItem>Department Freezed</asp:ListItem>
                        </asp:RadioButtonList>
        <br />
    </div>
            <div align="center">
                <asp:Label ID="lbldepartment" runat="server" Text="Select Department"></asp:Label>
                <ajaxToolkit:ComboBox ID="ComboDepartment" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>

                <asp:Label ID="lblfrom" runat="server" Text="Select Month"></asp:Label>
                        &nbsp; &nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="140px"></asp:TextBox>
                        &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtfromdate" />
                &nbsp;
                <asp:Button ID="Button3" runat="server" Font-Bold="True" OnClick="Button3_Click" Text="Get in View" />
&nbsp;
                <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="SEARCH" Width="112px" onclick="Button1_Click" BackColor="#000066" ForeColor="White" />

                            &nbsp;&nbsp;
                     <asp:Button ID="Button2" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="Search Top Sheet" Width="153px" onclick="Button2_Click" BackColor="#000066" ForeColor="White" />   
                <br />
                <br />
                <asp:GridView ID="GridView1" runat="server">
                </asp:GridView>
                <br />
            </div>
    <div>
        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">Export to Excel</asp:LinkButton>
    </div>
</asp:Content>


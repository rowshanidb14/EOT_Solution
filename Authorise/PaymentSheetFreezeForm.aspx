<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="PaymentSheetFreezeForm.aspx.cs" Inherits="Authorise_PaymentSheetFreezeForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
         <title></title>
    <style type="text/css">
        
        .modal
{
    position: fixed;
    z-index: 999;
    height: 100%;
    width: 100%;
    top: 0;
    background-color: rgba(0,0,0,0.4);
}
.center
{
    z-index: 1000;
    margin: 300px auto;
    padding: 10px;
    width: 130px;
    background-color: White;
    border-radius: 10px;
    background-color: rgba(0,0,0,0.4);
    -moz-opacity: 1;
}
.center img
{
    height: 128px;
    width: 128px;
}

    </style>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="../site photo/loader.gif" />
        </div>
    </div>
    </ProgressTemplate>
</asp:UpdateProgress>
    
   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <div align="Center" style="font-size:x-large; background-color: #D4D4D4">
        Payment Sheet Freeze Form
    </div>
    <div align="Center">
        <div align="Center">

            <asp:RadioButtonList ID="RadioButtonList1" RepeatDirection="Horizontal" runat="server" Width="429px" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged">
                <asp:ListItem Selected="True">New</asp:ListItem>
                <asp:ListItem>Get Freezed</asp:ListItem>
                <asp:ListItem>Get Individual</asp:ListItem>
            </asp:RadioButtonList>

        </div>
        <br />
        <asp:Label ID="lbldisplaycode" runat="server" Text="Display Code"></asp:Label>
        &nbsp;<ajaxToolkit:ComboBox ID="ComboDisplayCode" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
        &nbsp;<asp:Label ID="lblfrom" runat="server" Text="Select Month"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="220px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtfromdate" />&nbsp;<asp:Button ID="Button1" runat="server" Text="Load Data" OnClick="Button1_Click" /> &nbsp;&nbsp;&nbsp; <asp:Button ID="Button2" runat="server" Text="Freeze Payment Sheet" OnClick="Button2_Click" />
        &nbsp;<asp:Button ID="Button3" runat="server" OnClick="Button3_Click" Text="Update" />
        <br />
        <br />
    </div>
    
    <div align="Center" style="overflow:scroll; width:100%; height:400px">
        <asp:GridView ID="GridMainView" Width="95%" runat="server" AutoGenerateColumns="False">
            <Columns>

               <asp:BoundField DataField="EmployeeCode" HeaderText="EmployeeCode" />
                <asp:BoundField DataField="DisplayEmployeeCode" HeaderText="Dis.Code" />
                <asp:BoundField DataField="EmployeeName" HeaderText="EmployeeName" />
                <asp:BoundField DataField="Department" HeaderText="Department" />
                <asp:BoundField DataField="Section_Info" HeaderText="Section_Info" />
                <asp:BoundField DataField="Y" HeaderText="Y" />
                <asp:BoundField DataField="M" HeaderText="M" />
                <asp:BoundField DataField="Total_OTHourBuf" HeaderText="Total_OTHourBuf" />
                <asp:BoundField DataField="OTMinuteBuf" HeaderText="OTMinuteBuf" />
                <asp:BoundField DataField="Basic" HeaderText="Basic" />
                <asp:BoundField DataField="OT_Rate_P_H" HeaderText="OT_Rate_P_H" />
                <asp:BoundField DataField="Total_Meal" HeaderText="Total_Meal" />
                <asp:BoundField DataField="TotalAmountBuf" HeaderText="TotalAmountBuf" />
                <asp:BoundField DataField="Break_hour_amt" HeaderText="BreakAmount" />
                <asp:BoundField DataField="PayableWithoutMeal" HeaderText="PayableWithoutMeal" />
                <asp:BoundField DataField="Payable" HeaderText="Payable" />
                <asp:BoundField DataField="UnitID" HeaderText="UnitID" />
                <asp:BoundField DataField="UnitID_OT" HeaderText="UnitID_OT" />
                <asp:BoundField DataField="Designation" HeaderText="Designation" />
                <asp:BoundField DataField="MSG" HeaderText="MSG" />
            </Columns>
        </asp:GridView>
    </div>
            </ContentTemplate>
       </asp:UpdatePanel>
    <div>
        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">Export to Excel</asp:LinkButton></div>
</asp:Content>


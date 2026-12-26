<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="OT_List_Monthly_Form.aspx.cs" Inherits="Authorise_OT_List_Monthly_Form" %>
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

        .auto-style1 {
            width: 1104px;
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
            <div align="center" style="background-color: #D4D4D4; font-size: large; "  >Monthly Summary Form</div>
            <div>
            <table style="width:100%">
            
                <tr>
                    <td align="center" >
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" 
                            RepeatDirection="Horizontal" Width="693px" Font-Size="Small">
                            <asp:ListItem>Card No</asp:ListItem>
                            <asp:ListItem Selected="True">Display Code</asp:ListItem>
                            <asp:ListItem>Employee Code</asp:ListItem>
                            <asp:ListItem>Department</asp:ListItem>
                            <asp:ListItem>Section</asp:ListItem>
                            <asp:ListItem>Date</asp:ListItem>
                            <asp:ListItem>Top 10 OT</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="lblno" runat="server" Text="Display Code"></asp:Label>
                        &nbsp; &nbsp; <asp:TextBox ID="txtno" runat="server"></asp:TextBox>
                        <ajaxToolkit:ComboBox ID="ComboDisplayCode" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        <ajaxToolkit:ComboBox ID="ComboEmployeeCode" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        <ajaxToolkit:ComboBox ID="ComboDepartment" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        <ajaxToolkit:ComboBox ID="ComboSection" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        &nbsp;&nbsp;<asp:Label ID="lblfrom" runat="server" Text="Select Month"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="200px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtfromdate" />
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="SEARCH" Width="125px" onclick="Button1_Click" BackColor="#000066" ForeColor="White" />
                        &nbsp; &nbsp;
                        <asp:Button ID="Button3" runat="server" Text="Details Report" OnClick="Button3_Click" />
                    </td>
                </tr>
                <tr>
                    <td class="style2" align="center">
                      <asp:Label ID="lbldescription" runat="server"></asp:Label>
                        
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <div runat="server" 
                            style="overflow:scroll; height: 361px; width:90%">
                        <asp:GridView ID="GridMainView" Width="95%" runat="server" AutoGenerateColumns="False" >
                            <Columns>
                                <asp:BoundField DataField="DisplayEmployeeCode" HeaderText="Dis.Code" />
                                <asp:BoundField DataField="EmployeeCode" HeaderText="Emp.Code" />
                                <asp:BoundField DataField="EmployeeName" HeaderText="EmployeeName" />
                                <asp:BoundField DataField="Department" HeaderText="Dept." />
                                <asp:BoundField DataField="Month" HeaderText="Month." />
                                <asp:BoundField DataField="_1" HeaderText="1" />
                                <asp:BoundField DataField="_2" HeaderText="2" />
                                <asp:BoundField DataField="_3" HeaderText="3" />
                                <asp:BoundField DataField="_4" HeaderText="4" />
                                <asp:BoundField DataField="_5" HeaderText="5" />
                                <asp:BoundField DataField="_6" HeaderText="6" />
                                <asp:BoundField DataField="_7" HeaderText="7" />
                                <asp:BoundField DataField="_8" HeaderText="8" />
                                <asp:BoundField DataField="_9" HeaderText="9" />
                                <asp:BoundField DataField="_10" HeaderText="10" />
                                <asp:BoundField DataField="_11" HeaderText="11" />
                                <asp:BoundField DataField="_12" HeaderText="12" />
                                <asp:BoundField DataField="_13" HeaderText="13" />
                                <asp:BoundField DataField="_14" HeaderText="14" />
                                <asp:BoundField DataField="_15" HeaderText="15" />
                                <asp:BoundField DataField="_16" HeaderText="16" />
                                <asp:BoundField DataField="_17" HeaderText="17" />
                                <asp:BoundField DataField="_18" HeaderText="18" />
                                <asp:BoundField DataField="_19" HeaderText="19" />
                                <asp:BoundField DataField="_20" HeaderText="20" />
                                <asp:BoundField DataField="_21" HeaderText="21" />
                                <asp:BoundField DataField="_22" HeaderText="22" />
                                <asp:BoundField DataField="_23" HeaderText="23" />
                                <asp:BoundField DataField="_24" HeaderText="24" />
                                <asp:BoundField DataField="_25" HeaderText="25" />
                                <asp:BoundField DataField="_26" HeaderText="26" />
                                <asp:BoundField DataField="_27" HeaderText="27" />
                                <asp:BoundField DataField="_28" HeaderText="28" />
                                <asp:BoundField DataField="_29" HeaderText="29" />
                                <asp:BoundField DataField="_30" HeaderText="30" />
                                <asp:BoundField DataField="_31" HeaderText="31" />
                                <asp:BoundField DataField="Total" HeaderText="Total" />
                            </Columns>
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                        </asp:GridView>  </div>
                        <asp:Label ID="lbltotal" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                     </table>
                </div>
    </ContentTemplate>

   </asp:UpdatePanel>
 
   
    
    <asp:LinkButton ID="LinkButton5" runat="server" Font-Bold="True" 
                            onclick="LinkButton5_Click">Export To Excel</asp:LinkButton>
</asp:Content>


<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Leave_Status_Murad.aspx.cs" Inherits="Leave_Status_Murad" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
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
            height: 29px;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
              <div>
             <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="site photo/loader.gif" />
        </div>
    </div>
    </ProgressTemplate>
</asp:UpdateProgress>
   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div align="center" style="background-color: #D4D4D4; font-size: 40px;" > <asp:Label ID="Label2" runat="server" Text="Put Key" Font-Size="Medium"></asp:Label>
                        &nbsp;<asp:TextBox ID="TextBox1" runat="server" TextMode="Password" Font-Size="Medium"></asp:TextBox>
                        <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Enable" Font-Size="Medium" /> &nbsp;Leave Search Form</div>
            <br />

            <table width="100%">
            
                <tr>
                    <td class="style2" align="center">
                        <asp:RadioButtonList ID="RadioButtonListtype" runat="server" AutoPostBack="True" Font-Size="Small" RepeatDirection="Horizontal" Width="393px" OnSelectedIndexChanged="RadioButtonListtype_SelectedIndexChanged">
                            <asp:ListItem Selected="True">Leave</asp:ListItem>
                            <asp:ListItem>Indication</asp:ListItem>
                        </asp:RadioButtonList>
                        </td>
                </tr>
                <tr>
                    <td align="center" class="auto-style1"><asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" Font-Size="Small" onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" RepeatDirection="Horizontal" Width="693px">
                            <asp:ListItem Selected="True">Designation</asp:ListItem>
                            <asp:ListItem>Display Code</asp:ListItem>
                            <asp:ListItem>Employee Code</asp:ListItem>
                            <asp:ListItem>Department</asp:ListItem>
                            
                        </asp:RadioButtonList></td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="lblno" runat="server" Text="Designation"></asp:Label>
                        <ajaxToolkit:ComboBox ID="ComboDesignation" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        <ajaxToolkit:ComboBox ID="ComboDisplayCode" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        <ajaxToolkit:ComboBox ID="ComboEmployeeCode" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        <ajaxToolkit:ComboBox ID="ComboDepartment" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        <asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="120px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtfromdate" />
                         &nbsp;&nbsp;<asp:Label ID="Label1" runat="server" Text="To Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txttodate" runat="server" Font-Size="Small" Width="120px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txttodate" />

                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="SEARCH" Width="125px" onclick="Button1_Click" BackColor="#000066" ForeColor="White" />
                    </td>
                </tr>
                <tr>
                    <td class="style2" align="center">
                        &nbsp;<asp:Label ID="lbldescription" runat="server"></asp:Label>
                        
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="center"><div runat="server" style="overflow:scroll; height: 450px; width:95%">
                          
                        <asp:GridView ID="GridMainView2" runat="server"  Width="99%" 
                            class="table table-bordered table-condensed table-responsive table-hover">
                            
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle ForeColor="Maroon" />
                        </asp:GridView>
                        
                        <asp:GridView ID="GridMainView" runat="server" AutoGenerateColumns="False" Width="99%">
                            <Columns>
                         <asp:TemplateField>
                        <HeaderTemplate>
                                     <asp:CheckBox ID="chkSelectAll" Text=" SL" runat="server" AutoPostBack="true"
                                oncheckedchanged="chkSelectAll_CheckedChanged" />
                                    </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chb1" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                                <asp:BoundField DataField="Unit" HeaderText="Unit" />
                                <asp:BoundField DataField="DisplayEmployeeCode" HeaderText="Dis.Code" />
                                <asp:BoundField DataField="EmployeeCode" HeaderText="EmpCode" />
                                <asp:BoundField DataField="EmployeeName" HeaderText="EmployeeName" />
                                <asp:BoundField DataField="Department" HeaderText="Department" />
                               <%-- <asp:BoundField DataField="Section_Info" HeaderText="Section_Info" />
                                <asp:BoundField DataField="Staff_Category" HeaderText="Staff Category" />--%>
                                <asp:BoundField DataField="Designation" HeaderText="Date" />
                              
                                <asp:BoundField DataField="WorkDate" HeaderText="WorkDate" />
                                <asp:BoundField DataField="ApprovedPTime" HeaderText="ApprovedPTime" />
                                <asp:BoundField DataField="PunchType" HeaderText="PunchType" />
                                
                                <asp:BoundField DataField="IsManual" HeaderText="IsManual" />
                                <asp:BoundField HeaderText="MSG" />
                                <asp:BoundField DataField="ShiftID" HeaderText="ShiftID" />
                                <asp:BoundField DataField="ShiftType" HeaderText="ShiftType" />
                            </Columns>
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                        </asp:GridView>


                                       </div>
                       
                     
                        &nbsp; <asp:Button ID="btn_save" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="Remove I" Width="125px" onclick="btn_save_Click" BackColor="#000066" ForeColor="White" />&nbsp;&nbsp;
                        <asp:Label ID="lbltotal" runat="server" Text=""></asp:Label>
                        &nbsp;
                    </td>
                </tr>
                     </table>
      

    </ContentTemplate></asp:UpdatePanel>
            <div align="center">
            <asp:LinkButton ID="linkbtnexcel" runat="server" Font-Bold="True" OnClick="linkbtnexcel_Click">Export To Excel</asp:LinkButton>
        </div>
            </div>
    </form>
</body>
</html>

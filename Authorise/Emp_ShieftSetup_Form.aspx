<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="Emp_ShieftSetup_Form.aspx.cs" Inherits="Authorise_Emp_ShieftSetup_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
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
            <div align="center" style="background-color: #D4D4D4; font-size: large;" >Employee Shieft Setup Form</div>

            <table width="100%">
            
                <tr>
                    <td align="center" class="auto-style2">
                        <asp:RadioButtonList ID="RadioButtonList2" runat="server" RepeatDirection="Horizontal" Width="200px" OnSelectedIndexChanged="RadioButtonList2_SelectedIndexChanged" AutoPostBack="True">
                            <asp:ListItem>New</asp:ListItem>
                            <asp:ListItem Selected="True">Update</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td align="center" class="auto-style2">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" Font-Size="Small" onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" RepeatDirection="Horizontal" Width="693px">
                            <asp:ListItem>Card No</asp:ListItem>
                            <asp:ListItem Selected="True">Display Code</asp:ListItem>
                            <asp:ListItem>Employee Code</asp:ListItem>
                            <asp:ListItem>Department</asp:ListItem>
                            <asp:ListItem>Section</asp:ListItem>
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
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="SEARCH" Width="125px" onclick="Button1_Click" BackColor="#000066" ForeColor="White" />
                    </td>
                </tr>
                <tr>
                    <td class="style2" align="center">
                      <asp:Label ID="lbldescription" runat="server">Select Shieft</asp:Label>
                        
                        &nbsp;
                        <asp:DropDownList ID="DropShift" runat="server" Width="350px">
                        </asp:DropDownList>
                        
                        <asp:Label ID="Label1" runat="server">Select Line</asp:Label>
                        &nbsp;
                        <asp:DropDownList ID="DropLine" runat="server" Width="200px">
                            <asp:ListItem Selected="True">Nill</asp:ListItem>
                        </asp:DropDownList>
                        &nbsp;<asp:LinkButton ID="linkbtnline" runat="server" OnClick="linkbtnline_Click">Get Line</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td align="center"><div runat="server" 
                            style="overflow:scroll; height: 401px; width:1100px">
                               
                        <asp:GridView ID="GridMainView" runat="server" AutoGenerateColumns="False" Width="1060px" OnRowDataBound="GridMainView_RowDataBound">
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
                                <asp:BoundField DataField="DisplayEmployeeCode" HeaderText="Dis.Code" />
                                <asp:BoundField DataField="EmployeeCode" HeaderText="EmpCode" />
                                <asp:BoundField DataField="EmployeeName" HeaderText="EmployeeName" />
                                <asp:BoundField DataField="Department" HeaderText="Department" />
                               <asp:BoundField DataField="Section_Info" HeaderText="Section_Info" />
                                <asp:TemplateField HeaderText="LineInfo">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="DropLine1" runat="server" Width="200px">
                                            <asp:ListItem Selected="True">Nill</asp:ListItem>
                                    </asp:DropDownList>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="ShieftName" HeaderText="ShieftName" />
                                 <asp:BoundField DataField="SStartTime" HeaderText="SStartTime" />
                                 <asp:BoundField DataField="SEndTime" HeaderText="SEndTime" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="PunchCardNo" HeaderText="PunchCardNo" />
                            </Columns>
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                        </asp:GridView> 
                                       </div>
                       
                     
                        <asp:Button ID="Button2" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="Save" Width="125px" onclick="Button2_Click" BackColor="#000066" ForeColor="White" />
                        <asp:GridView ID="GridView1" runat="server">
                        </asp:GridView>
                        <asp:Label ID="lbltotal" runat="server" Text=""></asp:Label>
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">LOAD</asp:LinkButton>
                    </td>
                </tr>
                     </table>
           

    </ContentTemplate></asp:UpdatePanel>
</asp:Content>


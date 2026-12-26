<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="OT_Meal_Entry_Form.aspx.cs" Inherits="OT_Meal_Entry_Form" %>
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
            <div align="center" style="background-color: #D4D4D4; font-size: large;">Employee Meal Entry Form</div>

            <table width="100%">
            
                <tr>
                    <td align="center" class="auto-style2">
                        <asp:RadioButtonList ID="RadioButtonList2" runat="server" RepeatDirection="Horizontal" Width="381px" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList2_SelectedIndexChanged">
                            <asp:ListItem Selected="True">Insert</asp:ListItem>
                            <asp:ListItem>Update</asp:ListItem>
                        </asp:RadioButtonList></td>
                </tr>
                <tr>
                    <td align="center" class="auto-style2">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" Font-Size="Small" onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" RepeatDirection="Horizontal" Width="741px">
                            <asp:ListItem>Card No</asp:ListItem>
                            <asp:ListItem Selected="True">Display Code</asp:ListItem>
                            <asp:ListItem>Employee Code</asp:ListItem>
                            <asp:ListItem>Department</asp:ListItem>
                            <asp:ListItem>Section</asp:ListItem>
                            <asp:ListItem>Month</asp:ListItem>
                            <asp:ListItem>Date</asp:ListItem>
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
                        &nbsp;&nbsp;<asp:Label ID="lblfrom" runat="server" Text="Select Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="160px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtfromdate" />

                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="SEARCH" Width="125px" onclick="Button1_Click" BackColor="#000066" ForeColor="White" />
                         <asp:DropDownList ID="DropMealTypeChk" runat="server">
                                            <asp:ListItem>M With 60</asp:ListItem>
                                            <asp:ListItem>M With 30</asp:ListItem>
                                            <asp:listitem>30 Only</asp:listitem>
                                            <asp:listitem>1 HH Only</asp:listitem>
                                            <asp:listitem>Meal Only</asp:listitem>

                                        </asp:DropDownList>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="linkbtngettype" runat="server" OnClick="linkbtngettype_Click">Meal Type</asp:LinkButton>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtnumberofmeal" runat="server" Width="60px"></asp:TextBox>
                        &nbsp;
                        <asp:LinkButton ID="linkbtnnumberofmeal" runat="server" OnClick="linkbtnnumberofmeal_Click">Number of Meal</asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td class="style2" align="center">
                      <asp:Label ID="lbldescription" runat="server"></asp:Label>
                        
                    </td>
                </tr>
                <tr>
                    <td align="center"><div runat="server" 
                            style="overflow:scroll; height: 361px; width:1100px">
                             
                        <asp:GridView ID="GridMainView" runat="server" AutoGenerateColumns="False" Width="980px" OnRowDataBound="GridMainView_RowDataBound">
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
                               <%-- <asp:BoundField DataField="Section_Info" HeaderText="Section_Info" />
                                <asp:BoundField DataField="Staff_Category" HeaderText="Staff Category" />--%>
                                <asp:BoundField DataField="Date" HeaderText="Date" />
                                
                                 <asp:TemplateField ItemStyle-Width="80px" HeaderText="Meal Type">
                                    <ItemTemplate>
                                        <asp:DropDownList ID="DropMealType" runat="server">
                                            <asp:ListItem>M With 60</asp:ListItem>
                                            <asp:ListItem>M With 30</asp:ListItem>
                                            <asp:listitem>30 Only</asp:listitem>
                                            <asp:listitem>1 HH Only</asp:listitem>
                                            <asp:listitem>Meal Only</asp:listitem>

                                        </asp:DropDownList>
                                        </ItemTemplate>
                                   </asp:TemplateField>
                               <asp:TemplateField ItemStyle-Width="80px" HeaderText="Total Meal">
                                    <ItemTemplate>
                                       <asp:TextBox ID="txttotmeal" Enabled="true" Width="80px" Text='<%# Bind("Total_Meal") %>'  Font-Size="Small" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                   </asp:TemplateField>
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="MSL" ItemStyle-Font-Size="Small" HeaderText="MSL" />
                                <asp:BoundField DataField="PunchCardNo" HeaderText="PunchCardNo" />
                                <asp:BoundField DataField="MealType" HeaderText="M. Type" />
                            </Columns>
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                        </asp:GridView> 
                                       </div>
                       
                     
                        <asp:Button ID="Button2" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="Insert" Width="125px" onclick="Button2_Click" BackColor="#000066" ForeColor="White" />
                        <asp:Button ID="Button3" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="Update" Width="125px"  BackColor="#000066" ForeColor="White" OnClick="Button3_Click" />
                        &nbsp;
                        <asp:Button ID="Button4" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="Delete" Width="125px"  BackColor="#000066" ForeColor="White" OnClick="Button4_Click" />
                        <asp:GridView ID="GridView1" runat="server">
                        </asp:GridView>
                        <asp:Label ID="lbltotal" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                     </table>
           

    </ContentTemplate></asp:UpdatePanel>
</asp:Content>


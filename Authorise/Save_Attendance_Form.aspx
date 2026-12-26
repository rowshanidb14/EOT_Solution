<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="Save_Attendance_Form.aspx.cs" Inherits="Authorise_Save_Attendance_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
      <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }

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
            <div align="center" style="background-color: #D4D4D4; font-size: large;" >Process Attendance Form</div>

            <table width="100%">
            
                <tr>
                    <td align="center" class="auto-style2">
                        <asp:RadioButtonList ID="RadioButtonList2" runat="server" RepeatDirection="Horizontal" Width="381px" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList2_SelectedIndexChanged">
                            <asp:ListItem Selected="True">Process</asp:ListItem>
                            <asp:ListItem>Update</asp:ListItem>
                            <asp:ListItem>Add New</asp:ListItem>
                            <asp:ListItem>Delete</asp:ListItem>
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
                            <asp:ListItem>Date</asp:ListItem>
                            <asp:ListItem>OT Hour &gt;</asp:ListItem>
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
                        &nbsp;&nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="220px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtfromdate" />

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
                                <%--<asp:BoundField DataField="InTime" HeaderText="InTime" />--%>
                                <asp:TemplateField ItemStyle-Width="80px" HeaderText="InTime">
                                    <ItemTemplate>
                                       <asp:TextBox ID="txtinhour" Enabled="false" Width="80px" Text='<%# Bind("InH") %>'  Font-Size="Small" runat="server"></asp:TextBox> 
                                        
                                    </ItemTemplate>
                                </asp:TemplateField>
                               <asp:TemplateField ItemStyle-Width="80px" HeaderText="OutTime">
                                    <ItemTemplate>
                                       <asp:TextBox ID="txtouthour" Enabled="false" Width="80px" Text='<%# Bind("OutTime") %>'  Font-Size="Small" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                   </asp:TemplateField>
                                <asp:BoundField DataField="EOT_hour" HeaderText="EOT_hour" />
                                <asp:BoundField DataField="ShieftID" HeaderText="ShieftID" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="ISL" ItemStyle-Font-Size="Small" HeaderText="ISL" />
                                <asp:BoundField DataField="PunchCardNo" HeaderText="PunchCardNo" />
                            </Columns>
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                        </asp:GridView> 
                         
                        <asp:GridView ID="GridMainView2" runat="server" AutoGenerateColumns="False" Width="980px" OnRowDataBound="GridMainView2_RowDataBound">
                            <Columns>
                         <asp:TemplateField>
                        <HeaderTemplate>
                                    <asp:CheckBox ID="chkSelectAll2" Text=" SL" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelectAll2_CheckedChanged"  />
                                    </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chb2" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                                <asp:BoundField DataField="DisplayEmployeeCode" HeaderText="Dis.Code" />
                                <asp:BoundField DataField="EmployeeCode" HeaderText="EmpCode" />
                                <asp:BoundField DataField="EmployeeName" HeaderText="EmployeeName" />
                               
                                <asp:BoundField DataField="Department" HeaderText="Department" />
                              <asp:BoundField DataField="Section" HeaderText="Section" />
                                <%--  <asp:BoundField DataField="Staff_Category" HeaderText="Staff Category" />--%>

                                 <asp:TemplateField ItemStyle-Width="80px" HeaderText="InTime">
                                    <ItemTemplate>
                                       <asp:TextBox ID="txtinhourA" ReadOnly="true" Width="80px" Text='<%# Bind("InHA") %>'  Font-Size="Small" runat="server"></asp:TextBox> 
                                    </ItemTemplate>
                                </asp:TemplateField>
                               <asp:TemplateField ItemStyle-Width="80px" HeaderText="OutTime">
                                    <ItemTemplate>
                                       <asp:TextBox ID="txtouthourA" ReadOnly="true" Width="80px" Text='<%# Bind("OutTimeA") %>'  Font-Size="Small" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                   </asp:TemplateField>

                                <asp:BoundField DataField="Date" HeaderText="Date" />
                                <%--<asp:BoundField DataField="InTime" HeaderText="InTime" />--%>
                                <asp:TemplateField ItemStyle-Width="80px" HeaderText="InTimeB">
                                    <ItemTemplate>
                                       <asp:TextBox ID="txtinhour2" Width="80px" Text='<%# Bind("InH") %>'  Font-Size="Small" runat="server"></asp:TextBox> 
                                        
                                    </ItemTemplate>
                                </asp:TemplateField>
                                 <asp:TemplateField ItemStyle-Width="80px" HeaderText="OutDate">
                                    <ItemTemplate>
                                       <asp:TextBox ID="txtoutdate"  Width="80px" Text='<%# Bind("OutDate") %>'  Font-Size="Small" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                   </asp:TemplateField>
                               <asp:TemplateField ItemStyle-Width="80px" HeaderText="OutTimeB">
                                    <ItemTemplate>
                                       <asp:TextBox ID="txtouthour2"  Width="80px" Text='<%# Bind("OutTime") %>'  Font-Size="Small" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                   </asp:TemplateField>
                                <asp:BoundField DataField="EOT_hour" HeaderText="EOT_hour" />
                                <asp:BoundField DataField="ShiftID" HeaderText="ShieftID" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                                <asp:BoundField DataField="ISL" ItemStyle-Font-Size="Small" HeaderText="ISL" />
                                <asp:BoundField DataField="PunchCardNo" HeaderText="PunchCardNo" />
                            </Columns>
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                        </asp:GridView>

                                       </div>
                       
                     
                        <asp:Button ID="Button2" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="Process" Width="125px" onclick="Button2_Click" BackColor="#000066" ForeColor="White" />
                        <asp:Button ID="Button3" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="Update" Width="125px"  BackColor="#000066" ForeColor="White" OnClick="Button3_Click" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="Button5" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="Round In Time" Width="125px"  BackColor="#000066" ForeColor="White" OnClick="Button5_Click" />
                        <asp:Button ID="Button4" Visible="false" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="Delete" Width="125px"  BackColor="#000066" ForeColor="White" OnClick="Button4_Click"
                             OnClientClick="return confirm('Are you sure you want to delete this selected lines?');"/>
                        <asp:GridView ID="GridView1" runat="server">
                        </asp:GridView>
                        <asp:Label ID="lbltotal" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                     </table>
              <ajaxToolkit:ModalPopupExtender ID="mpe" PopupControlID="pnlPopup" TargetControlID="lbldescription" PopupDragHandleControlID="Headerdiv" CancelControlID="btnClose" runat="server">
        </ajaxToolkit:ModalPopupExtender>
        <br />
   <asp:Panel ID="pnlPopup" runat="server" BackColor="White" BorderStyle="Solid" BorderColor="#000099" CssClass="auto-style1" Height="442px" 
                Width="791px" >
    <div id="Headerdiv" style="font-size:medium" class="header">
         <table style="width:100%">
             <tr style="background-color:#2FBDF1">
                 <td align="center" style="color:white" >
                     Bill Details</td>
                 <td align="right">
                     <asp:Button ID="btnclose" runat="server" CssClass="button" Text="X" />
                 </td>
             </tr>
         </table>
    </div>
    <div id="divDetails" class="body"  
           style=" width:786px; height:384px; overflow:scroll" >

   <table style="width:100%">
             <tr>
                 <td> </td>
                 <td> 
                     <asp:Label ID="Label2" runat="server" Text="Display_Emp_Code"></asp:Label>
                 </td>
                 <td><ajaxToolkit:ComboBox ID="ComboDisplayCodeNew" runat="server" Width="260px" AutoCompleteMode="SuggestAppend" DropDownStyle="DropDownList"></ajaxToolkit:ComboBox></td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
            <tr>
                 <td> </td>
                 <td> <asp:Label ID="Label3" runat="server" Text="Punch Date"></asp:Label></td>
                 <td> 
                     <asp:TextBox ID="txtpunchdate" runat="server" Font-Size="Small" Width="260px" AutoPostBack="True" OnTextChanged="txtpunchdate_TextChanged"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtpunchdate" /></td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
            <tr>
                 <td> </td>
                 <td> <asp:Label ID="Label4" runat="server" Text="In Time"></asp:Label></td>
                 <td> 
                     <asp:TextBox ID="txtintime" runat="server" Font-Size="Small" Width="260px"></asp:TextBox></td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
       <tr>
                 <td style="width:130px" > &nbsp;</td>
                 <td > <asp:Label ID="Label1" runat="server" Text="Punch Date Out"></asp:Label></td>
                 <td class="auto-style1"> 
                     <asp:TextBox ID="txtpunchdateout" runat="server" Font-Size="Small" Width="260px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtpunchdateout" /></td></td>
                 <td >&nbsp;</td>
                 <td >&nbsp;</td>
             </tr>
             <tr>
                 <td style="width:130px"></td>
                 <td>
                     <asp:Label ID="Label5" runat="server" Text="Out Time"></asp:Label>
                 </td>
                 <td class="auto-style1">
                     <asp:TextBox ID="txtouttime" runat="server" Font-Size="Small" Width="260px"></asp:TextBox>
                 </td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
             <tr>
                 <td>&nbsp;</td>
                 <td><asp:Label ID="Label10" runat="server" Text="Remarks"></asp:Label></td>
                 <td colspan="3" >
                     <asp:TextBox ID="txtuserremarks" runat="server" Width="260px"></asp:TextBox>
                 </td>
             </tr>
             <tr>
                 <td>&nbsp;</td>
                 <td>Meal</td>
                 <td>
                     <asp:RadioButtonList ID="RadioButtonList3" runat="server" RepeatDirection="Horizontal" Width="361px">
                         <asp:ListItem Selected="True">Only Meal</asp:ListItem>
                         <asp:ListItem>Meal with Break</asp:ListItem>
                         <asp:ListItem>No Meal</asp:ListItem>
                     </asp:RadioButtonList> </td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
      
             
             <tr>
                 <td>&nbsp;</td>
                 <td>
                     
                 </td>
                 <td><asp:Button ID="btnsenditem" runat="server" Text="Save" Height="31px" Width="100px" OnClick="btnsenditem_Click" Font-Bold="True" />
                     </td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
         </table>
        <div style="overflow:scroll; width:750px; height:300px">
        <asp:GridView ID="GridbillsendView" runat="server" Width="754px" Font-Size="Small" AutoGenerateColumns="False">
            <HeaderStyle BackColor="#003399" ForeColor="White" />
            <Columns>
                <asp:BoundField DataField="ISL" HeaderText="ISL" />
                <asp:BoundField DataField="DisplayEmployeeCode" HeaderText="DisplayEmployeeCode" />
                <asp:BoundField DataField="EmployeeCode" HeaderText="EmployeeCode" />
                <asp:BoundField DataField="EmployeeName" HeaderText="EmployeeName" />
                <asp:BoundField DataField="Department" HeaderText="Department" />
                <asp:BoundField DataField="Date" HeaderText="Date" />
                <asp:BoundField DataField="InH" HeaderText="InH" />
                <asp:BoundField DataField="OutTime" HeaderText="OutTime" />
                <asp:BoundField DataField="EOT_hour" HeaderText="EOT_hour" />
                <asp:TemplateField>
                    <ItemTemplate>
                       <asp:LinkButton ID="lkbtntempdelete" runat="server" OnClick="lkbtntempdelete_Click">Delete</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
            </div>
        <br />
        <asp:Label ID="lblmsg" runat="server" ForeColor="Red"></asp:Label>
         

    </div>
    <div class="footer" align="center" >
        
    </div>
   </asp:Panel>

    </ContentTemplate></asp:UpdatePanel>
</asp:Content>


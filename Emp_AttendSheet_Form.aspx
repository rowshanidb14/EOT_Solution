<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Emp_AttendSheet_Form.aspx.cs" Inherits="Emp_AttendSheet_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
         <title></title>
     <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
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
            <div align="center" style="background-color: #D4D4D4; font-size: 40px;" >&nbsp;Attendance Search Form</div>
            <br />

            <table width="100%">
            
                <tr>
                    <td align="center" class="auto-style2">
                        Select Unit&nbsp;&nbsp;&nbsp; <asp:DropDownList ID="dropprojectid" runat="server" Width="200px">
                            <asp:ListItem Value="3995">Premier 1888 Ltd.</asp:ListItem>
                            <asp:ListItem Value="4185">Premier 1888 Ltd. Unit-A</asp:ListItem>
                            <asp:ListItem Value="4187">Premier 1888 Ltd. Unit-B</asp:ListItem>
                        </asp:DropDownList>
                        <hr />
                    </td>
                </tr>
                <tr>
                    <td align="center" class="auto-style2">
                        <asp:RadioButtonList ID="RadioButtonList2" runat="server" Font-Size="Small" RepeatDirection="Horizontal" Width="362px" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList2_SelectedIndexChanged">
                            <asp:ListItem Selected="True">List Mode</asp:ListItem>
                            <asp:ListItem>Monthly Summary </asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr>
                    <td align="center" class="auto-style2">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" Font-Size="Small" onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" RepeatDirection="Horizontal" Width="762px">
                            <asp:ListItem>Card No</asp:ListItem>
                            <asp:ListItem Selected="True">Display Code</asp:ListItem>
                            <asp:ListItem>Employee Code</asp:ListItem>
                            <asp:ListItem>Department</asp:ListItem>
                            <asp:ListItem>Section</asp:ListItem>
                            <asp:ListItem>Date</asp:ListItem>
                            <asp:ListItem>Mispunch</asp:ListItem>
                            <asp:ListItem>Less Than Hour</asp:ListItem>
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
                        &nbsp;&nbsp;<asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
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
                        
                        &nbsp;<asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">Go To Main</asp:LinkButton>
                        
                    </td>
                </tr>
                <tr>
                    <td align="center"><div runat="server" style="overflow:scroll; height: 450px; width:95%">
                          
                        <asp:GridView ID="GridMainView2" runat="server" AutoGenerateColumns="False" Width="99%" 
                            class="table table-bordered table-condensed table-responsive table-hover"
                            OnRowDataBound="GridMainView2_RowDataBound">
                            <Columns>
                        
                                <asp:BoundField DataField="DisplayEmployeeCode" HeaderText="Dis.Code" />
                                <asp:BoundField DataField="EmployeeCode" HeaderText="EmpCode" />
                                <asp:BoundField DataField="EmployeeName" HeaderText="EmployeeName" />
                               
                                <asp:BoundField DataField="Department" HeaderText="Department" />
                              <asp:BoundField DataField="Section" HeaderText="Section" />
                                  <asp:BoundField DataField="Designation" HeaderText="Designation" />
                                <asp:BoundField DataField="Date" HeaderText="Date" />
                                <asp:BoundField DataField="InHA" HeaderText="InTimeA" />
                                <asp:BoundField DataField="OutTimeA" HeaderText="OutTimeA" />
                                <asp:BoundField DataField="EOT_hourA" HeaderText="EOT_hourA" /> 
                               <asp:BoundField DataField="InH" HeaderText="InTime" />
                                <asp:BoundField DataField="OutTime" HeaderText="OutTime" />
                                <%--<asp:TemplateField ItemStyle-Width="80px" HeaderText="InTime">
                                    <ItemTemplate>
                                       <asp:TextBox ID="txtinhour2" Width="80px" Text='<%# Bind("InH") %>'  Font-Size="Small" runat="server"></asp:TextBox> 
                                        
                                    </ItemTemplate>
                                </asp:TemplateField>
                               <asp:TemplateField ItemStyle-Width="80px" HeaderText="OutTime">
                                    <ItemTemplate>
                                       <asp:TextBox ID="txtouthour2"  Width="80px" Text='<%# Bind("OutTime") %>'  Font-Size="Small" runat="server"></asp:TextBox>
                                        </ItemTemplate>
                                   </asp:TemplateField>--%>
                                <asp:BoundField DataField="EOT_hourBuf" HeaderText="EOT_hourBuf" />
                                <asp:BoundField DataField="EOT_MinuteBuf" HeaderText="EOT_MinuteBuf" />
                                <asp:BoundField DataField="TotEOT_Buf" HeaderText="TotEOT_Buf" />
                                <asp:BoundField DataField="ShiftID" HeaderText="ShiftID" />

                                <asp:BoundField DataField="ISL" ItemStyle-Font-Size="Small" HeaderText="ISL" />
                                <asp:BoundField DataField="PunchCardNo" HeaderText="PunchCardNo" />
                                <asp:BoundField DataField="Line_Info" HeaderText="Line_Info" />
                            </Columns>
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle ForeColor="Maroon" />
                        </asp:GridView>
                        <asp:GridView ID="GridMainView" Width="1100px" runat="server" AutoGenerateColumns="False" >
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
                        </asp:GridView>
                                       </div>
                       
                     
                        &nbsp;&nbsp;&nbsp;
                        <asp:Label ID="lbltotal" runat="server" Text=""></asp:Label>
                        &nbsp;
                    </td>
                </tr>
                     </table>
              <ajaxToolkit:ModalPopupExtender ID="mpe" PopupControlID="pnlPopup" TargetControlID="lbldescription" PopupDragHandleControlID="Headerdiv" CancelControlID="btnClose" runat="server">
        </ajaxToolkit:ModalPopupExtender>
     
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
                 <td><ajaxToolkit:ComboBox ID="ComboDisplayCodeNew" runat="server" Width="260px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox></td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
            <tr>
                 <td> </td>
                 <td> <asp:Label ID="Label3" runat="server" Text="Punch Date"></asp:Label></td>
                 <td> 
                     <asp:TextBox ID="txtpunchdate" runat="server" Font-Size="Small" Width="260px"></asp:TextBox>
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
                 <td style="width:130px" > </td>
                 <td > <asp:Label ID="Label5" runat="server" Text="Out Time"></asp:Label></td>
                 <td class="auto-style1"> 
                     <asp:TextBox ID="txtouttime" runat="server" Font-Size="Small" Width="260px"></asp:TextBox></td>
                 <td >&nbsp;</td>
                 <td >&nbsp;</td>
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
                     <asp:CheckBox ID="CheckBoxMeal" Text="Meal" runat="server" /> </td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
      
             
             <tr>
                 <td>&nbsp;</td>
                 <td>
                     
                 </td>
                 <td><asp:Button ID="btnsenditem" runat="server" Text="Save" Height="31px" Width="100px" Font-Bold="True" />
                     </td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
         </table>
        <div style="overflow:scroll; width:750px; height:300px">
            </div>
        <br />
        <asp:Label ID="lblmsg" runat="server" ForeColor="Red"></asp:Label>
         

    </div>
    <div class="footer" align="center" >
        
    </div>
   </asp:Panel>

    </ContentTemplate></asp:UpdatePanel>
            <div align="center">
            <asp:LinkButton ID="linkbtnexcel" runat="server" Font-Bold="True" OnClick="linkbtnexcel_Click">Export To Excel</asp:LinkButton>
        </div>
            </div>
    </form>
</body>
</html>

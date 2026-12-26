<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="OT_Job_Card_Form.aspx.cs" Inherits="Authorise_OT_List_Form" %>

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
            <div align="center" style="background-color: #D4D4D4; font-size: large;" >Search OT Details Form with Buffer</div>

            <table width="100%">
            
                <tr>
                    <td align="center" class="auto-style2">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" AutoPostBack="True" 
                            onselectedindexchanged="RadioButtonList1_SelectedIndexChanged" 
                            RepeatDirection="Horizontal" Width="789px" Font-Size="Small">
                            <asp:ListItem>Card No</asp:ListItem>
                            <asp:ListItem Selected="True">Display Code</asp:ListItem>
                            <asp:ListItem>Employee Code</asp:ListItem>
                            <asp:ListItem>Department</asp:ListItem>
                            <asp:ListItem>Section</asp:ListItem>
                            <asp:ListItem>Date</asp:ListItem>
                            <asp:ListItem>Date Group</asp:ListItem>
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
                        &nbsp;&nbsp;<asp:Label ID="lblfrom" runat="server" Text="From Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="100px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtfromdate" />

&nbsp;&nbsp;<asp:Label ID="lblto" runat="server" Text="To Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txttodate" runat="server" Font-Size="Small" Width="100px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" BehaviorID="txttodate_CalendarExtender" TargetControlID="txttodate" />
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Size="Medium" 
                            Height="32px" Text="SEARCH" Width="125px" onclick="Button1_Click" BackColor="#000066" ForeColor="White" />
                        &nbsp;&nbsp;
                        <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Report" />
                    </td>
                </tr>
                <tr>
                    <td class="style2" align="center">
                      <asp:Label ID="lbldescription" runat="server"></asp:Label>
                        
                    </td>
                </tr>
                <tr>
                    <td align="center"><div runat="server" 
                            style="overflow:scroll; height: 361px; width:1000px">
                        <asp:GridView ID="GridMainView" runat="server" AutoGenerateColumns="False" Width="980px">
                            <Columns>
                                <asp:BoundField DataField="DisplayEmployeeCode" HeaderText="DisplayCode" />
                                <asp:BoundField DataField="EmployeeCode" HeaderText="EmployeeCode" />
                                <asp:BoundField DataField="EmployeeName" HeaderText="EmployeeName" />
                                <asp:BoundField DataField="Department" HeaderText="Department" />
                               <%-- <asp:BoundField DataField="Section_Info" HeaderText="Section_Info" />
                                <asp:BoundField DataField="Staff_Category" HeaderText="Staff Category" />--%>
                                <asp:BoundField DataField="Date" HeaderText="Date" />
                                <asp:BoundField DataField="InTime" HeaderText="InTime" />
                                <asp:BoundField DataField="OutTime" HeaderText="OutTime" />
                                <asp:BoundField DataField="EOT_hour" HeaderText="EOT_hour" />
                                <%--<asp:BoundField DataField="EOT_Minute" HeaderText="EOT_Minute" />--%>
                                <asp:BoundField DataField="PunchCardNo" HeaderText="PunchCardNo" />
                                <asp:BoundField DataField="InsertType" HeaderText="InsertType" />
                            </Columns>
                            <HeaderStyle BackColor="#FFCCFF" />
                            <AlternatingRowStyle BackColor="#BFE4FF" ForeColor="Maroon" />
                        </asp:GridView>  </div>
                        <asp:Label ID="lbltotal" runat="server" Text=""></asp:Label>
                    </td>
                </tr>
                     </table>
              <%-- <ajaxToolkit:ModalPopupExtender ID="mpe" PopupControlID="pnlPopup" TargetControlID="lbldescription" PopupDragHandleControlID="Headerdiv" CancelControlID="btnClose" runat="server">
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
                     <asp:Label ID="Label2" runat="server" Text="Type of Bill"></asp:Label>
                 </td>
                 <td><asp:Label ID="lblbilltype" runat="server"></asp:Label></td>
                 <td><asp:Label ID="Label8" runat="server" Text="Concern Dept."></asp:Label></td>
                 <td><asp:DropDownList ID="Dropdept" runat="server" Width="180px">
          <asp:ListItem>Purchase</asp:ListItem>
          <asp:ListItem>Commercial</asp:ListItem>
      <asp:ListItem>Procurement</asp:ListItem>
      <asp:ListItem>Store</asp:ListItem>
                     <asp:ListItem>IT</asp:ListItem>
      </asp:DropDownList></td>
             </tr>
            <tr>
                 <td> </td>
                 <td> <asp:Label ID="Label3" runat="server" Text="Supplier Name"></asp:Label></td>
                 <td> 
                     <asp:Label ID="lblsuppname" runat="server"></asp:Label></td>
                 <td>Supplier Ref.</td>
                 <td><asp:Label ID="lblsupref" runat="server"></asp:Label></td>
             </tr>
            <tr>
                 <td> </td>
                 <td> <asp:Label ID="Label4" runat="server" Text="Value"></asp:Label></td>
                 <td> 
                    <asp:Label ID="lblvalue" runat="server"></asp:Label></td>
                 <td><asp:Label ID="Label9" runat="server" Text="GRN No"></asp:Label></td>
                 <td><asp:Label ID="lblgrnno" runat="server"></asp:Label></td>
             </tr>
       <tr>
                 <td class="auto-style1"> </td>
                 <td class="auto-style1"> <asp:Label ID="Label5" runat="server" Text="GRN Date"></asp:Label></td>
                 <td class="auto-style1"> 
                     <asp:Label ID="lblgrndate" runat="server"></asp:Label></td>
                 <td class="auto-style1">QC No</td>
                 <td class="auto-style1"><asp:Label ID="lblqcno" runat="server"></asp:Label></td>
             </tr>
             <tr>
                 <td></td>
                 <td><asp:Label ID="Label6" runat="server" Text="Remarks"></asp:Label>&nbsp;<asp:Label ID="lblsl" runat="server" Text=""></asp:Label></td>
                 <td >
                     <asp:Label ID="lblremarks" runat="server"></asp:Label>&nbsp;</td>
                 <td><asp:Label ID="Label11" runat="server" Text="PR No"></asp:Label></td>
                 <td><asp:Label ID="lblprno" runat="server"></asp:Label></td>
             </tr>
       <tr>
                 <td> </td>
                 <td> <asp:Label ID="Label7" runat="server" Text="Insert User"></asp:Label></td>
                 <td> 
                     <asp:Label ID="lblinsertuser" runat="server"></asp:Label></td>
                 <td><asp:Label ID="Label13" runat="server" Text="Insert Date"></asp:Label></td>
                 <td><asp:Label ID="lblinsertdate" runat="server"></asp:Label></td>
             </tr>
             <tr>
                 <td>&nbsp;</td>
                 <td><asp:Label ID="Label10" runat="server" Text="User Remarks"></asp:Label></td>
                 <td colspan="3">
                     <asp:TextBox ID="txtuserremarks" runat="server" Width="250px"></asp:TextBox></td>
             </tr>
             <tr>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
                 <td>
                     &nbsp;</td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
      
             
             <tr>
                 <td>&nbsp;</td>
                 <td>
                     
                 </td>
                 <td><asp:Button ID="btnsenditem" runat="server" Text="Send Again" Height="31px" Width="100px" OnClick="btnsenditem_Click" Font-Bold="True" />
                     </td>
                 <td>&nbsp;</td>
                 <td>&nbsp;</td>
             </tr>
         </table>
        <asp:GridView ID="GridbillsendView" runat="server" Width="754px" Font-Size="Small" AutoGenerateColumns="False">
            <HeaderStyle BackColor="#003399" ForeColor="White" />
            <Columns>
                <asp:BoundField DataField="RcvSL" HeaderText="RSL" />
                <asp:BoundField DataField="Send_By" HeaderText="Send_By" />
                <asp:BoundField DataField="Sending_Date" HeaderText="Sending_Date" />
                <asp:BoundField DataField="Send_Remarks" HeaderText="Send_Remarks" />
                <asp:BoundField DataField="Received_By" HeaderText="Received_By" />
                <asp:BoundField DataField="Received_Date" HeaderText="Received_Date" />
                <asp:BoundField DataField="Rcv_Remarks" HeaderText="Rcv_Remarks" />
                <asp:BoundField DataField="Concern_Dept" HeaderText="Concern_Dept" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="lkbtntempdelete" runat="server" OnClick="lkbtntempdelete_Click">Delete</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <br />
        <asp:Label ID="lblmsg" runat="server" ForeColor="Red"></asp:Label>
        

    </div>
    <div class="footer" align="center" >
        
    </div>
   </asp:Panel>--%>

    </ContentTemplate></asp:UpdatePanel>
 
   
    
    <asp:LinkButton ID="LinkButton5" runat="server" Font-Bold="True" 
                            onclick="LinkButton5_Click">Export To Excel</asp:LinkButton>
</asp:Content>


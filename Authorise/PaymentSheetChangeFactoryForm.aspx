<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="PaymentSheetChangeFactoryForm.aspx.cs" Inherits="Authorise_PaymentSheetChangeFactoryForm" %>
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
            <div align="center" style="background-color: #D4D4D4; font-size: large;" >Paymentsheet Change Factory Form</div>

            <table width="100%">
            
                <tr>
                    <td align="center" class="auto-style2">
                        &nbsp;</td>
                </tr>
                <tr>
                    <td align="center" class="auto-style2">
                        <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" Width="381px" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged">
                            <asp:ListItem Selected="True">ALL</asp:ListItem>
                            <asp:ListItem>Token No</asp:ListItem>
                        </asp:RadioButtonList></td>
                </tr>
                <tr>
                    <td align="center">
                        <asp:Label ID="lblno" runat="server" Text="Display Code"></asp:Label>
                        <ajaxToolkit:ComboBox ID="ComboDisplayCode" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        &nbsp;
                        <asp:Label ID="lblfrom" runat="server" Text="Select Month"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="160px"></asp:TextBox>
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
                      <asp:Label ID="lbldescription" runat="server"></asp:Label>
                        
                    </td>
                </tr>
                <tr>
                    <td align="center"><div runat="server" 
                            style="overflow:scroll; height: 361px; width:95%">
                             
                        <asp:GridView ID="GridMainView" runat="server" AutoGenerateColumns="False" Width="980px" >
                            <Columns>
                         <asp:TemplateField>
                            <ItemTemplate>
                                <asp:CheckBox ID="chb1" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                                <asp:BoundField DataField="SL" HeaderText="SL" />
                                <asp:BoundField DataField="DisplayEmployeeCode" HeaderText="Dis.Code" />
                                <asp:BoundField DataField="EmployeeCode" HeaderText="EmpCode" />
                                <asp:BoundField DataField="EmployeeName" HeaderText="EmployeeName" />
                                <asp:BoundField DataField="Department" HeaderText="Department" />
                               <asp:BoundField DataField="Section_Info" HeaderText="Section_Info" />
                                <asp:BoundField DataField="Y" HeaderText="Y" />
                                <asp:BoundField DataField="M" HeaderText="M" />
                                <asp:BoundField DataField="OT_Rate_P_H" HeaderText="OT_Rate_P_H" />
                                <asp:BoundField DataField="Total_Meal" HeaderText="Total_Meal" />
                                <asp:BoundField DataField="TotalAmountBuf" HeaderText="TotalAmount" />
                                <asp:BoundField DataField="Break_hour_amt" HeaderText="Break hour amt" />
                                <asp:BoundField DataField="PayableWithoutMeal" HeaderText="Payable Without Meal" />
                                <asp:BoundField DataField="Payable" HeaderText="Payable" />
                                <asp:BoundField DataField="UnitID" HeaderText="Unit ID" />
                                <asp:BoundField DataField="UnitID_OT" HeaderText="Unit Worked" />
                                 <asp:BoundField DataField="Eligible_Pay" HeaderText="Eligible_Pay" />
                                <asp:BoundField DataField="MSG" HeaderText="MSG" />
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
                    </td>
                </tr>
                     </table>
           

    </ContentTemplate></asp:UpdatePanel>
</asp:Content>


<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="OT_Budget_Entry_Form.aspx.cs" Inherits="Authorise_OT_Budget_Entry_Form" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

   <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <div align="center" style="background-color: #D4D4D4; font-size: large;" >Monthly OT Budget Entry Form</div>

            <table width="100%">
            
                <tr>
                    <td  class="auto-style2">
                      
                    </td>
                </tr>
                <tr>
                    <td   class="auto-style2">
                        <asp:Label ID="Label1" runat="server" Text="Department"></asp:Label>
                        &nbsp;&nbsp; <ajaxToolkit:ComboBox ID="ComboDepartment" runat="server" Width="250px" AutoCompleteMode="SuggestAppend" AutoPostBack="True" OnSelectedIndexChanged="ComboDepartment_SelectedIndexChanged"></ajaxToolkit:ComboBox>
                    </td>
                </tr>
                <tr>
                    <td  class="auto-style2">
                        <asp:Label ID="Label2" runat="server" Text="Month"></asp:Label>

                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="txtdate" runat="server" Font-Size="Small" Width="250px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtdate" />
                    </td>
                </tr>
                <tr>
                    <td   class="auto-style2">
                        <asp:Label ID="Label3" runat="server" Text="OT Hour"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtothour" runat="server" Font-Size="Small" Width="250px"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td   class="auto-style2">
                        <asp:Label ID="Label4" runat="server" Text="Remarks"></asp:Label>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:TextBox ID="txtremarks" runat="server" Font-Size="Small" Width="250px"></asp:TextBox>
                    
                    </td>
                </tr>
                  <tr>
                    <td   class="auto-style2">

                    </td>
                      </tr>
                <tr>
                    <td  class="auto-style2">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="Button1" runat="server" Font-Size="Medium" Text="Save" Width="133px" OnClick="Button1_Click" Font-Bold="True" />
                    </td>
                </tr>
                <tr>
                    <td  class="auto-style2">&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">
                        <asp:Label ID="Label5" runat="server" Text="Department"></asp:Label>
                        &nbsp;&nbsp; <ajaxToolkit:ComboBox ID="CombodeptSearch" runat="server" Width="180px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        &nbsp;&nbsp;<asp:Label ID="Label6" runat="server" Text="From Date"></asp:Label> &nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="180px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtfromdate" />&nbsp; <asp:Label ID="Label7" runat="server" Text="To Date"></asp:Label>&nbsp;<asp:TextBox ID="txttodate" runat="server" Font-Size="Small" Width="180px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txttodate" />
                        &nbsp;&nbsp;
                        <asp:Button ID="Button2" runat="server" Font-Bold="True" Font-Size="Medium" Text="Search" Width="104px" OnClick="Button2_Click" />
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">
                         
                        <asp:GridView ID="GridView1" runat="server" HeaderStyle-BackColor="#FFCCFF" Width="951px">
                            <Columns>
                                <asp:TemplateField>
                                                        <ItemTemplate>
                                                           <asp:LinkButton ID="LinkBtnDelete" runat="server" OnClick="LinkBtnDelete_Click" >Delete</asp:LinkButton>
                                                        </ItemTemplate>
                                                        </asp:TemplateField>
                            </Columns>
                </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                </tr>
                </table>
            </ContentTemplate>
       </asp:UpdatePanel>
</asp:Content>


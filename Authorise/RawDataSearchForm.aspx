<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="RawDataSearchForm.aspx.cs" Inherits="Authorise_RawDataSearchForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

<%--     <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="UpdatePanel1">
<ProgressTemplate>
    <div class="modal">
        <div class="center">
            <img alt="" src="../site photo/loader.gif" />
        </div>
    </div>
    
    </ProgressTemplate>
</asp:UpdateProgress>
      <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>--%>
 <div align="center" style="font-size: x-large; background-color: #FFCCFF;">Get Attendance Data RAW</div>
    <div style="padding:5px" align="center">
        <div align="center">

            <br />
             <asp:Label ID="lblno" runat="server" Text="CardNo"></asp:Label>
                     <ajaxToolkit:ComboBox ID="ComboCardNo" runat="server" Width="120px" AutoCompleteMode="SuggestAppend"></ajaxToolkit:ComboBox>
                        
            
               &nbsp;<asp:Label ID="lblfrom" runat="server" Text="Select Date"></asp:Label>
                        &nbsp;&nbsp;<asp:TextBox ID="txtfromdate" runat="server" Font-Size="Small" Width="100px"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtfromdate" />

&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="Button1" runat="server" Text="Load Data" Font-Bold="True" OnClick="Button1_Click" />
            <br />
            <asp:Label ID="Label1" runat="server" ForeColor="Red"></asp:Label>
        </div>
        <div style="padding:5px" align="center">
             <asp:GridView ID="GridView1" runat="server" HeaderStyle-BackColor="#FFCCFF" Width="500px" AutoGenerateColumns="False">
                 <Columns>
                     <asp:BoundField DataField="doorno" HeaderText="doorno" />
                     <asp:BoundField DataField="CardNo" HeaderText="CardNo" />
                     <asp:BoundField DataField="PunchDate" HeaderText="PunchDate" />
                     <asp:BoundField DataField="PunchTime" HeaderText="PunchTime" />
                 </Columns>
                </asp:GridView>
        </div>
    </div>
    <div>
        <asp:LinkButton ID="Linkbtnexport" runat="server" OnClick="Linkbtnexport_Click">Export to Excel</asp:LinkButton>
    </div>
   <%-- </ContentTemplate>
          </asp:UpdatePanel>--%>
</asp:Content>


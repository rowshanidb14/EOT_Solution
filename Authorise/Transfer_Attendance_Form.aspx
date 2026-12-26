<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="Transfer_Attendance_Form.aspx.cs" Inherits="Authorise_Transfer_Attendance_Form" %>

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
 <div align="center" style="font-size: x-large; background-color: #FFCCFF;">Get Attendance Data</div>
    <div style="padding:5px" align="center">
        <div align="center">

            <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal" Width="424px" AutoPostBack="True" OnSelectedIndexChanged="RadioButtonList1_SelectedIndexChanged">
                <asp:ListItem Selected="True">Text File</asp:ListItem>
                <asp:ListItem>Access Database</asp:ListItem>
            </asp:RadioButtonList><br />

            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Get" Width="65px" />
                &nbsp;
                <asp:FileUpload ID="FileUpload1" runat="server" />
                &nbsp;<asp:TextBox ID="txtdate" runat="server" Width="120px"></asp:TextBox>
                <ajaxtoolkit:calendarextender ID="CalendarExtender1" runat="server" TargetControlID="txtdate" />
            <asp:Button ID="Button2" runat="server" OnClick="Button2_Click" Text="Transfer" />
            &nbsp;<br />
            <asp:Label ID="Label1" runat="server" ForeColor="Red"></asp:Label>
        </div>
        <div style="padding:5px" align="center">
             <asp:GridView ID="GridView1" runat="server" HeaderStyle-BackColor="#FFCCFF" Width="522px">
                 
                </asp:GridView>
        </div>
    </div>
   <%-- </ContentTemplate>
          </asp:UpdatePanel>--%>

</asp:Content>


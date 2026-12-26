<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login_Form.aspx.cs" Inherits="Login_Form" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="ajaxToolkit" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
           <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
       <div align="center" 
        style="background-color:#E4E4E4;  height: 653px;">
        
           <br />
        
        <br />
           <asp:LinkButton ID="linkbtncheckattendance" runat="server" OnClick="linkbtncheckattendance_Click">Search Attendance</asp:LinkButton>

           &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

           <asp:LinkButton ID="linkbtncheckattendanceraw" runat="server" OnClick="linkbtncheckattendanceraw_Click">Search Raw Attendance</asp:LinkButton>
           <br />
           <br />
        <br />
      <div  
              
            style="width: 291px; background-image: url('AppImg/loginimg.png'); height: 326px; top: 122px; left: 515px;">
         
                      <br />
                      <br />
                      <br />
                      <br />
                      <asp:DropDownList ID="DropDownList1"  Width="260px" runat="server">
                      </asp:DropDownList>
                      <br />
                      <br />
         
                      <asp:TextBox ID="TextBox1"  runat="server" BackColor="#E4E4E4" 
                          BorderStyle="None" Font-Names="Century Gothic" Font-Size="Large" 
                          ForeColor="#666666" Width="260px"></asp:TextBox>
          <ajaxToolkit:AutoCompleteExtender ID="TextBox1_AutoCompleteExtender" runat="server" BehaviorID="TextBox1_AutoCompleteExtender" DelimiterCharacters="" ServicePath="" ServiceMethod="SearchUser" MinimumPrefixLength="1"  TargetControlID="TextBox1">
      </ajaxToolkit:AutoCompleteExtender>
                      <br />
                      <br />
                              <asp:TextBox ID="TextBox2" runat="server" BackColor="#E4E4E4" 
                          BorderStyle="None" Font-Names="Century Gothic" Font-Size="Large" 
                          TextMode="Password" Width="260px"></asp:TextBox>
                 
                      <br />
                      <br />
                 
                      <asp:ImageButton ID="ImageButton1" runat="server" Height="53px" 
                          ImageUrl="~/AppImg/imagebutton.png" onclick="ImageButton1_Click" 
                          Width="256px" />
              
        </div>
        <br />
        
        <br />
        <br />
          <br />
        <br />  <br />
        <br />
    </div>
    </form>
</body>
</html>

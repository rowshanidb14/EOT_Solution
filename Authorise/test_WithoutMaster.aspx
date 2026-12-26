<%@ Page Language="C#" AutoEventWireup="true" CodeFile="test_WithoutMaster.aspx.cs" Inherits="Authorise_test_WithoutMaster" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
       <script type="text/javascript">
function OnSubmitFile(myForm)
{
var fileUpload = document.getElementById('<% = fUpload.ClientID %>');
    myForm.action = myForm.action + "?FilePath=" + fUpload.value;
return true;
}
</script>
</head>
<body>
     <form id="Form1" method="post" runat="server" onsubmit="return OnSubmitFile(this);">
<asp:FileUpload id="fUpload" runat="server" />
&nbsp;<asp:Label ID="Label1" runat="server" Text="Label"></asp:Label>
         <br />
         <br />
         <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Load" Width="76px" />
         <br />
         <br />
         <asp:GridView ID="GridView2" runat="server">
         </asp:GridView>
         <br />
         <asp:GridView ID="GridView1" runat="server">
         </asp:GridView>
</form>
</body>
</html>

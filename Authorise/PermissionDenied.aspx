<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="PermissionDenied.aspx.cs" Inherits="Authorise_PermissionDenied" %>


<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <div align="center" style="padding:25px">
        <h1 style="font-size: x-large; font-weight: normal; color: #FF0000">Permission Denied. Contact with Administrator!</h1>
        <p>
            <asp:Timer ID="Timer1" runat="server" Interval="5000" OnTick="Timer1_Tick">
            </asp:Timer>
        </p>
    </div>
</asp:Content>


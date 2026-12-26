<%@ Page Title="" Language="C#" MasterPageFile="~/Authorise/MasterPage.master" AutoEventWireup="true" CodeFile="OT_Report_View_Form.aspx.cs" Inherits="Authorise_OT_Report_View_Form" %>

<%@ Register assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div>
        
    </div>
    <div>

        <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" OnUnload="CrystalReportViewer1_Unload" ToolPanelView="None" />

    </div>
</asp:Content>


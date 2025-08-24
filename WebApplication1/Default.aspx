<%@ Page Title="Departments" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Departments.aspx.cs" Inherits="WebAppTutorial.Departments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Department Navigation</h2>

    <!-- DropDownList (ComboBox equivalent in ASP.NET) -->
    <asp:DropDownList ID="ddlDepartments" runat="server" AutoPostBack="true" 
        OnSelectedIndexChanged="ddlDepartments_SelectedIndexChanged"></asp:DropDownList>
    <br /><br />

    <!-- Textboxes for Department Details -->
    <asp:TextBox ID="txtDeptID" runat="server" ReadOnly="true"></asp:TextBox>
    <asp:TextBox ID="txtDeptName" runat="server" ReadOnly="true"></asp:TextBox>
    <br /><br />

    <!-- Navigation Buttons -->
    <asp:Button ID="btnFirst" runat="server" Text="First" OnClick="btnFirst_Click" />
    <asp:Button ID="btnPrev" runat="server" Text="Prev" OnClick="btnPrev_Click" />
    <asp:Button ID="btnNext" runat="server" Text="Next" OnClick="btnNext_Click" />
    <asp:Button ID="btnLast" runat="server" Text="Last" OnClick="btnLast_Click" />
    <br /><br />

    <!-- GridView -->
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="true"></asp:GridView>

</asp:Content>

<%@ Page Title="Manage Attendance" Language="C#" MasterPageFile="~/MasterPage.Master"
    AutoEventWireup="true" CodeBehind="MarkVolunteerAttendance.aspx.cs"
    Inherits="Authentication.User.MarkVolunteerAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>📋 Manage Volunteer Attendance</h2>

    <asp:DropDownList ID="ddlEvents" runat="server" AutoPostBack="true"
        OnSelectedIndexChanged="ddlEvents_SelectedIndexChanged" CssClass="form-control" />
    <br />

    <asp:TextBox ID="txtCode" runat="server" CssClass="form-control" Placeholder="Enter Attendance Code" />
    <br />

    <asp:Button ID="btnVerify" runat="server" Text="Verify & Load Volunteers" OnClick="btnVerify_Click"
        CssClass="btn btn-primary" />
    <br /><br />

    <asp:Label ID="lblMessage" runat="server" ForeColor="Red" />

    <asp:GridView ID="gvVolunteers" runat="server" AutoGenerateColumns="False"
        CssClass="table table-bordered" OnRowCommand="gvVolunteers_RowCommand">
        <Columns>
            <asp:BoundField HeaderText="Name" DataField="FullName" />
            <asp:BoundField HeaderText="Email" DataField="Email" />
            <asp:TemplateField HeaderText="Mark Attendance">
                <ItemTemplate>
                    <asp:Button ID="btnMark" runat="server" Text="Mark"
                        CommandName="Mark"
                        CommandArgument='<%# Eval("VolunteerID") %>' CssClass="btn btn-success" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    <br />
<h4>✅ Volunteers with Marked Attendance</h4>

<asp:GridView ID="gvMarkedVolunteers" runat="server" AutoGenerateColumns="False"
    CssClass="table table-bordered">
    <Columns>
        <asp:BoundField HeaderText="Name" DataField="FullName" />
        <asp:BoundField HeaderText="Email" DataField="Email" />
        <asp:BoundField HeaderText="Marked At" DataField="MarkedAt" DataFormatString="{0:dd MMM yyyy hh:mm tt}" />
    </Columns>
</asp:GridView>
</asp:Content>

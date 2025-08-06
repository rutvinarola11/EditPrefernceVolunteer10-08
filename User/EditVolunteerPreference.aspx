<%@ Page Title="Edit Volunteering Preference" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="EditVolunteerPreference.aspx.cs" Inherits="Authentication.User.EditVolunteerPreference" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-5">
        <h2>Edit Volunteering Preference</h2>

        <asp:Label ID="lblMessage" runat="server" CssClass="text-success fw-bold"></asp:Label>

        <asp:Panel ID="pnlEdit" runat="server" Visible="false">
            <div class="mb-3">
                <label class="form-label">Event Title:</label>
                <asp:Label ID="lblEventTitle" runat="server" CssClass="text-light fw-semibold"></asp:Label>
            </div>

            <div class="mb-3">
                <label class="form-label">Select Role:</label>
                <asp:DropDownList ID="ddlRoles" runat="server" CssClass="form-select" />
            </div>

            <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Save Preference" OnClick="btnSave_Click" />
        </asp:Panel>
    </div>
</asp:Content>
<%@ Page Title="Edit Volunteering Preference" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="EditVolunteerPreference.aspx.cs" Inherits="Authentication.User.EditVolunteerPreference" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container my-5 p-4 bg-light border shadow-sm rounded" style="max-width: 700px;">
        <h2 class="text-center text-primary fw-bold mb-4">
            ✏️ Edit Volunteering Preference
        </h2>

        <asp:Panel ID="pnlEditPreference" runat="server">
            <!-- Event Info (Optional) -->
            <asp:Literal ID="litEventDetails" runat="server" />

            <!-- Alert Message -->
            <asp:Label ID="lblMessage" runat="server" CssClass="d-block mt-2 mb-3 text-center fw-semibold"></asp:Label>

            <!-- Role Selection -->
            <div class="mb-4">
                <label for="ddlRoles" class="form-label fw-semibold">Select Preferred Role:</label>
                <asp:DropDownList ID="ddlRoles" runat="server" CssClass="form-select" />
            </div>

            <!-- Buttons -->
            <div class="d-flex justify-content-end">
                <asp:Button ID="btnUpdate" runat="server" Text="✅ Update Preference" CssClass="btn btn-primary fw-semibold me-2" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="❌ Cancel" CssClass="btn btn-outline-secondary fw-semibold" PostBackUrl="~/User/ManageVolunteeringEvents.aspx" />
            </div>
        </asp:Panel>
    </div>
</asp:Content>

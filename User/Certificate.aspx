<%@ Page Title="Certificate of Volunteering" Language="C#" MasterPageFile="~/MasterPage.Master" 
    AutoEventWireup="true" CodeBehind="Certificate.aspx.cs" Inherits="Authentication.User.Certificate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container form-container my-5 p-4 bg-white shadow rounded">
        <h2 class="form-title text-center text-primary fw-bold mb-4">
            🎖 Certificate of Volunteer Appreciation
        </h2>


        <div class="text-center mt-4">
            <asp:Button ID="btnDownload" runat="server" Text="⬇️ Download as PDF"
                        CssClass="btn btn-success px-4 me-3 fw-semibold"
                        OnClick="btnDownload_Click" />

            <asp:Button ID="btnBack" runat="server" Text="🔙 Back to My Events"
                        CssClass="btn btn-outline-secondary px-4 fw-semibold"
                        PostBackUrl="~/User/MyVolunteerEvents.aspx" />
        </div>
    </div>
</asp:Content>

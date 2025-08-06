<%@ Page Title="My Volunteer Events" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="MyVolunteerEvents.aspx.cs" Inherits="Authentication.User.MyVolunteerEvents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 class="page-title text-primary">🎗️ EventSphere - My Volunteer Events</h2>

    <asp:Label ID="lblNoEvents" runat="server" Text="You haven’t registered for any events yet." 
               Visible="false" CssClass="text-danger fw-semibold"></asp:Label>

    <asp:Repeater ID="rptMyEvents" runat="server" OnItemCommand="rptMyEvents_ItemCommand">
        <ItemTemplate>
            <div class="card mt-4 p-4 shadow-sm border border-secondary-subtle rounded bg-white">
                <h4 class="text-dark mb-2"><%# Eval("Title") %></h4>
                
                <p class="mb-1"><strong class="text-secondary">👤 Volunteer ID:</strong> <span class="text-dark"><%# Eval("VolunteerID") %></span></p>
                <p class="mb-1"><strong class="text-secondary">📅 Date:</strong> <span class="text-dark"><%# Eval("Date", "{0:dd MMM yyyy}") %></span></p>
                <p class="mb-1"><strong class="text-secondary">📍 Location:</strong> <span class="text-dark"><%# Eval("Location") %></span></p>
                <p class="mb-1"><strong class="text-secondary">🧾 Status:</strong> <span class="text-dark"><%# Eval("Status") %></span></p>
                <p class="mb-3"><strong class="text-secondary">🎓 Role:</strong> <span class="text-dark"><%# Eval("CategoryName") %></span></p>

                <div class="btn-group">
                    <asp:Button ID="btnCert" runat="server" Text="🎓 Download Certificate"
                        CssClass="btn btn-success btn-sm me-2"
                        CommandName="DownloadCertificate"
                        CommandArgument='<%# Eval("VolunteerID") + "|" + Eval("EventID") %>'
                        Visible='<%# Convert.ToBoolean(Eval("IsCompleted")) && Convert.ToDateTime(Eval("Date")).Date <= DateTime.Today %>' />

                    <asp:Button ID="btnFeedback" runat="server" Text="💬 Give Feedback"
                        CssClass="btn btn-primary btn-sm"
                        CommandName="GiveFeedback"
                        CommandArgument='<%# Eval("EventID") %>' />
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:Content>

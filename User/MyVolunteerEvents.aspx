<%@ Page Title="My Volunteer Events" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="MyVolunteerEvents.aspx.cs" Inherits="Authentication.User.MyVolunteerEvents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 class="page-title">📋 My Volunteer Events</h2>

    <asp:Label ID="lblNoEvents" runat="server" Text="You haven’t registered for any events yet." Visible="false" CssClass="text-danger"></asp:Label>

    <asp:Repeater ID="rptMyEvents" runat="server" OnItemCommand="rptMyEvents_ItemCommand">
        <ItemTemplate>
            <div class="card mt-3 p-3 shadow-sm">
                <h4><%# Eval("Title") %></h4>
                <p><strong>📅 Date:</strong> <%# Eval("Date", "{0:dd MMM yyyy}") %></p>
                <p><strong>📍 Location:</strong> <%# Eval("Location") %></p>
                <p><strong>🧾 Status:</strong> <%# Eval("Status") %></p>

                <div class="btn-group mt-2">
                    <asp:Button ID="btnCert" runat="server" Text="Download Certificate" CssClass="btn btn-success btn-sm"
                        CommandName="DownloadCertificate"
                        CommandArgument='<%# Eval("EventID") %>'
                        Visible='<%# Convert.ToBoolean(Eval("IsCompleted")) && Convert.ToDateTime(Eval("Date")) <= DateTime.Today %>' />

                    <asp:Button ID="btnCancel" runat="server" Text="Cancel Registration" CssClass="btn btn-danger btn-sm"
                        CommandName="CancelRegistration"
                        CommandArgument='<%# Eval("EventID") %>' />
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:Content>

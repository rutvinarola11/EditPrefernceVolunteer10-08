<%@ Page Title="Manage Volunteering Events" Language="C#" MasterPageFile="~/MasterPage.Master"
    AutoEventWireup="true" CodeBehind="ManageVolunteeringEvents.aspx.cs" Inherits="Authentication.User.ManageVolunteeringEvents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-5">
        <h2 class="mb-4 text-primary">My Volunteering Events</h2>

        <asp:Literal ID="litModalScript" runat="server" />

        <asp:Literal ID="litNoEvents" runat="server" Visible="false">
            <div class="alert alert-info">You have no upcoming volunteer events.</div>
        </asp:Literal>

        <asp:Repeater ID="rptVolunteeringEvents" runat="server">
            <ItemTemplate>
                <div class="card mb-3 shadow-sm border-0 rounded-4">
                    <div class="card-body">
                        <h5 class="card-title"><%# Eval("Title") %></h5>
                        <p class="card-text mb-1"><strong>Date:</strong> <%# Eval("Date", "{0:MMMM dd, yyyy}") %></p>
                        <p class="card-text mb-1"><strong>Location:</strong> <%# Eval("Location") %></p>
                        <p class="card-text mb-2"><strong>Your Role:</strong> <%# Eval("RoleTitle") %></p>

                        <span class="badge bg-info text-dark">
                            <%# Convert.ToInt32(Eval("DaysRemaining")) == 0 ? "Happening Today!" : $"{Eval("DaysRemaining")} days remaining" %>
                        </span>

                       <div class="mt-3 text-end d-flex justify-content-end gap-2 flex-wrap">
    <asp:HyperLink ID="btnEditPreference" runat="server"
        CssClass="btn btn-outline-primary btn-sm"
        NavigateUrl='<%# $"~/User/EditVolunteerPreference.aspx?eventId={Eval("EventID")}" %>'>
        Edit Preference
    </asp:HyperLink>

    <asp:LinkButton ID="btnCancel" runat="server"
        CommandName="CancelRegistration"
        CssClass="btn btn-danger btn-sm"
        CommandArgument='<%# Eval("EventID") %>'
        OnCommand="CancelRegistration_Command"
        OnClientClick="return confirm('Are you sure you want to cancel your registration?');">
        Cancel Registration
    </asp:LinkButton>
</div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>

    <!-- Event Day Modal -->
    <div class="modal fade" id="eventDayModal" tabindex="-1" aria-labelledby="eventDayModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content shadow-lg rounded-4">
                <div class="modal-header bg-primary text-white rounded-top-4">
                    <h5 class="modal-title" id="eventDayModalLabel">Reminder</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body text-center">
                    🎉 One of your volunteering events is happening today! Please make sure to check in on time.
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-primary" data-bs-dismiss="modal">OK</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

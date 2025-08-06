<%@ Page Title="Browse Events" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="BrowseEvents.aspx.cs" Inherits="Authentication.User.BrowseEvents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2 class="text-center text-danger my-4">Browse Events</h2>

    <!-- Filters -->
    <div class="container bg-light rounded shadow p-4 mb-4">
        <div class="row g-3">
            <div class="col-md-4">
                <label for="ddlCategory" class="form-label">Category:</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed" />
            </div>
            <div class="col-md-4">
                <label for="txtLocation" class="form-label">Location:</label>
                <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" />
            </div>
            <div class="col-md-4">
                <label for="ddlStatus" class="form-label">Status:</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="Filter_Changed">
                    <asp:ListItem Text="All" Value="All" />
                    <asp:ListItem Text="Upcoming" Value="Upcoming" />
                    <asp:ListItem Text="Ongoing" Value="Ongoing" />
                    <asp:ListItem Text="Completed" Value="Completed" />
                </asp:DropDownList>
            </div>
            <div class="col-12 d-flex justify-content-end">
                <asp:Button ID="btnFilter" runat="server" Text="Apply Filters" CssClass="btn btn-primary me-2" OnClick="Filter_Changed" />
                <asp:Button ID="btnClear" runat="server" Text="Clear Filters" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
            </div>
        </div>
    </div>

    <!-- Ongoing Events -->
    <asp:Panel ID="pnlOngoing" runat="server" Visible="false">
        <h4 class="text-primary mb-3">Ongoing Events</h4>
        <div class="row row-cols-1 row-cols-md-2 g-4">
            <asp:Repeater ID="rptOngoingEvents" runat="server" OnItemCommand="rptEvents_ItemCommand">
                <ItemTemplate>
                    <div class="col">
                        <div class="card shadow-sm h-100">
                            <img src='<%# ResolveUrl(Eval("EventBanner").ToString()) %>' class="card-img-top" style="height:200px; object-fit:cover;" />
                            <div class="card-body">
                                <h5 class="card-title"><%# Eval("Title") %></h5>
                                <p class="card-text"><%# Eval("Description") %></p>
                                <p><strong>Date:</strong> <%# Eval("Date", "{0:MMMM dd, yyyy}") %></p>
                                <asp:Button runat="server" Text="View Details" CommandName="ViewDetails" CommandArgument='<%# Eval("EventID") %>' CssClass="btn btn-outline-primary mb-2" />
                                <asp:PlaceHolder ID="phVolunteerButtons" runat="server" Visible='<%# Session["Role"] != null && Session["Role"].ToString() == "Volunteer" %>'>
                                    <asp:Button runat="server" Text="Register" CommandName="Register" CommandArgument='<%# Eval("EventID") %>' CssClass="btn btn-success mb-2 me-2" />
                                </asp:PlaceHolder>
                                <asp:PlaceHolder ID="phParticipantButtons" runat="server" Visible='<%# Session["Role"] != null && Session["Role"].ToString() == "Participant" %>'>
                                    <asp:Button runat="server" Text="Apply As Participant" CommandName="Apply" CommandArgument='<%# Eval("EventID") %>' CssClass="btn btn-warning mb-2 me-2" />
                                    <asp:LinkButton ID="btnBookmark" runat="server" CommandName="Bookmark" CommandArgument='<%# Eval("EventID") %>' CssClass="btn btn-sm btn-outline-info">Add as Bookmark</asp:LinkButton>
                                </asp:PlaceHolder>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </asp:Panel>

    <!-- Completed Events -->
    <asp:Panel ID="pnlCompleted" runat="server" Visible="false" CssClass="mt-5">
        <h4 class="text-success mb-3">Completed Events (This Month)</h4>
        <div class="row row-cols-1 row-cols-md-2 g-4">
            <asp:Repeater ID="rptCompletedEvents" runat="server" OnItemCommand="rptEvents_ItemCommand">
                <ItemTemplate>
                    <div class="col">
                        <div class="card shadow-sm h-100">
                            <img src='<%# ResolveUrl(Eval("EventBanner").ToString()) %>' class="card-img-top" style="height:200px; object-fit:cover;" />
                            <div class="card-body">
                                <h5 class="card-title"><%# Eval("Title") %></h5>
                                <p class="card-text"><%# Eval("Description") %></p>
                                <p><strong>Date:</strong> <%# Eval("Date", "{0:MMMM dd, yyyy}") %></p>
                                <asp:Button runat="server" Text="View Details" CommandName="ViewDetails" CommandArgument='<%# Eval("EventID") %>' CssClass="btn btn-outline-primary mb-2" />
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </asp:Panel>

    <!-- No Events Label -->
    <asp:Label ID="lblNoEvents" runat="server" Text="No events available for the selected filters." CssClass="text-center text-danger fw-bold d-block my-4" Visible="false" />

    <!-- Back to Dashboard -->
    <div class="text-center my-4">
        <asp:Button ID="btnBack" runat="server" Text="Back to Dashboard" CssClass="btn btn-outline-dark" PostBackUrl="~/User/UserDashboard.aspx" />
    </div>
</asp:Content>
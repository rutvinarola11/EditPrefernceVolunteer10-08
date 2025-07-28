<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="MyOrganizedEvents.aspx.cs" Inherits="Authentication.User.MyOrganizedEvent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="banner">
            <h1>My Organized Events</h1>
            <p>Here are the events you've created.</p>
        </div>

        <asp:Repeater ID="rptOrganizedEvents" runat="server" OnItemCommand="rptOrganizedEvents_ItemCommand">
            <HeaderTemplate>
                <div class="grid grid-2" style="margin-top: 30px;">
            </HeaderTemplate>

            <ItemTemplate>
                <div class="card">
                    <h3><%# Eval("Title") %></h3>
                    <p><strong>Date:</strong> <%# Eval("Date", "{0:dd MMM yyyy}") %></p>
                    <p><strong>Location:</strong> <%# Eval("Location") %></p>
                    <p><strong>Description:</strong> <%# Eval("Description") %></p>
                    <p><strong>Created On:</strong> <%# Eval("CreatedAt", "{0:dd MMM yyyy}") %></p>

                    <a href='ViewVolunteers.aspx?eventid=<%# Eval("EventID") %>' class="submit-button">View Volunteers</a>

                    <!-- Add Category Button -->
                    <asp:Button ID="btnShowCategoryForm" runat="server" CommandName="ShowCategoryForm" CommandArgument='<%# Eval("EventID") %>' Text="Add Volunteer Category" CssClass="btn btn-warning mt-2" />

                    <!-- Category Form Panel -->
                    <asp:Panel ID="pnlCategoryForm" runat="server" Visible="false" CssClass="category-form mt-3">
                        <asp:Label Text="Category Name" runat="server" CssClass="form-label" />
                        <asp:TextBox ID="txtCategoryName" runat="server" CssClass="form-control mb-2" />

                        <asp:Label Text="Required Volunteers" runat="server" CssClass="form-label" />
                        <asp:TextBox ID="txtRequiredCount" runat="server" CssClass="form-control mb-2" TextMode="Number" />

                        <asp:Button ID="btnSaveCategory" runat="server" CommandName="SaveCategory" CommandArgument='<%# Eval("EventID") %>' Text="Save Category" CssClass="btn btn-success" />
                    </asp:Panel>
                </div>
            </ItemTemplate>

            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>

        <asp:Label ID="lblNoEvents" runat="server" Text="You haven’t organized any events yet." Visible="false" CssClass="error-message" />
        <asp:Button ID="btnBackToDashboard" runat="server" Text="Back to Dashboard" CssClass="submit-button" PostBackUrl="~/User/UserDashboard.aspx" />
    </div>
</asp:Content>

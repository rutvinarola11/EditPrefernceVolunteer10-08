<%@ Page Title="Approved Volunteers" Language="C#" MasterPageFile="~/MasterPage.Master"
    AutoEventWireup="true" CodeBehind="ViewVolunteersApplication.aspx.cs" Inherits="Authentication.User.ViewVolunteersApplication" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-5">
        <h2 class="text-center mb-4 text-primary">✅ Approved Volunteer Applications</h2>

        <asp:Repeater ID="rptEvents" runat="server">
            <ItemTemplate>
                <div class="card shadow mb-4">
                    <div class="card-header bg-dark text-white d-flex justify-content-between align-items-center">
                        <h5 class="mb-0"><%# Eval("Title") %></h5>
                        <small>📅 <%# Eval("Date", "{0:dd MMM yyyy}") %> | 📍 <%# Eval("Location") %></small>
                    </div>
                    <div class="card-body p-0">
                        <asp:Repeater ID="rptVolunteers" runat="server" DataSource='<%# Eval("Volunteers") %>'>
                            <HeaderTemplate>
                                <div class="table-responsive">
                                    <table class="table table-bordered table-striped mb-0">
                                        <thead class="table-light">
                                            <tr>
                                                <th>Name</th>
                                                <th>Email</th>
                                                <th>Phone</th>
                                                <th>Role</th>
                                                <th>Status</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("FullName") %></td>
                                    <td><%# Eval("Email") %></td>
                                    <td><%# Eval("Phone") %></td>
                                    <td><%# Eval("Role") %></td>
                                    <td><span class="badge bg-success">Approved</span></td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                        </tbody>
                                    </table>
                                </div>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>

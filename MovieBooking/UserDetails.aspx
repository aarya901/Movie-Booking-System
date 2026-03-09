<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserDetails.aspx.cs" Inherits="MovieBooking.UserDetails" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Users</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">

        <h2>Users</h2>

        <!-- GridView for existing users -->
        <asp:GridView ID="GridViewUsers" runat="server" AutoGenerateColumns="false" DataKeyNames="CustomerID"
            OnRowEditing="GridViewUsers_RowEditing"
            OnRowUpdating="GridViewUsers_RowUpdating"
            OnRowCancelingEdit="GridViewUsers_RowCancelingEdit"
            OnRowDeleting="GridViewUsers_RowDeleting"
            CssClass="table table-striped table-bordered">

            <Columns>
                <asp:BoundField DataField="CustomerID" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                <asp:BoundField DataField="Address" HeaderText="Address" />
                <asp:BoundField DataField="Phone" HeaderText="Phone" />
                <asp:BoundField DataField="Email" HeaderText="Email" />

                <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            </Columns>
        </asp:GridView>

        <hr />

        <!-- Add New User Section -->
        <h4>Add New User</h4>
        <div class="mb-2">
            First Name: <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Last Name: <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Address: <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Phone: <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Email: <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
        </div>
        <asp:Button ID="btnAddUser" runat="server" Text="Add User" CssClass="btn btn-primary mt-2" OnClick="btnAddUser_Click" />

    </form>
</body>
</html>
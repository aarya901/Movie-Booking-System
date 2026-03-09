<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TheaterCityHall.aspx.cs" Inherits="MovieBooking.TheaterCityHall" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Theater and Hall Details</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">

        <h2>Theater and Hall Details</h2>

        <!-- GridView for Theaters -->
        <asp:GridView ID="GridViewTheaters" runat="server" AutoGenerateColumns="false" DataKeyNames="TheaterID"
            OnRowEditing="GridViewTheaters_RowEditing"
            OnRowUpdating="GridViewTheaters_RowUpdating"
            OnRowCancelingEdit="GridViewTheaters_RowCancelingEdit"
            OnRowDeleting="GridViewTheaters_RowDeleting"
            CssClass="table table-striped table-bordered">

            <Columns>
                <asp:BoundField DataField="TheaterID" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="TheaterName" HeaderText="Name" />
                <asp:BoundField DataField="TheaterCity" HeaderText="City" />
                <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            </Columns>
        </asp:GridView>

        <hr />

        <!-- Add New Theater Section -->
        <h4>Add New Theater</h4>
        <div class="mb-2">
            Name: <asp:TextBox ID="txtTheaterName" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            City: <asp:TextBox ID="txtTheaterCity" runat="server" CssClass="form-control" />
        </div>
        <asp:Button ID="btnAddTheater" runat="server" Text="Add Theater" CssClass="btn btn-primary mt-2" OnClick="btnAddTheater_Click" />

        <hr />

        <!-- GridView for Halls -->
        <asp:GridView ID="GridViewHalls" runat="server" AutoGenerateColumns="false" DataKeyNames="HallID"
            OnRowEditing="GridViewHalls_RowEditing"
            OnRowUpdating="GridViewHalls_RowUpdating"
            OnRowCancelingEdit="GridViewHalls_RowCancelingEdit"
            OnRowDeleting="GridViewHalls_RowDeleting"
            CssClass="table table-striped table-bordered mt-4">

            <Columns>
                <asp:BoundField DataField="HallID" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="HallName" HeaderText="Hall Name" />
                <asp:BoundField DataField="HallCapacity" HeaderText="Capacity" />
                <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            </Columns>
        </asp:GridView>

        <hr />

        <!-- Add New Hall Section -->
        <h4>Add New Hall</h4>
        <div class="mb-2">
            Hall Name: <asp:TextBox ID="txtHallName" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Capacity: <asp:TextBox ID="txtHallCapacity" runat="server" CssClass="form-control" />
        </div>
        <asp:Button ID="btnAddHall" runat="server" Text="Add Hall" CssClass="btn btn-primary mt-2" OnClick="btnAddHall_Click" />

    </form>
</body>
</html>
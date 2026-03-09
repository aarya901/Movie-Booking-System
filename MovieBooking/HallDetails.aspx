<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="HallDetails.aspx.cs" Inherits="MovieBooking.HallDetails" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Hall Details</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">
        <h2>Halls</h2>
        <asp:GridView ID="GridViewHalls" runat="server" AutoGenerateColumns="false" DataKeyNames="HallID"
            OnRowEditing="GridViewHalls_RowEditing"
            OnRowUpdating="GridViewHalls_RowUpdating"
            OnRowCancelingEdit="GridViewHalls_RowCancelingEdit"
            OnRowDeleting="GridViewHalls_RowDeleting"
            CssClass="table table-striped table-bordered">
            <Columns>
                <asp:BoundField DataField="HallID" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="HallName" HeaderText="Name" />
                <asp:BoundField DataField="HallCapacity" HeaderText="Capacity" />
                <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            </Columns>
        </asp:GridView>

        <hr />
        <h4>Add New Hall</h4>
        <div class="mb-2">
            Name: <asp:TextBox ID="txtHallName" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Capacity: <asp:TextBox ID="txtHallCapacity" runat="server" CssClass="form-control" />
        </div>
        <asp:Button ID="btnAddHall" runat="server" Text="Add Hall" CssClass="btn btn-primary mt-2" OnClick="btnAddHall_Click" />
    </form>
</body>
</html>
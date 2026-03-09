<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="MovieBooking.TicketDetails" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ticket Details</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">

        <h2>Tickets</h2>

        <asp:GridView ID="GridViewTickets" runat="server" AutoGenerateColumns="false" DataKeyNames="TicketID"
            OnRowEditing="GridViewTickets_RowEditing"
            OnRowUpdating="GridViewTickets_RowUpdating"
            OnRowCancelingEdit="GridViewTickets_RowCancelingEdit"
            OnRowDeleting="GridViewTickets_RowDeleting"
            CssClass="table table-striped table-bordered">

            <Columns>
                <asp:BoundField DataField="TicketID" HeaderText="ID" ReadOnly="true" />
                <asp:BoundField DataField="TicketStatus" HeaderText="Status" />
                <asp:BoundField DataField="TicketPrice" HeaderText="Price" />
                <asp:BoundField DataField="SeatNumber" HeaderText="Seat Number" />
                <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" />
            </Columns>
        </asp:GridView>

        <hr />
        <h4>Add New Ticket</h4>
        <div class="mb-2">
            Status: <asp:TextBox ID="txtTicketStatus" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Price: <asp:TextBox ID="txtTicketPrice" runat="server" CssClass="form-control" />
        </div>
        <div class="mb-2">
            Seat Number: <asp:TextBox ID="txtSeatNumber" runat="server" CssClass="form-control" />
        </div>
        <asp:Button ID="btnAddTicket" runat="server" Text="Add Ticket" CssClass="btn btn-primary mt-2" OnClick="btnAddTicket_Click" />

    </form>
</body>
</html>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserTicket.aspx.cs" Inherits="MovieBooking.UserTicket" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Ticket Details</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server" class="container mt-4">

        <h3>User Ticket Details (Last 6 Months)</h3>

        <div class="mb-3">
            Select User:
            <asp:DropDownList ID="ddlUsers" runat="server" CssClass="form-select"
                AutoPostBack="true" OnSelectedIndexChanged="ddlUsers_SelectedIndexChanged">
            </asp:DropDownList>
        </div>

        <asp:GridView ID="GridViewUserTickets" runat="server"
            AutoGenerateColumns="false"
            CssClass="table table-bordered table-striped">

            <Columns>
                <asp:BoundField DataField="CustomerID" HeaderText="User ID" />
                <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                <asp:BoundField DataField="Title" HeaderText="Movie" />
                <asp:BoundField DataField="TheaterName" HeaderText="Theater" />
                <asp:BoundField DataField="HallName" HeaderText="Hall" />
                <asp:BoundField DataField="ShowDate" HeaderText="Show Date" />
                <asp:BoundField DataField="SeatNumber" HeaderText="Seat" />
                <asp:BoundField DataField="TicketPrice" HeaderText="Price" />
            </Columns>

        </asp:GridView>

    </form>
</body>
</html>

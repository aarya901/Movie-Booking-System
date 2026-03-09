<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TheaterDetails.aspx.cs" Inherits="MovieBooking.TheaterDetails" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Top Theater Occupancy for Movie</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" class="container mt-4">

        <h3>Top 3 TheaterCityHall by Occupancy for Movie</h3>

        <div class="mb-3">
            Select Movie: 
            <asp:DropDownList ID="ddlMovies" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlMovies_SelectedIndexChanged">
            </asp:DropDownList>
        </div>

        <asp:GridView ID="GridViewTopTheaters" runat="server" AutoGenerateColumns="false" CssClass="table table-bordered table-striped">
            <Columns>
                <asp:BoundField DataField="TheaterName" HeaderText="Theater" />
                <asp:BoundField DataField="TheaterCity" HeaderText="City" />
                <asp:BoundField DataField="HallName" HeaderText="Hall" />
                <asp:BoundField DataField="HallCapacity" HeaderText="Capacity" />
                <asp:BoundField DataField="PaidTickets" HeaderText="Paid Tickets" />
                <asp:BoundField DataField="OccupancyPercentage" HeaderText="Occupancy (%)" />
            </Columns>
        </asp:GridView>

    </form>
</body>
</html>
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="MovieBooking.Default" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Movie Booking Admin Dashboard</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background-color: #f8f9fa;
        }

        .card {
            margin: 15px;
            border-radius: 10px;
        }

        .card-title {
            font-weight: 600;
            font-size: 1.2rem;
        }

        .btn-view {
            background-color: #6c757d;
            color: white;
        }
    </style>
</head>

<body>
    <form id="form1" runat="server">

        <div class="container mt-4">

            <h2 class="mb-4">Admin Dashboard - Movie Booking System</h2>

            <div class="row">

                <!-- Users -->
                <div class="col-md-4">
                    <div class="card shadow-sm">
                        <div class="card-body text-center">

                            <div class="card-title">Users</div>
                            <p>Manage registered customers.</p>

                            <asp:Button ID="btnViewUsers" runat="server"
                                Text="Manage Users"
                                CssClass="btn btn-view m-1"
                                OnClick="btnViewUsers_Click" />

                        </div>
                    </div>
                </div>


                <!-- Movies -->
                <div class="col-md-4">
                    <div class="card shadow-sm">
                        <div class="card-body text-center">

                            <div class="card-title">Movies</div>
                            <p>Manage movie details and schedules.</p>

                            <asp:Button ID="btnViewMovies" runat="server"
                                Text="Manage Movies"
                                CssClass="btn btn-view m-1"
                                OnClick="btnViewMovies_Click" />

                        </div>
                    </div>
                </div>


                <!-- Movie Theater Occupancy -->
                <div class="col-md-4">
                    <div class="card shadow-sm">
                        <div class="card-body text-center">

                            <div class="card-title">Movie Theater Occupancy</div>
                            <p>Top 3 theaters based on seat occupancy.</p>

                            <asp:Button ID="btnViewTheaters" runat="server"
                                Text="View Occupancy"
                                CssClass="btn btn-view m-1"
                                OnClick="btnViewTheaters_Click" />

                        </div>
                    </div>
                </div>


                <!-- Shows -->
                <div class="col-md-4">
                    <div class="card shadow-sm">
                        <div class="card-body text-center">

                            <div class="card-title">Shows</div>
                            <p>Manage showtimes and schedules.</p>

                            <asp:Button ID="btnViewShows" runat="server"
                                Text="Manage Shows"
                                CssClass="btn btn-view m-1"
                                OnClick="btnViewShows_Click" />

                        </div>
                    </div>
                </div>


                <!-- Tickets -->
                <div class="col-md-4">
                    <div class="card shadow-sm">
                        <div class="card-body text-center">

                            <div class="card-title">Tickets</div>
                            <p>Manage booked or sold tickets.</p>

                            <asp:Button ID="btnViewTickets" runat="server"
                                Text="Manage Tickets"
                                CssClass="btn btn-view m-1"
                                OnClick="btnViewTickets_Click" />

                        </div>
                    </div>
                </div>


                <!-- Theater City Hall -->
                <div class="col-md-4">
                    <div class="card shadow-sm">
                        <div class="card-body text-center">

                            <div class="card-title">Theater City Hall</div>
                            <p>View theaters and halls relationship.</p>

                            <asp:Button ID="Button2" runat="server"
                                Text="View Theater Hall"
                                CssClass="btn btn-view m-1"
                                OnClick="btnViewTheaterHall_Click" />

                        </div>
                    </div>
                </div>


                <!-- User Ticket -->
                <div class="col-md-4">
                    <div class="card shadow-sm">
                        <div class="card-body text-center">

                            <div class="card-title">User Ticket</div>
                            <p>View tickets bought by users in last 6 months.</p>

                            <asp:Button ID="btnUserTicket" runat="server"
                                Text="View User Tickets"
                                CssClass="btn btn-view m-1"
                                OnClick="btnUserTicket_Click" />

                        </div>
                    </div>
                </div>

            </div>
        </div>

    </form>
</body>
</html>

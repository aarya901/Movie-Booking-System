using System;
using System.Web.UI;

namespace MovieBooking
{
    public partial class Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // Users
        protected void btnViewUsers_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserDetails.aspx");
        }

        // Movies
        protected void btnViewMovies_Click(object sender, EventArgs e)
        {
            Response.Redirect("MovieDetails.aspx");
        }

        // Movie Theater Occupancy
        protected void btnViewTheaters_Click(object sender, EventArgs e)
        {
            Response.Redirect("TheaterCityHall.aspx");
        }

        // Shows
        protected void btnViewShows_Click(object sender, EventArgs e)
        {
            Response.Redirect("ShowDetails.aspx");
        }

        // Tickets
        protected void btnViewTickets_Click(object sender, EventArgs e)
        {
            Response.Redirect("TicketDetails.aspx");
        }

        // Theater Hall
        protected void btnViewTheaterHall_Click(object sender, EventArgs e)
        {
            Response.Redirect("TheaterCityHall.aspx");
        }

        // User Ticket
        protected void btnUserTicket_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserTicket.aspx");
        }
    }
}
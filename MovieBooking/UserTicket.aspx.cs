using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace MovieBooking
{
    public partial class UserTicket : System.Web.UI.Page
    {
        string connStr = "User Id=aarya;Password=23047622;Data Source=localhost;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        void LoadUsers()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();

                OracleDataAdapter da = new OracleDataAdapter(
                "SELECT CustomerID, FirstName || ' ' || LastName AS Name FROM Customer", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlUsers.DataSource = dt;
                ddlUsers.DataTextField = "Name";
                ddlUsers.DataValueField = "CustomerID";
                ddlUsers.DataBind();

                ddlUsers.Items.Insert(0, "--Select User--");
            }
        }

        void LoadUserTickets(int customerID)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();

                string query = @"
                SELECT c.CustomerID, c.FirstName, c.LastName,
                       m.Title,
                       th.TheaterName,
                       h.HallName,
                       s.ShowDate,
                       t.SeatNumber,
                       t.TicketPrice
                FROM CustMovieTheatHallShowTicket cm
                JOIN Customer c ON cm.CustomerID = c.CustomerID
                JOIN Ticket t ON cm.TicketID = t.TicketID
                JOIN Movie m ON cm.MovieID = m.MovieID
                JOIN Theater th ON cm.TheaterID = th.TheaterID
                JOIN Hall h ON cm.HallID = h.HallID
                JOIN Show s ON cm.ShowID = s.ShowID
                WHERE c.CustomerID = :cid
                AND s.ShowDate >= ADD_MONTHS(SYSDATE,-6)
                ORDER BY s.ShowDate DESC";

                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add("cid", customerID);

                OracleDataAdapter da = new OracleDataAdapter(cmd);

                DataTable dt = new DataTable();
                da.Fill(dt);

                GridViewUserTickets.DataSource = dt;
                GridViewUserTickets.DataBind();
            }
        }

        protected void ddlUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlUsers.SelectedIndex > 0)
            {
                int id = Convert.ToInt32(ddlUsers.SelectedValue);
                LoadUserTickets(id);
            }
        }
    }
}
using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace MovieBooking
{
    public partial class TheaterDetails : System.Web.UI.Page
    {
        string connStr = "User Id=aarya;Password=23047622;Data Source=localhost;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
            }
        }

        void LoadMovies()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleDataAdapter da = new OracleDataAdapter("SELECT MovieID, Title FROM Movie ORDER BY Title", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                ddlMovies.DataSource = dt;
                ddlMovies.DataTextField = "Title";
                ddlMovies.DataValueField = "MovieID";
                ddlMovies.DataBind();
                ddlMovies.Items.Insert(0, new ListItem("--Select Movie--", "0"));
            }
        }

        void LoadTopTheaters(int movieID)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                string query = @"
                    SELECT *
                    FROM (
                        SELECT 
                            m.MovieID,
                            m.Title AS MovieTitle,
                            t.TheaterName,
                            t.TheaterCity,
                            h.HallName,
                            h.HallCapacity,
                            COUNT(cmt.TicketID) AS PaidTickets,
                            ROUND((COUNT(cmt.TicketID)/h.HallCapacity)*100,2) AS OccupancyPercentage
                        FROM CustMovieTheatHallShowTicket cmt
                        INNER JOIN Ticket tk ON cmt.TicketID = tk.TicketID
                        INNER JOIN Movie m ON cmt.MovieID = m.MovieID
                        INNER JOIN Theater t ON cmt.TheaterID = t.TheaterID
                        INNER JOIN Hall h ON cmt.HallID = h.HallID
                        WHERE tk.TicketStatus='Paid'
                          AND m.MovieID = :MovieID
                        GROUP BY m.MovieID, m.Title, t.TheaterName, t.TheaterCity, h.HallName, h.HallCapacity
                        ORDER BY OccupancyPercentage DESC
                    )
                    WHERE ROWNUM <= 3";

                OracleCommand cmd = new OracleCommand(query, con);
                cmd.Parameters.Add("MovieID", movieID);

                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridViewTopTheaters.DataSource = dt;
                GridViewTopTheaters.DataBind();
            }
        }

        protected void ddlMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            int movieID = Convert.ToInt32(ddlMovies.SelectedValue);
            if (movieID != 0)
            {
                LoadTopTheaters(movieID);
            }
            else
            {
                GridViewTopTheaters.DataSource = null;
                GridViewTopTheaters.DataBind();
            }
        }
    }
}
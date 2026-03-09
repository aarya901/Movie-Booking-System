using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace MovieBooking
{
    public partial class TicketDetails : System.Web.UI.Page
    {
        string connStr = "User Id=aarya;Password=23047622;Data Source=localhost;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadTickets();
        }

        void LoadTickets()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM Ticket", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewTickets.DataSource = dt;
                GridViewTickets.DataBind();
            }
        }

        // Add New Ticket
        protected void btnAddTicket_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO Ticket (TicketID, TicketStatus, TicketPrice, SeatNumber) " +
                    "VALUES (ticket_seq.NEXTVAL, :s, :p, :n)", con);
                cmd.Parameters.Add("s", txtTicketStatus.Text);
                cmd.Parameters.Add("p", txtTicketPrice.Text);
                cmd.Parameters.Add("n", Convert.ToInt32(txtSeatNumber.Text));
                cmd.ExecuteNonQuery();
            }

            ClearForm();
            LoadTickets();
        }

        void ClearForm()
        {
            txtTicketStatus.Text = "";
            txtTicketPrice.Text = "";
            txtSeatNumber.Text = "";
        }

        // Edit / Update / Delete
        protected void GridViewTickets_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewTickets.EditIndex = e.NewEditIndex;
            LoadTickets();
        }

        protected void GridViewTickets_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewTickets.EditIndex = -1;
            LoadTickets();
        }

        protected void GridViewTickets_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(GridViewTickets.DataKeys[e.RowIndex].Value);
            string status = ((TextBox)GridViewTickets.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string price = ((TextBox)GridViewTickets.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            int seat = Convert.ToInt32(((TextBox)GridViewTickets.Rows[e.RowIndex].Cells[3].Controls[0]).Text);

            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "UPDATE Ticket SET TicketStatus=:s, TicketPrice=:p, SeatNumber=:n WHERE TicketID=:id", con);
                cmd.Parameters.Add("s", status);
                cmd.Parameters.Add("p", price);
                cmd.Parameters.Add("n", seat);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }

            GridViewTickets.EditIndex = -1;
            LoadTickets();
        }

        protected void GridViewTickets_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GridViewTickets.DataKeys[e.RowIndex].Value);
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("DELETE FROM Ticket WHERE TicketID=:id", con);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }
            LoadTickets();
        }
    }
}
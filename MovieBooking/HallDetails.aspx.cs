using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace MovieBooking
{
    public partial class HallDetails : System.Web.UI.Page
    {
        string connStr = "User Id=aarya;Password=23047622;Data Source=localhost;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadHalls();
        }

        void LoadHalls()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM Hall", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewHalls.DataSource = dt;
                GridViewHalls.DataBind();
            }
        }

        protected void btnAddHall_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO Hall (HallID, HallName, HallCapacity) VALUES (hall_seq.NEXTVAL, :n, :c)", con);
                cmd.Parameters.Add("n", txtHallName.Text);
                cmd.Parameters.Add("c", Convert.ToInt32(txtHallCapacity.Text));
                cmd.ExecuteNonQuery();
            }
            txtHallName.Text = "";
            txtHallCapacity.Text = "";
            LoadHalls();
        }

        protected void GridViewHalls_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewHalls.EditIndex = e.NewEditIndex;
            LoadHalls();
        }

        protected void GridViewHalls_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewHalls.EditIndex = -1;
            LoadHalls();
        }

        protected void GridViewHalls_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(GridViewHalls.DataKeys[e.RowIndex].Value);
            string name = ((TextBox)GridViewHalls.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            int capacity = Convert.ToInt32(((TextBox)GridViewHalls.Rows[e.RowIndex].Cells[2].Controls[0]).Text);

            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "UPDATE Hall SET HallName=:n, HallCapacity=:c WHERE HallID=:id", con);
                cmd.Parameters.Add("n", name);
                cmd.Parameters.Add("c", capacity);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }
            GridViewHalls.EditIndex = -1;
            LoadHalls();
        }

        protected void GridViewHalls_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GridViewHalls.DataKeys[e.RowIndex].Value);
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("DELETE FROM Hall WHERE HallID=:id", con);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }
            LoadHalls();
        }
    }
}
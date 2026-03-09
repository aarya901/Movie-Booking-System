using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace MovieBooking
{
    public partial class TheaterCityHall : System.Web.UI.Page
    {
        string connStr = "User Id=aarya;Password=23047622;Data Source=localhost;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTheaters();
                LoadHalls();
            }
        }

        // Load Theaters
        void LoadTheaters()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM Theater ORDER BY TheaterID", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewTheaters.DataSource = dt;
                GridViewTheaters.DataBind();
            }
        }

        // Add Theater
        protected void btnAddTheater_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO Theater (TheaterID, TheaterName, TheaterCity) VALUES (theater_seq.NEXTVAL, :name, :city)", con);
                cmd.Parameters.Add("name", txtTheaterName.Text);
                cmd.Parameters.Add("city", txtTheaterCity.Text);
                cmd.ExecuteNonQuery();
            }
            ClearTheaterForm();
            LoadTheaters();
        }

        void ClearTheaterForm()
        {
            txtTheaterName.Text = "";
            txtTheaterCity.Text = "";
        }

        // Edit / Update / Delete Theater
        protected void GridViewTheaters_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewTheaters.EditIndex = e.NewEditIndex;
            LoadTheaters();
        }

        protected void GridViewTheaters_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewTheaters.EditIndex = -1;
            LoadTheaters();
        }

        protected void GridViewTheaters_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(GridViewTheaters.DataKeys[e.RowIndex].Value);
            string name = ((TextBox)GridViewTheaters.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string city = ((TextBox)GridViewTheaters.Rows[e.RowIndex].Cells[2].Controls[0]).Text;

            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "UPDATE Theater SET TheaterName=:name, TheaterCity=:city WHERE TheaterID=:id", con);
                cmd.Parameters.Add("name", name);
                cmd.Parameters.Add("city", city);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }
            GridViewTheaters.EditIndex = -1;
            LoadTheaters();
        }

        protected void GridViewTheaters_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GridViewTheaters.DataKeys[e.RowIndex].Value);
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("DELETE FROM Theater WHERE TheaterID=:id", con);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }
            LoadTheaters();
        }

        // Load Halls
        void LoadHalls()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM Hall ORDER BY HallID", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewHalls.DataSource = dt;
                GridViewHalls.DataBind();
            }
        }

        // Add Hall
        protected void btnAddHall_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO Hall (HallID, HallName, HallCapacity) VALUES (hall_seq.NEXTVAL, :name, :capacity)", con);
                cmd.Parameters.Add("name", txtHallName.Text);
                cmd.Parameters.Add("capacity", Convert.ToInt32(txtHallCapacity.Text));
                cmd.ExecuteNonQuery();
            }
            ClearHallForm();
            LoadHalls();
        }

        void ClearHallForm()
        {
            txtHallName.Text = "";
            txtHallCapacity.Text = "";
        }

        // Edit / Update / Delete Hall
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
                    "UPDATE Hall SET HallName=:name, HallCapacity=:capacity WHERE HallID=:id", con);
                cmd.Parameters.Add("name", name);
                cmd.Parameters.Add("capacity", capacity);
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
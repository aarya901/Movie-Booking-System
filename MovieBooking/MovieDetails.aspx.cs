using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace MovieBooking
{
    public partial class MovieDetails : System.Web.UI.Page
    {
        string connStr = "User Id=aarya;Password=23047622;Data Source=localhost;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadMovies();
        }

        void LoadMovies()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM Movie ORDER BY MovieID", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewMovie.DataSource = dt;
                GridViewMovie.DataBind();
            }
        }

        protected void btnAddMovie_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDurationAdd.Text, out int duration))
                duration = 0;

            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO Movie (MovieID, Title, Language, Duration, Genre) " +
                    "VALUES (movie_seq.NEXTVAL, :t, :l, :d, :g)", con);

                cmd.Parameters.Add("t", txtTitleAdd.Text);
                cmd.Parameters.Add("l", txtLanguageAdd.Text);
                cmd.Parameters.Add("d", duration);
                cmd.Parameters.Add("g", txtGenreAdd.Text);
                cmd.ExecuteNonQuery();
            }

            ClearForm();
            LoadMovies();
        }

        void ClearForm()
        {
            txtTitleAdd.Text = "";
            txtLanguageAdd.Text = "";
            txtDurationAdd.Text = "";
            txtGenreAdd.Text = "";
        }

        protected void GridViewMovie_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewMovie.EditIndex = e.NewEditIndex;
            LoadMovies();
        }

        protected void GridViewMovie_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewMovie.EditIndex = -1;
            LoadMovies();
        }

        protected void GridViewMovie_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(GridViewMovie.DataKeys[e.RowIndex].Value);

            string title = ((TextBox)GridViewMovie.Rows[e.RowIndex].FindControl("txtTitle")).Text;
            string language = ((TextBox)GridViewMovie.Rows[e.RowIndex].FindControl("txtLanguage")).Text;
            string genre = ((TextBox)GridViewMovie.Rows[e.RowIndex].FindControl("txtGenre")).Text;

            string durationText = ((TextBox)GridViewMovie.Rows[e.RowIndex].FindControl("txtDuration")).Text;
            if (!int.TryParse(durationText, out int duration))
                duration = 0;

            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "UPDATE Movie SET Title=:t, Language=:l, Duration=:d, Genre=:g WHERE MovieID=:id", con);
                cmd.Parameters.Add("t", title);
                cmd.Parameters.Add("l", language);
                cmd.Parameters.Add("d", duration);
                cmd.Parameters.Add("g", genre);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }

            GridViewMovie.EditIndex = -1;
            LoadMovies();
        }

        protected void GridViewMovie_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GridViewMovie.DataKeys[e.RowIndex].Value);
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("DELETE FROM Movie WHERE MovieID=:id", con);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }
            LoadMovies();
        }
    }
}
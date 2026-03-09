using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace MovieBooking
{
    public partial class ShowDetails : System.Web.UI.Page
    {
        string connStr = "User Id=aarya;Password=23047622;Data Source=localhost;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadShows();
        }

        void LoadShows()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleDataAdapter da = new OracleDataAdapter(
                    "SELECT ShowID, \r\n       TO_CHAR(ShowDate,'DD-MON-YYYY HH24:MI') AS ShowTime, \r\n       ShowType \r\nFROM Show", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewShow.DataSource = dt;
                GridViewShow.DataBind();
            }
        }

        protected void GridViewShow_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewShow.EditIndex = e.NewEditIndex;
            LoadShows();
        }

        protected void GridViewShow_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewShow.EditIndex = -1;
            LoadShows();
        }

        protected void GridViewShow_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GridViewShow.DataKeys[e.RowIndex].Value);
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("DELETE FROM Show WHERE ShowID=:id", con);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }
            LoadShows();
        }

        protected void GridViewShow_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(GridViewShow.DataKeys[e.RowIndex].Value);

            // Assuming first cell is ShowTime, second cell is ShowType
            string showTime = ((TextBox)GridViewShow.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string showType = ((TextBox)GridViewShow.Rows[e.RowIndex].Cells[2].Controls[0]).Text;

            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "UPDATE Show SET ShowDate=TO_DATE(:s,'DD-MON-YYYY HH24:MI'), ShowType=:t WHERE ShowID=:id", con);

                cmd.Parameters.Add("s", showTime);
                cmd.Parameters.Add("t", showType);
                cmd.Parameters.Add("id", id);

                cmd.ExecuteNonQuery();
            }

            GridViewShow.EditIndex = -1;
            LoadShows();
        }
    }
}
using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.Web.UI.WebControls;

namespace MovieBooking
{
    public partial class UserDetails : System.Web.UI.Page
    {
        string connStr = "User Id=aarya;Password=23047622;Data Source=localhost;";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadUsers();
        }

        void LoadUsers()
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleDataAdapter da = new OracleDataAdapter("SELECT * FROM Customer", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewUsers.DataSource = dt;
                GridViewUsers.DataBind();
            }
        }

        // Add New User
        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "INSERT INTO Customer (CustomerID, FirstName, LastName, Address, Phone, Email) " +
                    "VALUES (customer_seq.NEXTVAL, :f, :l, :a, :p, :e)", con);
                cmd.Parameters.Add("f", txtFirstName.Text);
                cmd.Parameters.Add("l", txtLastName.Text);
                cmd.Parameters.Add("a", txtAddress.Text);
                cmd.Parameters.Add("p", txtPhone.Text);
                cmd.Parameters.Add("e", txtEmail.Text);
                cmd.ExecuteNonQuery();
            }

            ClearForm();
            LoadUsers();
        }

        void ClearForm()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
        }

        // Edit / Update / Delete
        protected void GridViewUsers_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridViewUsers.EditIndex = e.NewEditIndex;
            LoadUsers();
        }

        protected void GridViewUsers_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridViewUsers.EditIndex = -1;
            LoadUsers();
        }

        protected void GridViewUsers_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int id = Convert.ToInt32(GridViewUsers.DataKeys[e.RowIndex].Value);
            string first = ((TextBox)GridViewUsers.Rows[e.RowIndex].Cells[1].Controls[0]).Text;
            string last = ((TextBox)GridViewUsers.Rows[e.RowIndex].Cells[2].Controls[0]).Text;
            string addr = ((TextBox)GridViewUsers.Rows[e.RowIndex].Cells[3].Controls[0]).Text;
            string phone = ((TextBox)GridViewUsers.Rows[e.RowIndex].Cells[4].Controls[0]).Text;
            string email = ((TextBox)GridViewUsers.Rows[e.RowIndex].Cells[5].Controls[0]).Text;

            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand(
                    "UPDATE Customer SET FirstName=:f, LastName=:l, Address=:a, Phone=:p, Email=:e WHERE CustomerID=:id", con);
                cmd.Parameters.Add("f", first);
                cmd.Parameters.Add("l", last);
                cmd.Parameters.Add("a", addr);
                cmd.Parameters.Add("p", phone);
                cmd.Parameters.Add("e", email);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }

            GridViewUsers.EditIndex = -1;
            LoadUsers();
        }

        protected void GridViewUsers_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GridViewUsers.DataKeys[e.RowIndex].Value);
            using (OracleConnection con = new OracleConnection(connStr))
            {
                con.Open();
                OracleCommand cmd = new OracleCommand("DELETE FROM Customer WHERE CustomerID=:id", con);
                cmd.Parameters.Add("id", id);
                cmd.ExecuteNonQuery();
            }
            LoadUsers();
        }

    }
}
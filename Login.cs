using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace project_ni_jp_C_
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Get username and password from the textboxes, remove extra space
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            // Check if username or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return; // Stop the login process / program
            }
            //Create database connection
            DBConnect db = new DBConnect();


            try
            {
                db.Open();
                string query = "SELECT COUNT(*) FROM users WHERE " +
                    "username= @username AND password=@password";
                //Create the SQL Command and store to the variable named cmd
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query,db.Connection);
                //Add parameter to prevent SQL injection
                cmd.Parameters.AddWithValue("username", username);
                cmd.Parameters.AddWithValue("password", password);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); //Release command resources
                //if 1 record found, successful login
                if(count == 1)
                {
                    //Success Login
                    MessageBox.Show("Login Successful");
                    //Open Dashboard
                    Form2 dashboard = new Form2();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex)
            {
                //if error
                MessageBox.Show(ex.Message);
            }
            finally
            {
                db.Close();
            }

             
        }
    }
}

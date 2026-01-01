using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions; // For email validation

namespace CareerPortal.User
{
    public partial class Feedback : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        string str = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string comments = txtComments.Text.Trim();

            // Capturing the Rating Value
            string rating = "";
            if (rb1.Checked) rating = "1";
            else if (rb2.Checked) rating = "2";
            else if (rb3.Checked) rating = "3";
            else if (rb4.Checked) rating = "4";
            else if (rb5.Checked) rating = "5";

            // Data Validation
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(rating))
            {
                lblMessage.Text = "Please fill all the fields.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Email Format Validation
            if (!IsValidEmail(email))
            {
                lblMessage.Text = "❌ Invalid email format. Please provide a valid email address.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Database Insertion Logic
            try
            {
                using (SqlConnection con = new SqlConnection(str))
                {
                    string query = "INSERT INTO Feedback (Name, Email, Rating, Comments) VALUES (@Name, @Email, @Rating, @Comments)";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Rating", rating);
                        cmd.Parameters.AddWithValue("@Comments", comments);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                lblMessage.Text = "✅ Thank you for your feedback!";
                lblMessage.ForeColor = System.Drawing.Color.Green;

                // Clear fields after submission
                ClearForm();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "❌ Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        // Improved Email Validation (Regex)
        protected bool IsValidEmail(string email)
        {
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$";
            return Regex.IsMatch(email, emailPattern);
        }

        private void ClearForm()
        {
            txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtComments.Text = string.Empty;

            // Uncheck all rating radio buttons
            rb1.Checked = rb2.Checked = rb3.Checked = rb4.Checked = rb5.Checked = false;
        }
    }
}

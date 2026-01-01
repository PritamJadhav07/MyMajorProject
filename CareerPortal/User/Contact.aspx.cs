using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Net.Mail; // Import for email validation
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CareerPortal.User
{
    public partial class Contact : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        string str = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string emailInput = email.Text.Trim(); // Don't convert to lowercase here

            if (!IsValidEmail(emailInput))
            {
                lblMsg.Visible = true;
                lblMsg.Text = "❌ Invalid email format. Please enter a valid lowercase email.";
                lblMsg.CssClass = "alert alert-danger";
                return; // Prevents form submission
            }


            try
            {
                con = new SqlConnection(str);
                string query = @"INSERT INTO Contact (Name, Email, Subject, Message) 
                                 VALUES (@Name, @Email, @Subject, @Message)";
                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", emailInput.ToLower()); // ✅ Converts to lowercase before saving
                cmd.Parameters.AddWithValue("@Subject", subject.Text.Trim());
                cmd.Parameters.AddWithValue("@Message", message.Text.Trim());

                con.Open();
                int r = cmd.ExecuteNonQuery();

                if (r > 0)
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "✅ Thanks for reaching out! We'll look into your query.";
                    lblMsg.CssClass = "alert alert-success";
                    Clear();
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "❗ Cannot save records right now, please try again later.";
                    lblMsg.CssClass = "alert alert-danger";
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
            finally
            {
                if (con != null && con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        // ✅ Improved Email Validation Function Using MailAddress Class
        private bool IsValidEmail(string email)
        {
            // ✅ Ensures email is in lowercase
            string pattern = @"^[a-z0-9._%+-]+@[a-z0-9.-]+\.[a-z]{2,}$";
            return Regex.IsMatch(email, pattern);  // No IgnoreCase here (case-sensitive)
        }



        private void Clear()
        {
            name.Text = string.Empty;
            email.Text = string.Empty;
            subject.Text = string.Empty;
            message.Text = string.Empty;
        }
    }
}

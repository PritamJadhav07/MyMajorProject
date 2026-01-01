using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace CareerPortal.Admin
{
    public partial class FeedbackList : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        DataTable dt;
        string str = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFeedbackData();
            }
        }

        private void LoadFeedbackData()
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = "SELECT FeedbackID, ROW_NUMBER() OVER (ORDER BY SubmissionDate DESC) AS SrNo, Name, Email, Rating, Comments, SubmissionDate FROM Feedback";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvFeedback.DataSource = dt;
                    gvFeedback.DataBind();
                }
            }
        }


        protected void gvFeedback_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
        {
            gvFeedback.PageIndex = e.NewPageIndex;
            LoadFeedbackData();
        }

        protected void gvFeedback_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "DeleteFeedback")
            {
                int feedbackId = Convert.ToInt32(e.CommandArgument);  // Extract Feedback ID

                using (SqlConnection con = new SqlConnection(str))
                {
                    string query = "DELETE FROM Feedback WHERE FeedbackID = @FeedbackID";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@FeedbackID", feedbackId);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                // Refresh GridView Data
                LoadFeedbackData();

                // Display success message
                lblMsg.Text = "✅ Feedback deleted successfully.";
                lblMsg.ForeColor = System.Drawing.Color.Green;
            }
        }



        private void DeleteFeedback(int feedbackID)
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                string query = "DELETE FROM Feedback WHERE FeedbackID = @FeedbackID";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@FeedbackID", feedbackID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                    lblMsg.Text = "Feedback deleted successfully.";
                    LoadFeedbackData();
                }
            }
        }
    }
}

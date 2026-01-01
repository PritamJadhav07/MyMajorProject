using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Configuration;

namespace CareerPortal.User
{
    public partial class JobDetails : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt, dt1;
        String str = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
        public string jobTitle = string.Empty;
        protected void Page_Init(object sender, EventArgs e)
        {
            if (Request.QueryString["id"] != null)
            {
                showJobDetails();
                DataBind();
            }
            else
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        private void showJobDetails()
        {

            con = new SqlConnection(str);
            string query = @"SELECT * FROM Jobs WHERE JobId = @id";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", Request.QueryString["id"]);
            sda = new SqlDataAdapter(cmd);
            dt = new DataTable();
            sda.Fill(dt);
            DataList1.DataSource = dt;
            DataList1.DataBind();
            jobTitle = dt.Rows[0]["Title"].ToString();
        }

        protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "ApplyJob")
            {
                if (e.CommandArgument != null)
                {
                    string jobId = e.CommandArgument.ToString();

                    if (!string.IsNullOrEmpty(jobId)) // ✅ Ensure JobId is valid
                    {
                        ApplyJob(jobId); // ✅ Call ApplyJob function
                        DataList1.DataBind(); // ✅ Refresh DataList after applying
                    }
                    else
                    {
                        lblMsg.Text = "Error: Job ID is missing!";
                        lblMsg.Visible = true;
                    }
                }
                else
                {
                    lblMsg.Text = "Error: Command Argument is null!";
                    lblMsg.Visible = true;
                }
            }
        }



        protected void DataList1_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            if (Session["userId"] != null) // ✅ Ensure user is logged in
            {
                LinkButton btnApplyJob = e.Item.FindControl("lbApplyJob") as LinkButton;

                string jobId = DataBinder.Eval(e.Item.DataItem, "JobId").ToString(); // ✅ Get JobId dynamically

                if (isApplied(jobId))
                {
                    btnApplyJob.Enabled = false;
                    btnApplyJob.Text = "Applied";
                }
                else
                {
                    btnApplyJob.Enabled = true;
                    btnApplyJob.Text = "Apply Now";
                }
            }
        }

        // ✅ Updated function with proper SQL syntax and validation
        bool isApplied(string jobId)
        {
            bool applied = false;

            try
            {
                using (SqlConnection con = new SqlConnection(str))
                {
                    con.Open();
                    string query = @"SELECT COUNT(*) FROM AppliedJobs WHERE UserId = @UserId AND JobId = @JobId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", Session["userId"]);
                        cmd.Parameters.AddWithValue("@JobId", jobId);

                        int count = Convert.ToInt32(cmd.ExecuteScalar()); // ✅ Check if job exists

                        applied = count > 0; // ✅ If count > 0, user has already applied
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return applied;
        }

        protected void ApplyJob(string jobId)
        {
            if (Session["userId"] != null)
            {
                string userId = Session["userId"].ToString();
                DateTime appliedDate = DateTime.Now;  // ✅ Get current date
                string status = "Pending";  // ✅ Default status

                using (SqlConnection con = new SqlConnection(str))
                {
                    con.Open();
                    string query = @"INSERT INTO AppliedJobs (UserId, JobId, AppliedDate, Status) 
                     VALUES (@UserId, @JobId, @AppliedDate, @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@JobId", jobId);
                        cmd.Parameters.AddWithValue("@AppliedDate", appliedDate);
                        cmd.Parameters.AddWithValue("@Status", status);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            ShowMessage("✅ Job Applied Successfully!", "success");
                        }
                        else
                        {
                            ShowMessage("❌ Error applying for job.", "error");
                        }
                    }
                }
            }
            else
            {
                ShowMessage("⚠️ Please log in to apply for jobs.", "alert");
            }
        }

        // Utility method for message handling
        private void ShowMessage(string message, string type)
        {
            lblMsg.Text = message;
            lblMsg.CssClass = "message-box " + type;
            lblMsg.Visible = true;
        }



        //Setting default image if there is no image for any job
        protected string GetImageUrl(object url)
        {
            String url1 = "";

            if (string.IsNullOrEmpty(url.ToString()) || url == DBNull.Value)
            {

                url1 = "~/Images/NoImage.png";
            }
            else
            {
                url1 = string.Format("~/{0}", url);
            }
            return ResolveUrl(url1);
        }
    }
}
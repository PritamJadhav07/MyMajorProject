using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CareerPortal.Admin
{
    public partial class JobList : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        DataTable dt;
        string str = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;

        protected void Page_PreRender(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShowJob();
            }

            if (Session["admin"] == null)
            {
                Response.Redirect("../User/Login.aspx", false); // Prevent further code execution
                Context.ApplicationInstance.CompleteRequest(); // Ensure immediate redirection
                return;
            }

            
        }

        private void ShowJob()
        {
            try
            {
                using (con = new SqlConnection(str))
                {
                    string query = @"SELECT 
                                    ROW_NUMBER() OVER(ORDER BY (SELECT 1)) AS [Sr.No], 
                                    JobId, Title, NoOfPost, Qualification, Experience, 
                                    CAST(LastDateToApply AS DATE) AS LastDateToApply, 
                                    CompanyName, Country, State, CreateDate 
                                    FROM Jobs";

                    cmd = new SqlCommand(query, con);
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    dt = new DataTable();
                    sda.Fill(dt);

                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                    linkBack.Visible = Request.QueryString["id"] != null;
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Error: " + ex.Message;
                lblMsg.CssClass = "alert alert-danger";
            }
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            ShowJob();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int jobId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

                using (SqlConnection con = new SqlConnection(str))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Jobs WHERE JobId = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", jobId);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            lblMsg.Text = "Job deleted successfully!";
                            lblMsg.CssClass = "alert alert-success";
                        }
                        else
                        {
                            lblMsg.Text = "Error: Job not found or already deleted.";
                            lblMsg.CssClass = "alert alert-warning";
                        }
                    }
                }
                GridView1.EditIndex = -1;
                ShowJob(); // Refresh GridView
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Error: " + ex.Message;
                lblMsg.CssClass = "alert alert-danger";
            }
        }




        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditJob")
            {
                string jobId = e.CommandArgument?.ToString();

                if (!string.IsNullOrEmpty(jobId))  // ✅ Check for null/empty value
                {
                    Response.Redirect("NewJob.aspx?id=" + HttpUtility.UrlEncode(jobId));
                }
                else
                {
                    lblMsg.Text = "Invalid Job ID. Please try again.";
                    lblMsg.CssClass = "alert alert-danger";
                }
            }
        }


        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.ID = e.Row.RowIndex.ToString();

                if (Request.QueryString["id"] != null)
                {
                    int jobId = Convert.ToInt32(GridView1.DataKeys[e.Row.RowIndex].Values[0]);
                    if (jobId == Convert.ToInt32(Request.QueryString["id"]))
                    {
                        e.Row.BackColor = ColorTranslator.FromHtml("#A1DCF2");
                    }
                }
            }
        }
    }
}

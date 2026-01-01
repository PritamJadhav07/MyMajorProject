using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CareerPortal.User
{
    public partial class Profile : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt;
        String str = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["user"] == null)
            {
                Response.Redirect("../User/Login.aspx");
            }

            if (!IsPostBack)
            {
                showUserProfile();
                showAppliedJobs();
            }
        }


        private void showUserProfile()
        {
            con = new SqlConnection(str);
            string query = "Select UserId,Username,Name,Address,Mobile,Email,Country,Resume from [User] where username=@username";
            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@username", Session["user"]);
            sda = new SqlDataAdapter(cmd);
            dt = new DataTable();
            sda.Fill(dt);
            dlProfile.DataSource = dt;
            dlProfile.DataBind();
        }

        private void showAppliedJobs()
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                con.Open();
                string query = @"SELECT j.Title, j.CompanyName, a.AppliedDate, a.Status 
                         FROM AppliedJobs a 
                         JOIN Jobs j ON a.JobId = j.JobId 
                         WHERE a.UserId = @UserId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserId", Session["userId"]);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        rptAppliedJobs.DataSource = dt;
                        rptAppliedJobs.DataBind();
                    }
                }
            }
        }

        protected void LoadAppliedJobs()
        {
            if (Session["userId"] != null)
            {
                string userId = Session["userId"].ToString();

                using (SqlConnection con = new SqlConnection(str))
                {
                    con.Open();
                    string query = @"SELECT j.Title, j.CompanyName, aj.AppliedDate, aj.Status 
                             FROM AppliedJobs aj
                             JOIN Jobs j ON aj.JobId = j.JobId
                             WHERE aj.UserId = @UserId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            rptAppliedJobs.DataSource = dt;
                            rptAppliedJobs.DataBind();
                            lblAppliedJobs.Visible = false;
                        }
                        else
                        {
                            lblAppliedJobs.Text = "No applied jobs found.";
                            lblAppliedJobs.Visible = true;
                        }
                    }
                }
            }
        }



        protected void dlProfile_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "EditUserProfile")
            {
                Response.Redirect("~/User/ResumeBuild.aspx?id=" + e.CommandArgument.ToString());
            }
        }
    }
}
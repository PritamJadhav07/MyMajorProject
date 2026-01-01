using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CareerPortal.Admin
{
    public partial class AdminManageApplications : System.Web.UI.Page
    {
        String str = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadApplications();
            }
        }

        private void LoadApplications()
        {
            using (SqlConnection con = new SqlConnection(str))
            {
                con.Open();
                string query = @"SELECT ROW_NUMBER() OVER(ORDER BY A.AppliedJobId DESC) AS SrNo,
                                A.AppliedJobId, U.Name AS Username, U.Email, U.Mobile,
                                J.Title, A.AppliedDate, A.Status, U.Resume
                         FROM AppliedJobs A
                         INNER JOIN [User] U ON A.UserId = U.UserId
                         INNER JOIN Jobs J ON A.JobId = J.JobId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    gvApplications.DataSource = dt.Rows.Count > 0 ? dt : null;
                    gvApplications.DataBind();
                }
            }
        }


        protected void gvApplications_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvApplications.PageIndex = e.NewPageIndex;
            LoadApplications();
        }

        protected void gvApplications_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int appliedJobId = Convert.ToInt32(gvApplications.DataKeys[e.RowIndex].Value);

            using (SqlConnection con = new SqlConnection(str))
            {
                con.Open();
                string query = "DELETE FROM AppliedJobs WHERE AppliedJobId = @AppliedJobId";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@AppliedJobId", appliedJobId);
                    cmd.ExecuteNonQuery();
                }
            }

            lblMsg.Text = "Application deleted successfully!";
            lblMsg.Visible = true;
            LoadApplications();
        }

        protected void gvApplications_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "UpdateStatus")
            {
                GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                DropDownList ddlStatus = (DropDownList)row.FindControl("ddlStatus");
                HiddenField hdnAppliedJobId = (HiddenField)row.FindControl("hdnAppliedJobId");

                if (ddlStatus != null && hdnAppliedJobId != null)
                {
                    int appliedJobId = Convert.ToInt32(hdnAppliedJobId.Value);
                    string newStatus = ddlStatus.SelectedValue;

                    using (SqlConnection con = new SqlConnection(str))
                    {
                        con.Open();
                        string query = "UPDATE AppliedJobs SET Status = @Status WHERE AppliedJobId = @AppliedJobId";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Status", newStatus);
                            cmd.Parameters.AddWithValue("@AppliedJobId", appliedJobId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    lblMsg.Text = "Status updated successfully!";
                    lblMsg.Visible = true;
                    LoadApplications();
                }
            }
        }

        protected void gvApplications_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DropDownList ddlStatus = (DropDownList)e.Row.FindControl("ddlStatus");
                HiddenField hdnAppliedJobId = (HiddenField)e.Row.FindControl("hdnAppliedJobId");

                if (ddlStatus != null && hdnAppliedJobId != null)
                {
                    string currentStatus = DataBinder.Eval(e.Row.DataItem, "Status").ToString();
                    ddlStatus.SelectedValue = currentStatus;
                }
            }
        }

        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            DropDownList ddlStatus = (DropDownList)sender;
            GridViewRow row = (GridViewRow)ddlStatus.NamingContainer;

            if (row != null)
            {
                HiddenField hdnAppliedJobId = (HiddenField)row.FindControl("hdnAppliedJobId");

                if (hdnAppliedJobId != null)
                {
                    int appliedJobId = Convert.ToInt32(hdnAppliedJobId.Value);
                    string selectedStatus = ddlStatus.SelectedValue;

                    using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["cs"].ConnectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("UPDATE AppliedJobs SET Status = @Status WHERE AppliedJobId = @AppliedJobId", con))
                        {
                            cmd.Parameters.AddWithValue("@Status", selectedStatus);
                            cmd.Parameters.AddWithValue("@AppliedJobId", appliedJobId);

                            con.Open();
                            int rowsAffected = cmd.ExecuteNonQuery(); // Check if the update happened

                            if (rowsAffected > 0)
                            {
                                lblMsg.Text = "Status updated successfully!";
                            }
                            else
                            {
                                lblMsg.Text = "Error: Status not updated.";
                            }

                            lblMsg.Visible = true;
                        }
                    }
                }
            }
        }




    }

}

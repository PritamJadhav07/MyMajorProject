using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;


namespace CareerPortal.Admin
{
    public partial class ViewResume : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        DataTable dt;
        string str = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["admin"] == null)
            {
                Response.Redirect("../User/Login.aspx");
            }

            if (!IsPostBack)
            {
                ShowAppliedJob();
            }
        }

        private void ShowAppliedJob()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(str))
                {
                    string query = @"SELECT 
                    ROW_NUMBER() OVER(ORDER BY aj.AppliedjobId) AS [Sr.No],
                    aj.AppliedjobId, 
                    j.CompanyName, 
                    aj.JobId, 
                    j.Title, 
                    u.Mobile, 
                    u.Name, 
                    u.Email, 
                    u.Resume 
                    FROM AppliedJobs aj
                    INNER JOIN [User] u ON aj.UserId = u.UserId
                    INNER JOIN Jobs j ON aj.JobId = j.JobId
                    ORDER BY aj.AppliedjobId;";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        dt = new DataTable();
                        sda.Fill(dt);

                        foreach (DataRow row in dt.Rows)
                        {
                            if (!string.IsNullOrEmpty(row["Resume"].ToString()))
                            {
                                string filePath = row["Resume"].ToString().Trim();
                                row["Resume"] = ResolveUrl("~/" + filePath); // Ensures correct path format
                            }
                        }

                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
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
            ShowAppliedJob();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                // Correct way to get AppliedJobId
                int appliedJobId = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

                using (SqlConnection con = new SqlConnection(str))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM AppliedJobs WHERE AppliedjobId = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", appliedJobId);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            lblMsg.Text = "Resume deleted successfully!";
                            lblMsg.CssClass = "alert alert-success";
                        }
                        else
                        {
                            lblMsg.Text = "Cannot delete this record!";
                            lblMsg.CssClass = "alert alert-danger";
                        }
                    }
                }
                ShowAppliedJob(); // Refresh GridView
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Exclude the delete button from the click event
                ImageButton btnDelete = (ImageButton)e.Row.Cells[e.Row.Cells.Count - 1].Controls[0]; // Assuming it's the last column
                btnDelete.OnClientClick = "event.stopPropagation();"; // Prevents row click when deleting

                e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackClientHyperlink(GridView1, "Select$" + e.Row.RowIndex);
                e.Row.ToolTip = "Click to view job details";
            }
        }


        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach(GridViewRow row in GridView1.Rows)
            {
                if(row.RowIndex == GridView1.SelectedIndex)
                {
                    HiddenField jobId = (HiddenField)row.FindControl("hdnJobId");
                    Response.Redirect("JobList.aspx?id=" + jobId.Value);
                }
                else
                {
                    row.BackColor = ColorTranslator.FromHtml("#FFFFFF");
                    row.ToolTip = "Click to select this row";
                }
            }
        }

        protected void btnDownload_Click(object sender, EventArgs e)
        {
            try
            {
                Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                PdfPTable pdfTable = new PdfPTable(GridView1.Columns.Count);
                pdfTable.WidthPercentage = 100;

                // Add table headers
                foreach (TableCell headerCell in GridView1.HeaderRow.Cells)
                {
                    PdfPCell pdfCell = new PdfPCell(new Phrase(headerCell.Text));
                    pdfCell.BackgroundColor = new BaseColor(240, 240, 240);
                    pdfTable.AddCell(pdfCell);
                }

                // Add data rows
                foreach (GridViewRow gridViewRow in GridView1.Rows)
                {
                    foreach (TableCell cell in gridViewRow.Cells)
                    {
                        pdfTable.AddCell(new Phrase(cell.Text));
                    }
                }

                // Generate PDF
                MemoryStream ms = new MemoryStream();
                PdfWriter.GetInstance(pdfDoc, ms);
                pdfDoc.Open();
                pdfDoc.Add(pdfTable);
                pdfDoc.Close();

                byte[] bytes = ms.ToArray();
                ms.Close();

                Response.Clear();
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=ResumeList.pdf");
                Response.Buffer = true;
                Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
                Response.BinaryWrite(bytes);
                Response.End();
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Error exporting PDF: " + ex.Message;
                lblMsg.CssClass = "alert alert-danger";
            }
        }
    }
}


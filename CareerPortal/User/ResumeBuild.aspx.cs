using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CareerPortal.User
{
    public partial class ResumeBuild : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader sdr;
        String str = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
        string query;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["userId"] == null)
            {
                Response.Redirect("../User/Login.aspx");
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    showUserInfo();
                }
                else
                {
                    Response.Redirect("../User/Login.aspx");
                }
            }
        }

        private void showUserInfo()
        {
            try
            {
                using (con = new SqlConnection(str))
                {
                    string query = "Select * from [User] WHERE UserId=@userId";
                    cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@userId", Session["userId"]);
                    con.Open();
                    sdr = cmd.ExecuteReader();

                    if (sdr.HasRows)
                    {
                        sdr.Read();  // Ensure reading the first row
                        txtUsername.Text = sdr["Username"].ToString();
                        txtFullName.Text = sdr["Name"].ToString();
                        txtEmail.Text = sdr["Email"].ToString();
                        txtMobile.Text = sdr["Mobile"].ToString();
                        txtTenth.Text = sdr["TenthGrade"].ToString();
                        txtTwelth.Text = sdr["TwelthGrade"].ToString();
                        txtGraduation.Text = sdr["GraduationGrade"].ToString();
                        txtPostGraduation.Text = sdr["PostGraduationGrade"].ToString();
                        txtPhd.Text = sdr["Phd"].ToString();
                        txtWork.Text = sdr["WorksOn"].ToString();
                        txtExperience.Text = sdr["Experience"].ToString();
                        txtAddress.Text = sdr["Address"].ToString();
                        ddlCountry.Text = sdr["Country"].ToString();
                    }
                    else
                    {
                        lblMsg.Visible = true;
                        lblMsg.Text = "User Not Found!";
                        lblMsg.CssClass = "alert alert-danger";
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (Request.QueryString["id"] != null)
                {
                    string concatQuery = string.Empty;
                    string filePath = string.Empty;
                    bool isValid = false;

                    using (con = new SqlConnection(str))
                    {
                        if (fuResume.HasFile)
                        {
                            string extension = System.IO.Path.GetExtension(fuResume.FileName).ToLower();
                            List<string> allowedExtensions = new List<string> { ".doc", ".docx", ".pdf" };

                            if (allowedExtensions.Contains(extension))
                            {
                                Guid obj = Guid.NewGuid();
                                filePath = "Resumes/" + obj.ToString() + fuResume.FileName;
                                fuResume.PostedFile.SaveAs(Server.MapPath("~/Resumes/") + obj.ToString() + fuResume.FileName);
                                concatQuery = "Resume=@resume,";
                                isValid = true;
                            }
                            else
                            {
                                lblMsg.Visible = true;
                                lblMsg.Text = "Invalid file type! Please upload .doc, .docx, or .pdf files only.";
                                lblMsg.CssClass = "alert alert-danger";
                                return;
                            }
                        }

                        query = @"UPDATE [User] SET Username=@Username, Name=@Name, Email=@Email, Mobile=@Mobile, 
                                TenthGrade=@TenthGrade, TwelthGrade=@TwelthGrade, GraduationGrade=@GraduationGrade, 
                                PostGraduationGrade=@PostGraduationGrade, Phd=@Phd, Workson=@Workson, Experience=@Experience, 
                                " + concatQuery + @" Address=@Address, Country=@Country WHERE UserId=@UserId";

                        cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@Name", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());
                        cmd.Parameters.AddWithValue("@TenthGrade", txtTenth.Text.Trim());
                        cmd.Parameters.AddWithValue("@TwelthGrade", txtTwelth.Text.Trim());
                        cmd.Parameters.AddWithValue("@GraduationGrade", txtGraduation.Text.Trim());
                        cmd.Parameters.AddWithValue("@PostGraduationGrade", txtPostGraduation.Text.Trim());
                        cmd.Parameters.AddWithValue("@Phd", txtPhd.Text.Trim());
                        cmd.Parameters.AddWithValue("@Workson", txtWork.Text.Trim());
                        cmd.Parameters.AddWithValue("@Experience", txtExperience.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Country", ddlCountry.SelectedValue);
                        cmd.Parameters.AddWithValue("@UserId", Request.QueryString["id"]);

                        if (isValid)
                        {
                            cmd.Parameters.AddWithValue("@resume", filePath);
                        }

                        con.Open();
                        int r = cmd.ExecuteNonQuery();
                        if (r > 0)
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Resume details updated successfully!";
                            lblMsg.CssClass = "alert alert-success";
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Cannot update records, please try again later!";
                            lblMsg.CssClass = "alert alert-danger";
                        }
                    }
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Cannot update the records, please try <b>Re-login</b>!";
                    lblMsg.CssClass = "alert alert-danger";
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Unique Key Violation  
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = $"<b>{txtUsername.Text.Trim()}</b> username already exists, try a new one!";
                    lblMsg.CssClass = "alert alert-danger";
                }
                else
                {
                    Response.Write("<script>alert('" + ex.Message + "');</script>");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('" + ex.Message + "');</script>");
            }
        }
    }
}

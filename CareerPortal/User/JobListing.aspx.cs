
using Mysqlx.Datatypes;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Google.Protobuf.Reflection.FieldOptions.Types;

namespace CareerPortal.User
{
    public partial class JobListing : System.Web.UI.Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt;
        String str = ConfigurationManager.ConnectionStrings["cs"].ConnectionString;
        public int jobCount = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                showJobList();
                RBSelectedColorChange();

            }
        }

        private void showJobList()
        {
            if (dt == null)
            {
                con = new SqlConnection(str);
                string query = @"SELECT JobId, Title, Salary, JobType, CompanyName, Address, Email, LastDateToApply, CompanyImage, Country, State, CreateDate FROM Jobs";

                cmd = new SqlCommand(query, con);
                sda = new SqlDataAdapter(cmd);
                dt = new DataTable();
                sda.Fill(dt);
            }

            DataList1.DataSource = dt;
            DataList1.DataBind();
            lbljobCount.Text = JobCount(dt.Rows.Count);
        }


        string JobCount(int count)
        {
            if (count > 1)
            {
                return "Total <b>" + count + "</b> jobs found";
            }
            else if (count == 1)
            {
                return "Total <b>" + count + "</b> job found";
            }
            else
            {
                return "No job found";
            }
        }

        protected void ddlCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            dt = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(str))
                {
                    con.Open();

                    string query;

                    if (ddlCountry.SelectedValue == "0") // ✅ If "All Countries" is selected, show all jobs
                    {
                        query = @"SELECT JobId, Title, Salary, JobType, CompanyName, Address, CompanyImage, Country, State, CreateDate, LastDateToApply FROM Jobs";
                    }
                    else
                    {
                        query = @"SELECT JobId, Title, Salary, JobType, CompanyName,Address, CompanyImage, Country, State, CreateDate ,LastDateToApply
                          FROM Jobs WHERE LOWER(Country) = LOWER(@Country)";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (ddlCountry.SelectedValue != "0") // ✅ Only add parameter if filtering by country
                        {
                            cmd.Parameters.AddWithValue("@Country", ddlCountry.SelectedValue.Trim());
                        }

                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                        }
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    DataList1.DataSource = dt;
                    DataList1.DataBind();
                    lbljobCount.Text = JobCount(dt.Rows.Count);
                }
                else
                {
                    lbljobCount.Text = "No jobs found.";
                    DataList1.DataSource = null;
                    DataList1.DataBind();
                }

                RBSelectedColorChange();
            }
            catch (Exception ex)
            {
                lbljobCount.Text = "Error loading jobs: " + ex.Message;
                Console.WriteLine("Error: " + ex.ToString());
            }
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



        // Getting RelativeDate for given date like -- '1 month ago'

        public static string RelativeDate(DateTime theDate)

        {

            Dictionary<long, string> thresholds = new Dictionary<long, string>();
            int minute = 60;
            int hour = 60 * minute;
            int day = 24 * hour;
            thresholds.Add(60, "{0} seconds ago");
            thresholds.Add(minute * 2, "a minute ago");
            thresholds.Add(45 * minute, "{0} minutes ago");
            thresholds.Add(120 * minute, "an hour ago");
            thresholds.Add(day, "{0} hours ago");
            thresholds.Add(day * 2, "yesterday");
            thresholds.Add(day * 30, "{0} days ago");
            thresholds.Add(day * 365, "{0} months ago");
            thresholds.Add(long.MaxValue, "{0} years ago");
            long since = (DateTime.Now.Ticks - theDate.Ticks) / 10000000;
            foreach (long threshold in thresholds.Keys)
            {
                if (since < threshold)
                {
                    TimeSpan t = new TimeSpan((DateTime.Now.Ticks - theDate.Ticks));
                    return string.Format(thresholds[threshold], (t.Days > 365 ? t.Days / 365 : (t.Days > 0 ? t.Days : (t.Hours > 0 ? t.Hours : (t.Minutes > 0 ? t.Minutes : (t.Seconds > 0 ? t.Seconds : 0))))).ToString());
                }
            }
            return "";
        }

        protected void CheckBoxList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string jobType = string.Empty;
            jobType = selectedCheckBox();
            if(jobType != "")
            {
                con = new SqlConnection(str);
                string query = @"Select JobId,Title,Salary,JobType,CompanyName,Address,CompanyImage,Country,State,CreateDate,LastDateToApply FROM Jobs WHERE 
                                JobType IN (" + jobType + ")";
                cmd = new SqlCommand(query, con);
                sda = new SqlDataAdapter(cmd);
                dt = new DataTable();
                sda.Fill(dt);
                showJobList();
                RBSelectedColorChange();
            }
            else
            {
                showJobList();
            }
        }

        string selectedCheckBox()
        {
            string jobType = string.Empty;
            for (int i = 0; i < CheckBoxList1.Items.Count; i++)
            {
                if (CheckBoxList1.Items[i].Selected)
                {
                    jobType += "'" + CheckBoxList1.Items[i].Text + "',"; //Full Time,Remote
                }
            }
            return jobType = jobType.TrimEnd(',');
        }

        protected void RadioButtonList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            dt = new DataTable(); // ✅ Always initialize the DataTable

            try
            {
                using (SqlConnection con = new SqlConnection(str))
                {
                    con.Open(); // ✅ Open connection

                    string postedDateCondition = selectedRadioButton(); // ✅ Get date filter condition

                    string query = @"SELECT JobId, Title, Salary, JobType, CompanyName, CompanyImage, Address, Country, State, CreateDate, LastDateToApply 
                             FROM Jobs WHERE " + postedDateCondition; // ✅ Dynamically appending condition

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                        }
                    }
                }

                // ✅ Update UI
                if (dt.Rows.Count > 0)
                {
                    DataList1.DataSource = dt;
                    DataList1.DataBind();
                    lbljobCount.Text = JobCount(dt.Rows.Count);
                }
                else
                {
                    lbljobCount.Text = "No jobs found.";
                    DataList1.DataSource = null;
                    DataList1.DataBind();
                }

                RBSelectedColorChange();
            }
            catch (Exception ex)
            {
                lbljobCount.Text = "Error loading jobs.";
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        // ✅ Properly constructing SQL condition based on selected radio button
        string selectedRadioButton()
        {
            string condition = "1=1"; // Default condition (show all jobs)
            DateTime today = DateTime.Today;

            switch (RadioButtonList1.SelectedValue)
            {
                case "0": // ✅ Show all jobs when "Any" is selected
                    condition = "1=1";
                    break;
                case "1":
                    condition = "Convert(DATE, CreateDate) = '" + today.ToString("yyyy-MM-dd") + "'";
                    break;
                case "2":
                    condition = "Convert(DATE, CreateDate) BETWEEN '" + today.AddDays(-2).ToString("yyyy-MM-dd") + "' AND '" + today.ToString("yyyy-MM-dd") + "'";
                    break;
                case "3":
                    condition = "Convert(DATE, CreateDate) BETWEEN '" + today.AddDays(-3).ToString("yyyy-MM-dd") + "' AND '" + today.ToString("yyyy-MM-dd") + "'";
                    break;
                case "4":
                    condition = "Convert(DATE, CreateDate) BETWEEN '" + today.AddDays(-5).ToString("yyyy-MM-dd") + "' AND '" + today.ToString("yyyy-MM-dd") + "'";
                    break;
                case "5":
                    condition = "Convert(DATE, CreateDate) BETWEEN '" + today.AddDays(-10).ToString("yyyy-MM-dd") + "' AND '" + today.ToString("yyyy-MM-dd") + "'";
                    break;
            }

            return condition;
        }


        protected void lbFilter_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["cs"].ConnectionString))
                {
                    // Start query with WHERE 1=1 to dynamically append filters
                    string query = "SELECT * FROM dbo.Jobs WHERE 1=1";

                    List<SqlParameter> parameters = new List<SqlParameter>();

                    // Filter by Country
                    if (ddlCountry.SelectedValue != "0")
                    {
                        query += " AND Country = @Country";
                        parameters.Add(new SqlParameter("@Country", ddlCountry.SelectedValue));
                    }

                    // Filter by Job Type (Multiple Selections)
                    List<string> selectedJobTypes = new List<string>();
                    foreach (ListItem item in CheckBoxList1.Items)
                    {
                        if (item.Selected)
                        {
                            selectedJobTypes.Add("'" + item.Text + "'"); // Add quotes for SQL syntax
                        }
                    }
                    if (selectedJobTypes.Count > 0)
                    {
                        query += " AND JobType IN (" + string.Join(",", selectedJobTypes) + ")";
                    }

                    // Filter by Date Posted
                    if (RadioButtonList1.SelectedValue != "0")
                    {
                        int days = Convert.ToInt32(RadioButtonList1.SelectedValue);
                        query += " AND DATEDIFF(DAY, CreateDate, GETDATE()) <= @Days";
                        parameters.Add(new SqlParameter("@Days", days));
                    }

                    // Execute the query
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddRange(parameters.ToArray());

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Bind the filtered data to DataList1
                        DataList1.DataSource = dt;
                        DataList1.DataBind();

                        // Update job count label
                        lbljobCount.Text = dt.Rows.Count + " Jobs Found";
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle error
                lbljobCount.Text = "Error: " + ex.Message;
            }
        }



        protected void lbReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty; // Reset the combined search box
            ddlCountry.ClearSelection();
            CheckBoxList1.ClearSelection();
            RadioButtonList1.SelectedValue = "0";
            RBSelectedColorChange();
            showJobList();
        }


        void RBSelectedColorChange()
        {
            if (RadioButtonList1.SelectedItem.Selected == true)
            {
                RadioButtonList1.SelectedItem.Attributes.Add("class", "selectedradio");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchKeyword = txtSearch.Text.Trim();

            // SQL Query with LIKE for searching jobs
            string query = @"SELECT JobId, Title, CompanyName, Address, Country, State, Description, 
                     CompanyImage, LastDateToApply, Salary, JobType, CreateDate
                     FROM Jobs 
                     WHERE Title LIKE '%' + @SearchKeyword + '%'
                        OR Country LIKE '%' + @SearchKeyword + '%'
                        OR State LIKE '%' + @SearchKeyword + '%'";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["cs"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Add parameter for better security
                    cmd.Parameters.AddWithValue("@SearchKeyword", searchKeyword);

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        DataList1.DataSource = dt;
                        DataList1.DataBind();
                        lbljobCount.Text = dt.Rows.Count + " jobs found";
                    }
                    else
                    {
                        DataList1.DataSource = null;
                        DataList1.DataBind();
                        lbljobCount.Text = "No jobs found matching your criteria.";
                    }
                }
            }
        }






    }
}
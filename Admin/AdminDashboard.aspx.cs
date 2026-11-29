using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;

namespace Stylio_Salon
{
    public partial class AdminDashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Enforce admin login — redirect if not authenticated
            if (Session["IsAdminLoggedIn"] == null || !(bool)Session["IsAdminLoggedIn"])
            {
                Response.Redirect("AdminLogin.aspx");
                return;
            }

            if (!IsPostBack)
            {
                // Show admin name in topbar
                if (Session["AdminName"] != null)
                {
                    string name = Session["AdminName"].ToString();
                    if (!string.IsNullOrEmpty(name))
                    {
                        lblAdminName.Text = name;
                    }
                }

                // Load live stats from database
                LoadDashboardStats();
                BindRecentBookings();
            }
        }

        private void LoadDashboardStats()
        {
            // Total Users
            int totalUsers = Db.GetTotalUsers();
            lblStatUsersValue.Text = totalUsers.ToString("N0");

            // Total Salons
            int totalSalons = Db.GetTotalSalons();
            lblStatSalonsValue.Text = totalSalons.ToString("N0");

            // Total Bookings (all-time)
            int totalBookings = Db.GetTotalBookings();
            lblStatBookingsValue.Text = totalBookings.ToString("N0");

            // Total Revenue
            decimal totalRevenue = Db.GetTotalRevenue();
            lblStatRevenueValue.Text = "\u20B9" + totalRevenue.ToString("N0");

            // Total Reviews & Approvals
            int totalReviews = Db.GetTotalReviews();
            lblStatReviewsValue.Text = totalReviews.ToString("N0");
        }

        private void BindRecentBookings()
        {
            DataTable dt = Db.GetAllBookings();
            var list = new List<BookingRecord>();

            string[] avatarCycle = new string[] {
                "~/Images/admin_icons/avatar_coral.svg",
                "~/Images/admin_icons/avatar_teal.svg",
                "~/Images/admin_icons/avatar_gold.svg",
                "~/Images/admin_icons/avatar_purple.svg",
                "~/Images/admin_icons/avatar_blue.svg",
                "~/Images/admin_icons/avatar_green.svg"
            };

            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (count >= 5) break;

                DateTime bDate = Convert.ToDateTime(row["BookingDate"]);
                string status = row["Status"].ToString();

                list.Add(new BookingRecord
                {
                    BookingId = Convert.ToInt32(row["BookingId"]),
                    CustomerName = row["CustomerName"].ToString(),
                    SalonName = row["SalonName"].ToString(),
                    BookingDate = bDate,
                    BookingDateStr = bDate.ToString("dd MMM-yyyy"),
                    Status = status,
                    StatusDisplay = status,
                    StatusCssClass = string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase)
                        ? "admin-status-badge badge-completed"
                        : "admin-status-badge badge-pending",
                    AvatarUrl = avatarCycle[count % avatarCycle.Length]
                });

                count++;
            }

            if (list.Count == 0)
            {
                rptRecentBookings.Visible = false;
                pnlNoRecentBookings.Visible = true;
            }
            else
            {
                rptRecentBookings.Visible = true;
                pnlNoRecentBookings.Visible = false;
                rptRecentBookings.DataSource = list;
                rptRecentBookings.DataBind();
            }
        }

        protected void btnNavLogout_Click(object sender, EventArgs e)
        {
            // Clear session and redirect to Admin Login
            Session.Remove("IsAdminLoggedIn");
            Session.Remove("AdminName");
            Session.Remove("AdminEmail");

            Response.Redirect("AdminLogin.aspx?logout=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}

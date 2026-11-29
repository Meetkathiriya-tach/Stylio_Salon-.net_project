using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;

namespace Stylio_Salon
{
    public partial class AdminUsers : Page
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
                if (Session["AdminName"] != null)
                {
                    string name = Session["AdminName"].ToString();
                    if (!string.IsNullOrEmpty(name))
                    {
                        lblAdminName.Text = name;
                    }
                }

                BindUsers();
            }
        }

        private void BindUsers()
        {
            string search = txtSearchUsers.Text.Trim();

            DataTable dt;
            if (!string.IsNullOrEmpty(search))
            {
                dt = Db.SearchUsers(search);
            }
            else
            {
                dt = Db.GetAllUsers();
            }

            // Ensure all required display columns exist in DataTable
            if (!dt.Columns.Contains("FullName"))
                dt.Columns.Add("FullName", typeof(string));
            if (!dt.Columns.Contains("Phone"))
                dt.Columns.Add("Phone", typeof(string));
            if (!dt.Columns.Contains("JoinedOn"))
                dt.Columns.Add("JoinedOn", typeof(string));
            if (!dt.Columns.Contains("AvatarUrl"))
                dt.Columns.Add("AvatarUrl", typeof(string));
            if (!dt.Columns.Contains("StatusCssClass"))
                dt.Columns.Add("StatusCssClass", typeof(string));
            if (!dt.Columns.Contains("Status"))
                dt.Columns.Add("Status", typeof(string));

            string[] avatars = new[] {
                "~/Images/admin_icons/avatar_coral.svg",
                "~/Images/admin_icons/avatar_teal.svg",
                "~/Images/admin_icons/avatar_gold.svg",
                "~/Images/admin_icons/avatar_purple.svg",
                "~/Images/admin_icons/avatar_blue.svg",
                "~/Images/admin_icons/avatar_green.svg"
            };
            var userList = new List<UserRecord>();
            int i = 0;

            foreach (DataRow row in dt.Rows)
            {
                string rawName = row["Name"] != DBNull.Value ? row["Name"].ToString() : "";
                string rawPhone = row["MobileNumber"] != DBNull.Value ? row["MobileNumber"].ToString() : "";
                string rawEmail = row["Email"] != DBNull.Value ? row["Email"].ToString() : "";
                int uid = Convert.ToInt32(row["UserId"]);

                string fullName = !string.IsNullOrWhiteSpace(rawName) ? rawName : "User";
                string phone = !string.IsNullOrWhiteSpace(rawPhone) ? rawPhone : "—";
                string avatar = avatars[i % avatars.Length];
                string status = "Active";
                string statusCss = "admin-user-badge-active";
                string joined = "Active Member";

                // Populate DataTable columns
                row["FullName"] = fullName;
                row["Phone"] = phone;
                row["JoinedOn"] = joined;
                row["AvatarUrl"] = avatar;
                row["Status"] = status;
                row["StatusCssClass"] = statusCss;

                // Populate Generic Collection
                userList.Add(new UserRecord
                {
                    UserId = uid,
                    Name = rawName,
                    FullName = fullName,
                    Email = rawEmail,
                    MobileNumber = rawPhone,
                    Phone = phone,
                    Role = "Customer",
                    AvatarUrl = avatar,
                    Status = status,
                    StatusCssClass = statusCss,
                    JoinedOn = joined
                });

                i++;
            }

            int pageSize = 5;
            int totalCount = userList.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / pageSize));
            int currentPage = ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            if (currentPage < 1) currentPage = 1;
            if (currentPage > totalPages) currentPage = totalPages;
            ViewState["CurrentPage"] = currentPage;

            var pagedList = new List<UserRecord>();
            int startIdx = (currentPage - 1) * pageSize;
            for (int idx = startIdx; idx < startIdx + pageSize && idx < totalCount; idx++)
            {
                pagedList.Add(userList[idx]);
            }

            if (pagedList.Count == 0)
            {
                rptUsers.Visible = false;
                pnlNoUsers.Visible = true;
                lblPaginationInfo.Text = "Showing 0 of 0 users";
            }
            else
            {
                rptUsers.Visible = true;
                pnlNoUsers.Visible = false;
                rptUsers.DataSource = pagedList;
                rptUsers.DataBind();
                lblPaginationInfo.Text = string.Format("Showing {0} to {1} of {2} users", startIdx + 1, startIdx + pagedList.Count, totalCount);
            }

            btnPage1.CssClass = "admin-page-btn" + (currentPage == 1 ? " admin-page-btn-active" : "");
            btnPage2.Visible = totalPages >= 2;
            btnPage2.CssClass = "admin-page-btn" + (currentPage == 2 ? " admin-page-btn-active" : "");
        }

        protected void btnPage1_Click(object sender, EventArgs e)
        {
            ViewState["CurrentPage"] = 1;
            BindUsers();
        }

        protected void btnPage2_Click(object sender, EventArgs e)
        {
            ViewState["CurrentPage"] = 2;
            BindUsers();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            int currentPage = ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            if (currentPage > 1) ViewState["CurrentPage"] = currentPage - 1;
            BindUsers();
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            int currentPage = ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            ViewState["CurrentPage"] = currentPage + 1;
            BindUsers();
        }

        protected void txtSearchUsers_TextChanged(object sender, EventArgs e)
        {
            ViewState["CurrentPage"] = 1;
            BindUsers();
        }

        protected void rptUsers_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteUser")
            {
                int userId;
                if (int.TryParse(e.CommandArgument.ToString(), out userId))
                {
                    Db.DeleteUser(userId);
                    BindUsers();
                }
            }
        }

        protected void btnNavLogout_Click(object sender, EventArgs e)
        {
            Session.Remove("IsAdminLoggedIn");
            Session.Remove("AdminName");
            Session.Remove("AdminEmail");

            Response.Redirect("AdminLogin.aspx?logout=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}

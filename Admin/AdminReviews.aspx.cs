using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Stylio_Salon
{
    public partial class AdminReviews : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Enforce admin login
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

                BindReviews();
            }
        }

        private void BindReviews()
        {
            List<ReviewRecord> reviews = Db.GetReviewsList();
            string keyword = txtSearchReviews.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                keyword = txtSearch.Text.Trim();
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                reviews = reviews.Where(r =>
                    (r.CustomerName != null && r.CustomerName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (r.SalonName != null && r.SalonName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (r.Comment != null && r.Comment.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            int pageSize = 3;
            int totalCount = reviews.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / pageSize));
            int currentPage = ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            if (currentPage < 1) currentPage = 1;
            if (currentPage > totalPages) currentPage = totalPages;
            ViewState["CurrentPage"] = currentPage;

            var paged = reviews.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            if (paged.Count == 0)
            {
                rptReviews.Visible = false;
                pnlNoReviews.Visible = true;
                lblPaginationInfo.Text = "Showing 0 of 0 reviews";
            }
            else
            {
                rptReviews.Visible = true;
                pnlNoReviews.Visible = false;
                rptReviews.DataSource = paged;
                rptReviews.DataBind();
                int startNum = (currentPage - 1) * pageSize + 1;
                lblPaginationInfo.Text = string.Format("Showing {0} to {1} of {2} reviews", startNum, startNum + paged.Count - 1, totalCount);
            }

            btnPage1.CssClass = "admin-page-btn" + (currentPage == 1 ? " admin-page-btn-active" : "");
            btnPage2.Visible = totalPages >= 2;
            btnPage2.CssClass = "admin-page-btn" + (currentPage == 2 ? " admin-page-btn-active" : "");
        }

        protected void btnPage1_Click(object sender, EventArgs e)
        {
            ViewState["CurrentPage"] = 1;
            BindReviews();
        }

        protected void btnPage2_Click(object sender, EventArgs e)
        {
            ViewState["CurrentPage"] = 2;
            BindReviews();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            int currentPage = ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            if (currentPage > 1) ViewState["CurrentPage"] = currentPage - 1;
            BindReviews();
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            int currentPage = ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            ViewState["CurrentPage"] = currentPage + 1;
            BindReviews();
        }

        protected void txtSearchReviews_TextChanged(object sender, EventArgs e)
        {
            ViewState["CurrentPage"] = 1;
            BindReviews();
        }

        protected void rptReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int reviewId;
            if (e.CommandArgument != null && int.TryParse(e.CommandArgument.ToString(), out reviewId))
            {
                if (e.CommandName == "Approve")
                {
                    Db.UpdateReviewStatus(reviewId, "Approved");
                    BindReviews();
                }
                else if (e.CommandName == "Delete")
                {
                    Db.DeleteReview(reviewId);
                    BindReviews();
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

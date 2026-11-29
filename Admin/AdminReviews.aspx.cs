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

            if (reviews.Count == 0)
            {
                rptReviews.Visible = false;
                pnlNoReviews.Visible = true;
            }
            else
            {
                rptReviews.Visible = true;
                pnlNoReviews.Visible = false;
                rptReviews.DataSource = reviews;
                rptReviews.DataBind();
            }

            lblPaginationInfo.Text = string.Format("Showing 1 to {0} of {1} reviews", reviews.Count, Db.GetTotalReviews());
        }

        protected void txtSearchReviews_TextChanged(object sender, EventArgs e)
        {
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

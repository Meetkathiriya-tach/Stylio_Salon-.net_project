using System;
using System.Collections.Generic;

namespace Stylio_Salon
{
    public partial class guest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Already logged in? Send them to the logged-in home instead of guest mode.
            if (Session["IsLoggedIn"] != null && (bool)Session["IsLoggedIn"])
            {
                Response.Redirect("Default.aspx");
                return;
            }

            if (!IsPostBack)
            {
                BindPopularSalons();
                BindServices();
                BindReviews();
            }
        }

        private void BindPopularSalons()
        {
            List<Salon> salons = Db.GetSalonsList();
            rptSalons.DataSource = salons;
            rptSalons.DataBind();
        }

        private void BindServices()
        {
            List<Service> services = Db.GetCatalogServicesList();
            rptServices.DataSource = services;
            rptServices.DataBind();
        }

        private void BindReviews()
        {
            List<Review> reviews = Db.GetApprovedReviewsList();
            if (ReviewsPage.SubmittedReviews.Count > 0)
            {
                reviews.InsertRange(0, ReviewsPage.SubmittedReviews);
            }

            if (reviews.Count == 0)
            {
                reviews = new List<Review>
                {
                    new Review
                    {
                        Name = "Khush Patel",
                        Comment = "Great Experience! Very Professional Staff and Clean Environment.",
                        AvatarUrl = "~/Images/DefaultScreen/reviewer1.png"
                    },
                    new Review
                    {
                        Name = "Viraj Vaja",
                        Comment = "Loved The Haircut and Service, Highly Recommended!",
                        AvatarUrl = "~/Images/DefaultScreen/reviewer1.png"
                    },
                    new Review
                    {
                        Name = "Meet Patel",
                        Comment = "Best Salon in Town! Will visit Again.",
                        AvatarUrl = "~/Images/DefaultScreen/reviewer1.png"
                    }
                };
            }

            rptReviews.DataSource = reviews;
            rptReviews.DataBind();
        }

        // ---------------- Navigation Handlers ----------------
        protected void lnkHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }

        protected void lnkServices_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void lnkSalon_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void lnkReviews_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void lnkAboutUs_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        // ---------------- Login / Register Handlers ----------------
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("Register.aspx");
        }

        // ---------------- Search Handler ----------------
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        // ---------------- Salon Card Handler ----------------
        protected void rptSalons_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                string salonId = e.CommandArgument != null ? e.CommandArgument.ToString() : "1";
                Response.Redirect("SalonDetails.aspx?id=" + Server.UrlEncode(salonId));
            }
        }

        // ---------------- Services / Reviews "View All" ----------------
        protected void lnkServicesViewAll_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void lnkReviewsViewAll_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void lnkReviewPrev_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void lnkReviewNext_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Web.UI.WebControls;

namespace Stylio_Salon
{
    public partial class Services : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                CheckAuth();
                BindCatalog();
            }
        }

        private void CheckAuth()
        {
            bool isLoggedIn = Session["IsLoggedIn"] != null && (bool)Session["IsLoggedIn"];
            if (isLoggedIn)
            {
                btnLogin.Visible = false;
                btnRegister.Text = "Logout (" + (Session["UserName"] as string ?? "User") + ")";
                btnRegister.CssClass = "btn-nav-login";
                btnRegister.Click -= btnRegister_Click;
                btnRegister.Click += (s, ev) =>
                {
                    Session.Clear();
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                };
            }
        }

        private void BindCatalog()
        {
            var dbServices = Db.GetServicesList();
            var catalog = new List<ServiceCatalogItem>();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var svc in dbServices)
            {
                if (!string.Equals(svc.Status, "Active", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!seen.Add(svc.ServiceName))
                    continue;

                catalog.Add(new ServiceCatalogItem
                {
                    Name = svc.ServiceName,
                    Category = svc.Category,
                    Description = string.IsNullOrEmpty(svc.Description)
                        ? "Professional grooming and styling treatment at " + svc.SalonName + "."
                        : svc.Description,
                    Duration = svc.Duration,
                    PriceRange = svc.PriceDisplay,
                    IconUrl = svc.IconUrl
                });
            }

            if (catalog.Count == 0)
            {
                catalog = Db.GetServiceCatalogList();
            }

            rptCatalog.DataSource = catalog;
            rptCatalog.DataBind();
        }

        protected void rptCatalog_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "BookService")
            {
                string serviceName = e.CommandArgument.ToString();
                Session["PreSelectedService"] = serviceName;
                Response.Redirect("Salon.aspx?service=" + Server.UrlEncode(serviceName));
            }
        }

        protected void lnkHome_Click(object sender, EventArgs e)
        {
            bool isLoggedIn = Session["IsLoggedIn"] != null && (bool)Session["IsLoggedIn"];
            Response.Redirect("Default.aspx");
        }

        protected void lnkSalon_Click(object sender, EventArgs e)
        {
            Response.Redirect("Salon.aspx");
        }

        protected void lnkServices_Click(object sender, EventArgs e)
        {
            Response.Redirect("Services.aspx");
        }

        protected void lnkReviews_Click(object sender, EventArgs e)
        {
            Response.Redirect("Reviews.aspx");
        }

        protected void lnkAboutUs_Click(object sender, EventArgs e)
        {
            Response.Redirect("AboutUs.aspx");
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            Response.Redirect("Register.aspx");
        }
    }
}

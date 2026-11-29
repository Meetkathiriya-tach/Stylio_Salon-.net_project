using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Stylio_Salon
{
    public partial class AdminServices : Page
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

                BindServices();
            }
        }

        private void BindServices()
        {
            List<ServiceRecord> services = Db.GetServicesList();
            string search = txtSearchServices.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                search = txtSearch.Text.Trim();
            }

            if (!string.IsNullOrEmpty(search))
            {
                services = services.Where(s =>
                    (s.ServiceName != null && s.ServiceName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (s.SalonName != null && s.SalonName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (s.Category != null && s.Category.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (s.Duration != null && s.Duration.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            int pageSize = 5;
            int totalCount = services.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / pageSize));
            int currentPage = ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            if (currentPage < 1) currentPage = 1;
            if (currentPage > totalPages) currentPage = totalPages;
            ViewState["CurrentPage"] = currentPage;

            var paged = services.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            if (paged.Count == 0)
            {
                rptServices.Visible = false;
                pnlNoServices.Visible = true;
                lblPaginationInfo.Text = "Showing 0 of 0 services";
            }
            else
            {
                rptServices.Visible = true;
                pnlNoServices.Visible = false;
                rptServices.DataSource = paged;
                rptServices.DataBind();
                int startNum = (currentPage - 1) * pageSize + 1;
                lblPaginationInfo.Text = string.Format("Showing {0} to {1} of {2} services", startNum, startNum + paged.Count - 1, totalCount);
            }

            btnPage1.CssClass = "admin-page-btn" + (currentPage == 1 ? " admin-page-btn-active" : "");
            btnPage2.Visible = totalPages >= 2;
            btnPage2.CssClass = "admin-page-btn" + (currentPage == 2 ? " admin-page-btn-active" : "");
        }

        protected void btnPage1_Click(object sender, EventArgs e)
        {
            ViewState["CurrentPage"] = 1;
            BindServices();
        }

        protected void btnPage2_Click(object sender, EventArgs e)
        {
            ViewState["CurrentPage"] = 2;
            BindServices();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            int currentPage = ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            if (currentPage > 1) ViewState["CurrentPage"] = currentPage - 1;
            BindServices();
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            int currentPage = ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            ViewState["CurrentPage"] = currentPage + 1;
            BindServices();
        }

        protected void txtSearchServices_TextChanged(object sender, EventArgs e)
        {
            ViewState["CurrentPage"] = 1;
            BindServices();
        }

        protected void rptServices_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteService" && e.CommandArgument != null)
            {
                int serviceId;
                if (int.TryParse(e.CommandArgument.ToString(), out serviceId))
                {
                    Db.DeleteService(serviceId);
                    BindServices();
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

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

            if (services.Count == 0)
            {
                rptServices.Visible = false;
                pnlNoServices.Visible = true;
            }
            else
            {
                rptServices.Visible = true;
                pnlNoServices.Visible = false;
                rptServices.DataSource = services;
                rptServices.DataBind();
            }

            lblPaginationInfo.Text = string.Format("Showing 1 to {0} of {1} services", services.Count, Db.GetTotalServices());
        }

        protected void txtSearchServices_TextChanged(object sender, EventArgs e)
        {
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

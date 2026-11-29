using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Stylio_Salon
{
    public partial class AdminSalons : Page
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

                BindSalons();
            }
        }

        private void BindSalons()
        {
            List<SalonRecord> salons = Db.GetAdminSalonsList();
            string keyword = txtSearchSalons.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                keyword = txtSearch.Text.Trim();
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                salons = salons.Where(s =>
                    (s.SalonName != null && s.SalonName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (s.Address != null && s.Address.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (s.OwnerName != null && s.OwnerName.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (s.SalonDescription != null && s.SalonDescription.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            if (salons.Count == 0)
            {
                rptSalons.Visible = false;
                pnlNoSalons.Visible = true;
            }
            else
            {
                rptSalons.Visible = true;
                pnlNoSalons.Visible = false;
                rptSalons.DataSource = salons;
                rptSalons.DataBind();
            }

            lblSalonsPaginationInfo.Text = string.Format("Showing 1 to {0} of {1} Salons", salons.Count, Db.GetTotalSalons());
        }

        protected void txtSearchSalons_TextChanged(object sender, EventArgs e)
        {
            BindSalons();
        }

        protected void rptSalons_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int salonId = 0;
            if (e.CommandArgument != null)
            {
                int.TryParse(e.CommandArgument.ToString(), out salonId);
            }

            if (e.CommandName == "ViewDetails" && salonId > 0)
            {
                DataRow r = Db.GetSalonById(salonId);
                if (r != null)
                {
                    string sName = r["SalonName"].ToString();
                    lblModalTitle.Text = "Salon Details - " + sName;
                    imgModalSalonPhoto.ImageUrl = Db.ResolveSalonImage(r["SalonImage"]);
                    lblValName.Text = sName;
                    lblValOwner.Text = r["OwnerName"] != DBNull.Value ? r["OwnerName"].ToString() : "—";
                    lblValAddress.Text = r["Address"] != DBNull.Value ? r["Address"].ToString() : "—";
                    lblValServices.Text = r["SalonDescription"] != DBNull.Value ? r["SalonDescription"].ToString() : "—";
                    lblValRating.Text = "4.8 / 5.0";
                    lblValStatus.Text = "Active";
                    pnlSalonDetailsModal.Visible = true;
                }
            }
            else if (e.CommandName == "DeleteSalon" && salonId > 0)
            {
                bool deleted = Db.DeleteSalon(salonId);
                if (deleted)
                {
                    ShowAlert("Salon has been successfully removed from database.");
                }
                else
                {
                    ShowAlert("Could not delete salon.");
                }
                BindSalons();
            }
        }

        protected void btnCloseDetails_Click(object sender, EventArgs e)
        {
            pnlSalonDetailsModal.Visible = false;
        }

        private void ShowAlert(string msg)
        {
            lblAlertMessage.Text = msg;
            pnlAlertBanner.Visible = true;
        }

        protected void btnCloseAlert_Click(object sender, EventArgs e)
        {
            pnlAlertBanner.Visible = false;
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

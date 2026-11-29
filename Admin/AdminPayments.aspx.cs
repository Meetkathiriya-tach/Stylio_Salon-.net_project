using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Stylio_Salon
{
    public partial class AdminPayments : Page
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

                LoadPaymentStats();
                BindPayments();
            }
        }

        private void LoadPaymentStats()
        {
            decimal totalRevenue = Db.GetTotalRevenue();
            int totalUsers = Db.GetTotalUsers();

            lblTotalValue.Text = "\u20B9" + totalRevenue.ToString("N0");
            lblTodayValue.Text = "\u20B9" + totalRevenue.ToString("N0");
            lblNewUsersValue.Text = totalUsers.ToString("N0");
        }

        private void BindPayments()
        {
            List<PaymentRecord> payments = Db.GetPaymentsList();
            string search = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                payments = payments.Where(p =>
                    (p.CustomerName != null && p.CustomerName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (p.TransactionId != null && p.TransactionId.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (p.ServiceName != null && p.ServiceName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (p.PaymentMethod != null && p.PaymentMethod.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                ).ToList();
            }

            if (payments.Count == 0)
            {
                rptPayments.Visible = false;
                pnlNoPayments.Visible = true;
            }
            else
            {
                rptPayments.Visible = true;
                pnlNoPayments.Visible = false;
                rptPayments.DataSource = payments;
                rptPayments.DataBind();
            }
        }

        private void ShowReceiptModal(string txnId, string customer, string service, string amount, string method, string date, string status)
        {
            lblModalTitle.Text = "Payment Receipt - " + customer;
            lblValTxnId.Text = txnId;
            lblValCustomer.Text = customer;
            lblValService.Text = service;
            lblValAmount.Text = amount;
            lblValMethod.Text = method;
            lblValDate.Text = date;
            lblValStatus.Text = (status ?? "Completed") + " \u2714";
            pnlPaymentDetailsModal.Visible = true;
        }

        protected void rptPayments_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int paymentId;
            if (e.CommandArgument != null && int.TryParse(e.CommandArgument.ToString(), out paymentId))
            {
                DataRow r = Db.GetPaymentById(paymentId);
                if (e.CommandName == "ViewReceipt" && r != null)
                {
                    string customer = r["CustomerName"].ToString();
                    string txn = r["TransactionId"].ToString();
                    string service = r["ServiceName"] != DBNull.Value ? r["ServiceName"].ToString() : "Hair Cut";
                    string amount = "₹" + Convert.ToDecimal(r["Amount"]).ToString("N0");
                    string method = r["PaymentMethod"].ToString();
                    string date = Convert.ToDateTime(r["PaymentDate"]).ToString("dd MMM, yyyy");
                    string status = r["Status"].ToString();
                    ShowReceiptModal(txn, customer, service, amount, method, date, status);
                }
                else if (e.CommandName == "PrintReceipt" && r != null)
                {
                    string customer = r["CustomerName"].ToString();
                    string txn = r["TransactionId"].ToString();
                    string service = r["ServiceName"] != DBNull.Value ? r["ServiceName"].ToString() : "Hair Cut";
                    string amount = "₹" + Convert.ToDecimal(r["Amount"]).ToString("N0");
                    string method = r["PaymentMethod"].ToString();
                    string date = Convert.ToDateTime(r["PaymentDate"]).ToString("dd MMM, yyyy");
                    string status = r["Status"].ToString();
                    ShowReceiptModal(txn, customer, service, amount, method, date, status);
                    ClientScript.RegisterStartupScript(this.GetType(), "PrintReceipt", "window.print();", true);
                }
                else if (e.CommandName == "MarkCompleted")
                {
                    Db.UpdatePaymentStatus(paymentId, "Completed");
                    ShowAlert("Payment marked as Completed.");
                    BindPayments();
                }
                else if (e.CommandName == "DeletePayment")
                {
                    Db.DeletePayment(paymentId);
                    ShowAlert("Payment deleted from database.");
                    LoadPaymentStats();
                    BindPayments();
                }
            }
        }

        protected void btnCloseDetails_Click(object sender, EventArgs e)
        {
            pnlPaymentDetailsModal.Visible = false;
        }

        protected void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "PrintReceiptModal", "window.print();", true);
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

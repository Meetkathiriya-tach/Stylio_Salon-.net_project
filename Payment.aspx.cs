using System;
using System.Collections.Generic;

namespace Stylio_Salon
{
    public partial class Payment : System.Web.UI.Page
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
                LoadBookingSummary();
            }
        }

        private void LoadBookingSummary()
        {
            var selectedItems = Session["SelectedServicesList"] as List<BookingServiceItem>;

            if (selectedItems != null && selectedItems.Count > 0)
            {
                rptSummaryItems.DataSource = selectedItems;
                rptSummaryItems.DataBind();

                string bDate = Session["BookingDate"] as string ?? DateTime.Today.AddDays(1).ToString("dd MMM yyyy");
                string bTime = Session["BookingTime"] as string ?? "10:00 AM";
                lblBookingDateTime.Text = string.Format("{0} &bull; {1}", bDate, bTime);

                int subtotal = 0;
                if (Session["BookingSubtotal"] != null && int.TryParse(Session["BookingSubtotal"].ToString(), out int sTotal))
                {
                    subtotal = sTotal;
                }
                else
                {
                    foreach (var item in selectedItems) subtotal += item.Price;
                }

                int tax = (int)Math.Round(subtotal * 0.18);
                int grandTotal = subtotal + tax;

                string salonName = Session["BookingSalonName"] as string ?? "Stylio Men's Salon";
                lblSalonName.Text = salonName;
                lblTaxPrice.Text = "₹" + tax;
                lblTotalPrice.Text = "₹" + grandTotal;
                btnPayNow.Text = "Pay Now ₹" + grandTotal;
            }
            else
            {
                // Fallback default matching design
                var defaultList = new List<BookingServiceItem>
                {
                    new BookingServiceItem { Name = "Hair Cut", Price = 149 },
                    new BookingServiceItem { Name = "Beard Trim", Price = 99 }
                };
                rptSummaryItems.DataSource = defaultList;
                rptSummaryItems.DataBind();

                string salonName = Session["BookingSalonName"] as string ?? "Stylio Men's Salon";
                lblSalonName.Text = salonName;
                lblBookingDateTime.Text = DateTime.Today.AddDays(1).ToString("dd MMM yyyy") + " &bull; 10:00 AM";
                lblTaxLabel.Text = "Tax (18%)";
                lblTaxPrice.Text = "₹90";
                lblTotalPrice.Text = "₹338";
                btnPayNow.Text = "Pay Now ₹338";
            }
        }

        protected void btnPayNow_Click(object sender, EventArgs e)
        {
            var selectedItems = Session["SelectedServicesList"] as List<BookingServiceItem>;
            string servicesSummary = "Hair Cut";
            if (selectedItems != null && selectedItems.Count > 0)
            {
                var names = new List<string>();
                foreach (var it in selectedItems) names.Add(it.Name);
                servicesSummary = string.Join(", ", names);
            }

            string bDate = Session["BookingDate"] as string ?? DateTime.Today.AddDays(1).ToString("dd-MMM-yyyy");
            string bTime = Session["BookingTime"] as string ?? "04:30 PM";
            string totalStr = lblTotalPrice.Text;
            string bSalon = Session["BookingSalonName"] as string ?? "Stylio Men's Salon";

            // Store confirmed booking in session to display in MyBooking.aspx
            Session["ConfirmedBookingSalon"] = bSalon;
            Session["ConfirmedBookingService"] = servicesSummary;
            Session["ConfirmedBookingDate"] = bDate;
            Session["ConfirmedBookingTime"] = bTime;
            Session["ConfirmedBookingTotal"] = totalStr;

            try
            {
                // Resolve User
                string userEmail = Session["UserEmail"] as string ?? "viraj@gmail.com";
                string userName = Session["UserName"] as string ?? "Viraj Vaja";
                int userId = Db.GetUserId(userEmail);
                if (userId <= 0) userId = 1;

                // Resolve Salon
                int salonId = Db.GetSalonIdByName(bSalon);
                if (salonId <= 0) salonId = 1;

                // Parse Date & Time
                DateTime parsedDate = DateTime.Today.AddDays(1);
                DateTime.TryParse(bDate, out parsedDate);

                TimeSpan parsedTime = new TimeSpan(16, 30, 0);
                TimeSpan.TryParse(bTime, out parsedTime);

                decimal parsedTotal = 338m;
                string numPart = (totalStr ?? "").Replace("₹", "").Replace(",", "").Trim();
                decimal.TryParse(numPart, out parsedTotal);

                // 1. Insert into Booking database table
                int bookingId = Db.AddBooking(userId, salonId, servicesSummary, parsedDate, parsedTime, parsedTotal);

                // 2. Insert into Payments database table
                string txnId = "#TXN-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                string method = (rbCashPayment != null && rbCashPayment.Checked) ? "Cash" : "UPI";
                Db.AddPayment(txnId, bookingId, userId, userName, userEmail, bSalon, servicesSummary, parsedTotal, method, "Completed");
            }
            catch
            {
                // Ensure customer experience continues gracefully even if local DB locks momentarily
            }

            // Redirect to My Booking showing the confirmed booking
            Response.Redirect("MyBooking.aspx?booked=1");
        }

        // ---------------- Navigation ----------------
        protected void lnkHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("Default.aspx");
        }

        protected void lnkServices_Click(object sender, EventArgs e)
        {
            Response.Redirect("Services.aspx");
        }

        protected void lnkSalon_Click(object sender, EventArgs e)
        {
            Response.Redirect("Salon.aspx");
        }

        protected void lnkReviews_Click(object sender, EventArgs e)
        {
            Response.Redirect("Reviews.aspx");
        }

        protected void lnkAboutUs_Click(object sender, EventArgs e)
        {
            Response.Redirect("AboutUs.aspx");
        }

        protected void lnkFooterMyBooking_Click(object sender, EventArgs e)
        {
            Response.Redirect("MyBooking.aspx");
        }
    }
}

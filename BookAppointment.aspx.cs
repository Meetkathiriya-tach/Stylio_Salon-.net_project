using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Stylio_Salon
{
    public partial class BookAppointment : System.Web.UI.Page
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
                string sId = Request.QueryString["salonId"];
                if (!string.IsNullOrEmpty(sId) && int.TryParse(sId, out int parsedSalonId))
                {
                    Session["BookingSalonId"] = sId;
                    var salonRow = Db.GetSalonById(parsedSalonId);
                    Session["BookingSalonName"] = salonRow != null
                        ? salonRow["SalonName"].ToString()
                        : "Stylio Men's Salon";
                }
                else if (Session["BookingSalonName"] == null)
                {
                    Session["BookingSalonName"] = "Stylio Men's Salon";
                }

                DateTime defaultDate = DateTime.Today.AddDays(1);
                calBooking.VisibleDate = new DateTime(defaultDate.Year, defaultDate.Month, 1);
                calBooking.SelectedDate = defaultDate;

                if (ddlCalYear.Items.FindByValue(defaultDate.Year.ToString()) != null)
                    ddlCalYear.SelectedValue = defaultDate.Year.ToString();
                if (ddlCalMonth.Items.FindByValue(defaultDate.Month.ToString()) != null)
                    ddlCalMonth.SelectedValue = defaultDate.Month.ToString();
                lblSelectedDateDisplay.Text = calBooking.SelectedDate.ToString("yyyy-MM-dd");

                // Default time slot selection
                SetSelectedTimeSlot("btnTime1000AM");

                int salonIdForServices = 1;
                if (Session["BookingSalonId"] != null)
                    int.TryParse(Session["BookingSalonId"].ToString(), out salonIdForServices);
                BindBookingServices(salonIdForServices);
            }
        }

        private void BindBookingServices(int salonId)
        {
            var dbServices = Db.GetServicesBySalon(salonId);
            var list = new List<BookingServiceItem>();
            foreach (var s in dbServices)
            {
                int priceVal = 149;
                string cleanPrice = (s.Price ?? "").Replace("₹", "").Replace(",", "").Trim();
                int.TryParse(cleanPrice, out priceVal);
                list.Add(new BookingServiceItem { Name = s.Name, Price = priceVal });
            }

            rptBookingServices.DataSource = list;
            rptBookingServices.DataBind();

            // Pre-select the service passed in QueryString or Session (if user chose one on Services page)
            string preSelected = Request.QueryString["service"];
            if (string.IsNullOrEmpty(preSelected) && Session["PreSelectedService"] != null)
            {
                preSelected = Session["PreSelectedService"].ToString();
                Session.Remove("PreSelectedService");
            }
            if (!string.IsNullOrEmpty(preSelected))
            {
                foreach (RepeaterItem item in rptBookingServices.Items)
                {
                    var chk = item.FindControl("chkService") as CheckBox;
                    var hfName = item.FindControl("hfServiceName") as HiddenField;
                    if (chk != null && hfName != null &&
                        hfName.Value.IndexOf(preSelected, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        chk.Checked = true;
                    }
                }
            }
        }

        // ---------------- Calendar Month / Year Handlers ----------------
        protected void ddlCalMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCalendarDate();
        }

        protected void ddlCalYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCalendarDate();
        }

        protected void btnCalPrev_Click(object sender, EventArgs e)
        {
            DateTime current = calBooking.VisibleDate;
            if (current == DateTime.MinValue) current = DateTime.Today;
            DateTime prevMonth = current.AddMonths(-1);

            SetCalendarMonthYear(prevMonth);
        }

        protected void btnCalNext_Click(object sender, EventArgs e)
        {
            DateTime current = calBooking.VisibleDate;
            if (current == DateTime.MinValue) current = DateTime.Today;
            DateTime nextMonth = current.AddMonths(1);

            SetCalendarMonthYear(nextMonth);
        }

        private void SetCalendarMonthYear(DateTime targetDate)
        {
            string monthVal = targetDate.Month.ToString();
            string yearVal = targetDate.Year.ToString();

            if (ddlCalMonth.Items.FindByValue(monthVal) != null)
                ddlCalMonth.SelectedValue = monthVal;

            if (ddlCalYear.Items.FindByValue(yearVal) != null)
                ddlCalYear.SelectedValue = yearVal;

            calBooking.VisibleDate = new DateTime(targetDate.Year, targetDate.Month, 1);
        }

        private void UpdateCalendarDate()
        {
            int year = int.Parse(ddlCalYear.SelectedValue);
            int month = int.Parse(ddlCalMonth.SelectedValue);
            calBooking.VisibleDate = new DateTime(year, month, 1);
        }

        protected void calBooking_SelectionChanged(object sender, EventArgs e)
        {
            lblSelectedDateDisplay.Text = calBooking.SelectedDate.ToString("yyyy-MM-dd");
        }

        // ---------------- Time Slot Handlers ----------------
        protected void TimeSlot_Click(object sender, EventArgs e)
        {
            LinkButton btn = sender as LinkButton;
            if (btn != null)
            {
                SetSelectedTimeSlot(btn.ID);
            }
        }

        private void SetSelectedTimeSlot(string buttonId)
        {
            // Reset all time slot button classes
            ResetTimeButtonClasses();

            LinkButton targetBtn = FindControl(buttonId) as LinkButton;
            if (targetBtn != null)
            {
                targetBtn.CssClass = "time-slot-btn time-slot-btn-selected";
                lblSelectedTimeDisplay.Text = targetBtn.Text;
            }
        }

        private void ResetTimeButtonClasses()
        {
            btnTime0900AM.CssClass = "time-slot-btn";
            btnTime1000AM.CssClass = "time-slot-btn";
            btnTime1100AM.CssClass = "time-slot-btn";
            btnTime1200PM.CssClass = "time-slot-btn";

            btnTime0100PM.CssClass = "time-slot-btn";
            btnTime0200PM.CssClass = "time-slot-btn";
            btnTime0300PM.CssClass = "time-slot-btn";
            btnTime0400PM.CssClass = "time-slot-btn";

            btnTime0500PM.CssClass = "time-slot-btn";
            btnTime0600PM.CssClass = "time-slot-btn";
            btnTime0700PM.CssClass = "time-slot-btn";
            btnTime0800PM.CssClass = "time-slot-btn";
        }

        // ---------------- Next Button Click ----------------
        protected void btnNext_Click(object sender, EventArgs e)
        {
            var selectedItems = new List<BookingServiceItem>();
            int subtotal = 0;

            foreach (RepeaterItem item in rptBookingServices.Items)
            {
                var chk = item.FindControl("chkService") as CheckBox;
                var hfName = item.FindControl("hfServiceName") as HiddenField;
                var hfPrice = item.FindControl("hfServicePrice") as HiddenField;

                if (chk != null && chk.Checked && hfName != null && hfPrice != null)
                {
                    int priceVal = 0;
                    int.TryParse(hfPrice.Value, out priceVal);
                    selectedItems.Add(new BookingServiceItem { Name = hfName.Value, Price = priceVal });
                    subtotal += priceVal;
                }
            }

            if (selectedItems.Count == 0)
            {
                pnlBookingFeedback.Visible = true;
                lblFeedbackMessage.Text = "Please select at least one service.";
                lblFeedbackMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string selectedDate = string.IsNullOrEmpty(lblSelectedDateDisplay.Text)
                ? (calBooking.SelectedDate != DateTime.MinValue ? calBooking.SelectedDate.ToString("dd MMM yyyy") : "15 May 2026")
                : lblSelectedDateDisplay.Text;

            string selectedTime = string.IsNullOrEmpty(lblSelectedTimeDisplay.Text)
                ? "10:00 AM"
                : lblSelectedTimeDisplay.Text;

            int tax = (int)Math.Round(subtotal * 0.18);
            int grandTotal = subtotal + tax;

            Session["SelectedServicesList"] = selectedItems;
            Session["BookingDate"] = selectedDate;
            Session["BookingTime"] = selectedTime;
            Session["BookingSubtotal"] = subtotal;
            Session["BookingTax"] = tax;
            Session["BookingTotal"] = grandTotal;

            Response.Redirect("Payment.aspx");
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
            Response.Redirect("BookAppointment.aspx");
        }
    }
}

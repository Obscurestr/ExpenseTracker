using System;
using System.Configuration;
using System.Globalization;
using ExpenseTracker.Database;
using ExpenseTracker.Views;

namespace ExpenseTracker.Web
{
    public partial class Expenses : System.Web.UI.Page
    {
        private const string DateFormat = "yyyy-MM-dd";

        private string ConnectionString => ConfigurationManager.ConnectionStrings["ExpenseTrackerDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    new LookupView(ConnectionString).FillUsers(ddlUser);
                }
                catch (DataAccessException ex)
                {
                    litMessage.Text = "<div class=\"message error\">" + Server.HtmlEncode(ex.Message) + "</div>";
                    btnShow.Enabled = false;
                    return;
                }

                DateTime today = DateTime.Today;
                DateTime from = new DateTime(today.Year, today.Month, 1).AddMonths(-2);
                txtFrom.Text = from.ToString(DateFormat, CultureInfo.InvariantCulture);
                txtTo.Text = today.ToString(DateFormat, CultureInfo.InvariantCulture);

                Show();
            }
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            Show();
        }

        private void Show()
        {
            DateTime from, to;

            bool valid =
                DateTime.TryParseExact(txtFrom.Text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out from) &
                DateTime.TryParseExact(txtTo.Text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out to);

            if (!valid || from > to)
            {
                litMessage.Text = "<div class=\"message error\">The selected period is not valid.</div>";
                return;
            }

            int userID = int.Parse(ddlUser.SelectedValue);
            ExpenseView view = new ExpenseView(ConnectionString);

            try
            {
                decimal total = view.ShowExpenses(gvExpenses, userID, from, to);
                view.ShowTotalsByCategory(gvTotals, userID, from, to);
                lblTotal.Text = ExpenseView.FormatRsd(total);
            }
            catch (DataAccessException ex)
            {
                litMessage.Text = "<div class=\"message error\">" + Server.HtmlEncode(ex.Message) + "</div>";
            }
        }
    }
}

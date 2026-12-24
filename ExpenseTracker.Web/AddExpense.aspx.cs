using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using ExpenseTracker.Data;
using ExpenseTracker.Database;
using ExpenseTracker.Views;

namespace ExpenseTracker.Web
{
    public partial class AddExpense : System.Web.UI.Page
    {
        private const string DateFormat = "yyyy-MM-dd";

        private string ConnectionString => ConfigurationManager.ConnectionStrings["ExpenseTrackerDB"].ConnectionString;
        private string ServiceUrl => ConfigurationManager.AppSettings["ExchangeRateServiceUrl"];

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    LookupView lookups = new LookupView(ConnectionString);
                    lookups.FillUsers(ddlUser);
                    lookups.FillCategories(ddlCategory);
                    lookups.FillCurrencies(ddlCurrency);
                }
                catch (DataAccessException ex)
                {
                    litMessage.Text = "<div class=\"message error\">" + Server.HtmlEncode(ex.Message) + "</div>";
                    btnConvert.Enabled = btnSave.Enabled = false;
                }

                txtDate.Text = DateTime.Today.ToString(DateFormat, CultureInfo.InvariantCulture);
            }
        }

        protected void btnConvert_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            List<string> errors;
            Expense expense = ReadForm(out errors);
            ExpenseView view = new ExpenseView(ConnectionString);

            if (errors.Count == 0)
            {
                DateTime rateDate;
                errors = new ExpenseService(ConnectionString, ServiceUrl).CalculateRsd(expense, out rateDate);

                if (errors.Count == 0)
                {
                    litConversion.Text = view.FormatConversion(expense, rateDate);
                    pnlConversion.Visible = true;
                    return;
                }
            }

            pnlConversion.Visible = false;
            ShowErrors(view, errors);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            List<string> errors;
            Expense expense = ReadForm(out errors);
            ExpenseView view = new ExpenseView(ConnectionString);

            if (errors.Count == 0)
            {
                errors = new ExpenseService(ConnectionString, ServiceUrl).Save(expense);
            }

            if (errors.Count > 0)
            {
                ShowErrors(view, errors);
                return;
            }

            litMessage.Text = "<div class=\"message success\">Expense saved: " +
                              ExpenseView.FormatRsd(expense.AmountRSD) +
                              ". <a href=\"Expenses.aspx\">View overview</a></div>";
            ClearForm();
        }

        private Expense ReadForm(out List<string> errors)
        {
            errors = new List<string>();
            Expense expense = new Expense
            {
                UserID = int.Parse(ddlUser.SelectedValue),
                CategoryID = int.Parse(ddlCategory.SelectedValue),
                Description = txtDescription.Text,
                CurrencyCode = ddlCurrency.SelectedValue
            };

            decimal amount;
            if (ExpenseView.TryParseAmount(txtAmount.Text, out amount))
                expense.Amount = amount;
            else
                errors.Add("Amount is not a valid number.");

            DateTime date;
            if (DateTime.TryParseExact(txtDate.Text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                expense.ExpenseDate = date;
            else
                errors.Add("Date is not valid.");

            return expense;
        }

        private void ShowErrors(ExpenseView view, List<string> errors)
        {
            litMessage.Text = "<div class=\"message error\">" + view.FormatErrors(errors) + "</div>";
        }

        private void ClearForm()
        {
            txtDescription.Text = string.Empty;
            txtAmount.Text = string.Empty;
            ddlCategory.SelectedIndex = 0;
            pnlConversion.Visible = false;
        }
    }
}

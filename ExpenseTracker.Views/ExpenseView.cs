using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using ExpenseTracker.Data;

namespace ExpenseTracker.Views
{
    public class ExpenseView
    {
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("en-US");

        private readonly string _connectionString;

        public ExpenseView(string connectionString)
        {
            _connectionString = connectionString;
        }

        public decimal ShowExpenses(GridView grid, int userID, DateTime dateFrom, DateTime dateTo)
        {
            DataTable data = new ExpenseRepository(_connectionString).GetExpenses(userID, dateFrom, dateTo);
            grid.DataSource = data;
            grid.DataBind();

            return data.AsEnumerable().Sum(row => row.Field<decimal>("AmountRSD"));
        }

        public void ShowTotalsByCategory(GridView grid, int userID, DateTime dateFrom, DateTime dateTo)
        {
            grid.DataSource = new ExpenseRepository(_connectionString).GetTotalsByCategory(userID, dateFrom, dateTo);
            grid.DataBind();
        }

        public string FormatConversion(Expense expense, DateTime rateDate)
        {
            if (expense.CurrencyCode == "RSD")
            {
                return "The amount is already in dinars: " + FormatRsd(expense.AmountRSD);
            }

            string text = string.Format(Culture,
                "{0:N2} {1} × {2:N6} = {3} (middle rate of {4:yyyy-MM-dd})",
                expense.Amount, expense.CurrencyCode, expense.ExchangeRate, FormatRsd(expense.AmountRSD), rateDate);

            if (rateDate.Date != expense.ExpenseDate.Date)
            {
                text += ". No rates were published for the selected date, so the most recent earlier rates were used.";
            }
            return HttpUtility.HtmlEncode(text);
        }

        public string FormatErrors(IEnumerable<string> errors)
        {
            return "<ul>" + string.Concat(errors.Select(e => "<li>" + HttpUtility.HtmlEncode(e) + "</li>")) + "</ul>";
        }

        public static string FormatRsd(decimal amount)
        {
            return amount.ToString("N2", Culture) + " RSD";
        }

        public static bool TryParseAmount(string input, out decimal amount)
        {
            amount = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;

            return decimal.TryParse(input.Trim(),
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                Culture, out amount);
        }
    }
}

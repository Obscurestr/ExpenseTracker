using System;
using System.Collections.Generic;

namespace ExpenseTracker.Data
{
    public class Expense
    {
        public const int MaxDescriptionLength = 200;

        public int ExpenseID { get; set; }
        public int UserID { get; set; }
        public int CategoryID { get; set; }
        public string Description { get; set; }

        public decimal Amount { get; set; }

        public string CurrencyCode { get; set; }

        public decimal ExchangeRate { get; set; }

        public decimal AmountRSD { get; set; }
        public DateTime ExpenseDate { get; set; }

        public List<string> Validate()
        {
            List<string> errors = new List<string>();

            if (UserID <= 0)
                errors.Add("Please select a user.");

            if (CategoryID <= 0)
                errors.Add("Please select a category.");

            if (string.IsNullOrWhiteSpace(Description))
                errors.Add("Description is required.");
            else if (Description.Trim().Length > MaxDescriptionLength)
                errors.Add("Description can be at most " + MaxDescriptionLength + " characters long.");

            if (Amount <= 0)
                errors.Add("Amount must be greater than zero.");

            if (string.IsNullOrWhiteSpace(CurrencyCode) || CurrencyCode.Trim().Length != 3)
                errors.Add("Please select a currency.");

            if (ExpenseDate == DateTime.MinValue)
                errors.Add("Date is required.");
            else if (ExpenseDate.Date > DateTime.Today)
                errors.Add("Expense date cannot be in the future.");

            return errors;
        }
    }
}

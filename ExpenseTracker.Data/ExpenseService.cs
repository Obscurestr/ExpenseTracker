using System;
using System.Collections.Generic;
using ExpenseTracker.Database;

namespace ExpenseTracker.Data
{
    public class ExpenseService
    {
        private readonly ExpenseRepository _repository;
        private readonly CurrencyConverter _converter;

        public ExpenseService(string connectionString, string exchangeRateServiceUrl)
        {
            _repository = new ExpenseRepository(connectionString);
            _converter = new CurrencyConverter(exchangeRateServiceUrl);
        }

        public List<string> CalculateRsd(Expense expense, out DateTime rateDate)
        {
            rateDate = DateTime.MinValue;

            List<string> errors = expense.Validate();
            if (errors.Count > 0)
            {
                return errors;
            }

            try
            {
                RsdConversion conversion = _converter.ConvertToRsd(expense.Amount, expense.CurrencyCode, expense.ExpenseDate);
                expense.ExchangeRate = conversion.ExchangeRate;
                expense.AmountRSD = conversion.AmountRSD;
                rateDate = conversion.RateDate;
            }
            catch (CurrencyConversionException ex)
            {
                errors.Add(ex.Message);
            }

            return errors;
        }

        public List<string> Save(Expense expense)
        {
            DateTime rateDate;
            List<string> errors = CalculateRsd(expense, out rateDate);
            if (errors.Count > 0)
            {
                return errors;
            }

            try
            {
                _repository.Insert(expense);
            }
            catch (DataAccessException ex)
            {
                errors.Add("The expense could not be saved. " + ex.Message);
            }
            return errors;
        }
    }
}

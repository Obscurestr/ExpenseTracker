using System;
using System.Net;
using System.Web.Services.Protocols;
using Ws = ExpenseTracker.Data.ExchangeRateWS;

namespace ExpenseTracker.Data
{
    public class RsdConversion
    {
        public decimal ExchangeRate { get; set; }
        public decimal AmountRSD { get; set; }
        public DateTime RateDate { get; set; }
    }

    public class CurrencyConverter
    {
        private const string BaseCurrency = "RSD";
        private const int TimeoutMs = 10000;

        private readonly string _serviceUrl;

        public CurrencyConverter(string serviceUrl)
        {
            _serviceUrl = serviceUrl;
        }

        private Ws.ExchangeRateService CreateClient()
        {
            Ws.ExchangeRateService client = new Ws.ExchangeRateService();
            if (!string.IsNullOrWhiteSpace(_serviceUrl))
            {
                client.Url = _serviceUrl;
            }
            client.Timeout = TimeoutMs;
            return client;
        }

        public RsdConversion ConvertToRsd(decimal amount, string currencyCode, DateTime date)
        {
            try
            {
                using (Ws.ExchangeRateService client = CreateClient())
                {
                    Ws.ConversionResult result = client.Convert(amount, currencyCode, BaseCurrency, date.Date);

                    return new RsdConversion
                    {
                        ExchangeRate = result.Rate,
                        AmountRSD = result.ConvertedAmount,
                        RateDate = result.RateDate
                    };
                }
            }
            catch (SoapException ex)
            {
                throw new CurrencyConversionException(ex.Message, ex);
            }
            catch (WebException ex)
            {
                throw new CurrencyConversionException("The exchange rate service is currently unavailable. Please try again.", ex);
            }
        }

        public string[] GetAvailableCurrencies()
        {
            try
            {
                using (Ws.ExchangeRateService client = CreateClient())
                {
                    return client.GetAvailableCurrencies();
                }
            }
            catch (WebException ex)
            {
                throw new CurrencyConversionException("The exchange rate service is currently unavailable.", ex);
            }
        }
    }

    public class CurrencyConversionException : Exception
    {
        public CurrencyConversionException(string message, Exception inner) : base(message, inner) { }
    }
}

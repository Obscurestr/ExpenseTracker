using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;

namespace ExpenseTracker.ExchangeRates
{
    [WebService(Namespace = "http://expensetracker.example.com/exchangerates/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class ExchangeRateService : System.Web.Services.WebService
    {
        private const string BaseCurrency = "RSD";
        private const string XmlPath = "~/App_Data/ExchangeRates.xml";
        private const string XsdPath = "~/App_Data/ExchangeRates.xsd";

        [WebMethod(Description = "Returns all currency codes from the rate list, including RSD.")]
        public string[] GetAvailableCurrencies()
        {
            XDocument document = LoadRates();

            List<string> currencies = document.Root
                .Elements("Day")
                .Elements("Rate")
                .Select(r => (string)r.Attribute("code"))
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            currencies.Insert(0, BaseCurrency);
            return currencies.ToArray();
        }

        [WebMethod(Description = "Returns the exchange rate of a currency (in RSD) valid on the given date.")]
        public ExchangeRateInfo GetRate(string currencyCode, DateTime date)
        {
            string code = NormalizeCode(currencyCode);

            if (code == BaseCurrency)
            {
                return new ExchangeRateInfo
                {
                    Code = BaseCurrency,
                    Name = "Serbian Dinar",
                    Unit = 1,
                    Rate = 1m,
                    RatePerUnit = 1m,
                    RateDate = date.Date
                };
            }

            XElement day = FindEffectiveDay(date);
            return ReadRate(day, code);
        }

        [WebMethod(Description = "Converts an amount from one currency to another using the rate valid on the given date.")]
        public ConversionResult Convert(decimal amount, string fromCurrency, string toCurrency, DateTime date)
        {
            if (amount <= 0)
            {
                throw new SoapException("Amount must be greater than zero.", SoapException.ClientFaultCode);
            }

            string from = NormalizeCode(fromCurrency);
            string to = NormalizeCode(toCurrency);

            ExchangeRateInfo fromRate = GetRate(from, date);
            ExchangeRateInfo toRate = GetRate(to, date);

            decimal rate = Math.Round(fromRate.RatePerUnit / toRate.RatePerUnit, 6, MidpointRounding.AwayFromZero);
            decimal converted = Math.Round(amount * rate, 2, MidpointRounding.AwayFromZero);

            return new ConversionResult
            {
                Amount = amount,
                FromCurrency = from,
                ToCurrency = to,
                Rate = rate,
                ConvertedAmount = converted,
                RateDate = from != BaseCurrency ? fromRate.RateDate : toRate.RateDate
            };
        }

        private XDocument LoadRates()
        {
            string xml = Server.MapPath(XmlPath);
            string xsd = Server.MapPath(XsdPath);

            XmlReaderSettings settings = new XmlReaderSettings();
            settings.Schemas.Add(null, xsd);
            settings.ValidationType = ValidationType.Schema;

            using (XmlReader reader = XmlReader.Create(xml, settings))
            {
                return XDocument.Load(reader);
            }
        }

        private static string NormalizeCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Trim().Length != 3)
            {
                throw new SoapException("Currency code must be exactly 3 letters (e.g. EUR).",
                                        SoapException.ClientFaultCode);
            }
            return code.Trim().ToUpperInvariant();
        }

        private XElement FindEffectiveDay(DateTime date)
        {
            XElement day = LoadRates().Root
                .Elements("Day")
                .Where(d => (DateTime)d.Attribute("date") <= date.Date)
                .OrderByDescending(d => (DateTime)d.Attribute("date"))
                .FirstOrDefault();

            if (day == null)
            {
                throw new SoapException("No exchange rates available on or before " +
                                        date.ToString("yyyy-MM-dd") + ".",
                                        SoapException.ClientFaultCode);
            }
            return day;
        }

        private static ExchangeRateInfo ReadRate(XElement day, string code)
        {
            XElement rate = day.Elements("Rate")
                .FirstOrDefault(r => (string)r.Attribute("code") == code);

            if (rate == null)
            {
                throw new SoapException("Currency " + code + " is not in the rate list.",
                                        SoapException.ClientFaultCode);
            }

            int unit = (int)rate.Attribute("unit");
            decimal value = (decimal)rate;

            return new ExchangeRateInfo
            {
                Code = code,
                Name = (string)rate.Attribute("name"),
                Unit = unit,
                Rate = value,
                RatePerUnit = value / unit,
                RateDate = (DateTime)day.Attribute("date")
            };
        }
    }

    public class ExchangeRateInfo
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public int Unit { get; set; }
        public decimal Rate { get; set; }
        public decimal RatePerUnit { get; set; }
        public DateTime RateDate { get; set; }
    }

    public class ConversionResult
    {
        public decimal Amount { get; set; }
        public string FromCurrency { get; set; }
        public string ToCurrency { get; set; }
        public decimal Rate { get; set; }
        public decimal ConvertedAmount { get; set; }
        public DateTime RateDate { get; set; }
    }
}
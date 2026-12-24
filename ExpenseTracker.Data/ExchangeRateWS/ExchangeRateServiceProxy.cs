using System;
using System.ComponentModel;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace ExpenseTracker.Data.ExchangeRateWS
{
    [System.Diagnostics.DebuggerStepThrough]
    [DesignerCategory("code")]
    [WebServiceBinding(Name = "ExchangeRateServiceSoap", Namespace = ServiceNamespace.Value)]
    public class ExchangeRateService : SoapHttpClientProtocol
    {
        public ExchangeRateService()
        {
            Url = "http://localhost:50100/ExchangeRateService.asmx";
        }

        [SoapDocumentMethod(ServiceNamespace.Value + "GetAvailableCurrencies",
            RequestNamespace = ServiceNamespace.Value, ResponseNamespace = ServiceNamespace.Value,
            Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public string[] GetAvailableCurrencies()
        {
            object[] results = Invoke("GetAvailableCurrencies", new object[0]);
            return (string[])results[0];
        }

        [SoapDocumentMethod(ServiceNamespace.Value + "GetRate",
            RequestNamespace = ServiceNamespace.Value, ResponseNamespace = ServiceNamespace.Value,
            Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public ExchangeRateInfo GetRate(string currencyCode, DateTime date)
        {
            object[] results = Invoke("GetRate", new object[] { currencyCode, date });
            return (ExchangeRateInfo)results[0];
        }

        [SoapDocumentMethod(ServiceNamespace.Value + "Convert",
            RequestNamespace = ServiceNamespace.Value, ResponseNamespace = ServiceNamespace.Value,
            Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public ConversionResult Convert(decimal amount, string fromCurrency, string toCurrency, DateTime date)
        {
            object[] results = Invoke("Convert", new object[] { amount, fromCurrency, toCurrency, date });
            return (ConversionResult)results[0];
        }
    }

    internal static class ServiceNamespace
    {
        public const string Value = "http://expensetracker.example.com/exchangerates/";
    }

    [Serializable]
    [XmlType(Namespace = ServiceNamespace.Value)]
    public class ExchangeRateInfo
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public int Unit { get; set; }
        public decimal Rate { get; set; }
        public decimal RatePerUnit { get; set; }
        public DateTime RateDate { get; set; }
    }

    [Serializable]
    [XmlType(Namespace = ServiceNamespace.Value)]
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

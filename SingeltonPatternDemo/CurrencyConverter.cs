namespace SingeltonPatternDemo
{
    public class CurrencyConverter
    {
        private IEnumerable<ExchangeRate> _excjangeRates;

        private CurrencyConverter()
        {
            LoadExchangeRates();
        }

        private static Object _lock = new();
       
        private static CurrencyConverter _instance;
        
        /*  Property based Singleton
       public static CurrencyConverter Instance
       {
           get
           {
               lock (_lock)
               {
                   if (_instance == null)
                       _instance = new();
               }
               return _instance;
           }
       }*/

        //  Method based Singleton
        public static CurrencyConverter GetInstance()
        {
            lock (_lock)
            {
                if (_instance == null)
                    _instance = new();
            }
            return _instance;
        }
        private void LoadExchangeRates()
        {
            Thread.Sleep(3000);
            _excjangeRates = new[]
            {
              new ExchangeRate("USD", "SAR", 3.75m),
              new ExchangeRate("USD", "EGP", 30.60m),
              new ExchangeRate("SAR", "EGP", 8.16m),
              new ExchangeRate("EGP", "SAR", 1/8.16m),
              new ExchangeRate("EGP", "USD", 1/30.60m),
            };
        }

        public decimal Convert(string baseCurrency, string targetCurrency, decimal amount)
        {
            var exchangeRate = _excjangeRates.FirstOrDefault(rate => rate.BaseCurrency == baseCurrency && rate.TargetCurrency == targetCurrency);
            return amount * exchangeRate.Rate;
        }
    }
}

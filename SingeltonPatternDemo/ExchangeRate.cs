namespace SingeltonPatternDemo
{
    public class ExchangeRate(string baseCurrency, string targetCurrency, decimal rate)
    {
        public string BaseCurrency { get; } = baseCurrency;
        public string TargetCurrency { get; } = targetCurrency;
        public decimal Rate { get; } = rate;
    }
}

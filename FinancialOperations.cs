public delegate decimal CurrencyTransformer(decimal amount, double factor);

public static class FinancialOperations
{
    public static decimal ApplyTax(decimal amount, double taxRate)
    {
        return amount * (1m + (decimal)taxRate);
    }

    public static decimal ApplyDiscount(decimal amount, double discountPercent)
    {
        return amount - amount * (decimal)discountPercent;
    }

    public static decimal ApplyInflationIndex(decimal amount, double rate)
    {
        return amount * (decimal)rate;
    }
}

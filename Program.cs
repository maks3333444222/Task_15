using System;

class Program
{
    static void Main()
    {
        
        Console.WriteLine("1. Расчёт суммы через делегат");
        CurrencyTransformer transformer;
        transformer = FinancialOperations.ApplyTax;
        Console.WriteLine($"100000 с НДС 20%: {transformer(100000m, 0.20):F2}");
        transformer = FinancialOperations.ApplyDiscount;
        Console.WriteLine($"100000 со скидкой 15%: {transformer(100000m, 0.15):F2}");

        Console.WriteLine("\n2. Журнал операций");
        AuditLogger auditChain = AuditDispatch.LogToConsole;
        auditChain += AuditDispatch.LogToSecurityMonitor;
        auditChain += AuditDispatch.LogToFileSimulation;
        auditChain("Инициализация финансового шлюза");
        auditChain -= AuditDispatch.LogToSecurityMonitor;
        auditChain("Отключение узла мониторинга");

        Console.WriteLine("\n3. Перевод положительных поступлений в доллары");
        decimal[] transactions = { 12000m, -4500m, 85000m, -1200m, 340000m, 0m, 1500m };
        Predicate<decimal> isIncome = x => x > 0;
        Func<decimal, decimal> toDollars = x => Math.Round(x / 90.0m, 2);
        decimal[] income = DataPipelineEngine.FilterTransactions(transactions, isIncome);
        decimal[] dollars = DataPipelineEngine.TransformBatch(income, toDollars);
        Action<decimal> print = val => Console.WriteLine($"Транзакция в валюте: ${val:F2}");
        DataPipelineEngine.ExecuteWorkflow(dollars, print);

        Console.WriteLine("\nПоступления свыше $1000");
        decimal[] largeRubles = DataPipelineEngine.FilterTransactions(transactions,
            x => isIncome(x) && toDollars(x) > 1000m);
        decimal[] large = DataPipelineEngine.TransformBatch(largeRubles, toDollars);
        DataPipelineEngine.ExecuteWorkflow(large, print);
    }
}

# Prakt-15 — Финансовый шлюз

Практическая работа №15 «Делегаты и лямбда-выражения в C#».

Консольная программа рассчитывает сумму с НДС и со скидкой через делегат CurrencyTransformer, а журнал операций использует цепочку обработчиков AuditLogger. Конвейер на Predicate, Func и Action отбирает положительные поступления, переводит их в доллары и отдельно выводит суммы свыше 1000 долларов.

## Исходный код

### Program.cs

```csharp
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
```

### FinancialOperations.cs

```csharp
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
```

### AuditDispatch.cs

```csharp
using System;

public delegate void AuditLogger(string transactionInfo);

public static class AuditDispatch
{
    public static void LogToConsole(string info)
    {
        Console.WriteLine(info);
    }

    public static void LogToSecurityMonitor(string info)
    {
        WriteColored(ConsoleColor.Yellow, $"[FIN-MONITORING] {info}");
    }

    public static void LogToFileSimulation(string info)
    {
        WriteColored(ConsoleColor.Blue, $"[STORAGE-WRITE] {info}");
    }

    private static void WriteColored(ConsoleColor color, string message)
    {
        ConsoleColor previous = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
        }
        finally
        {
            Console.ForegroundColor = previous;
        }
    }
}
```

### DataPipelineEngine.cs

```csharp
using System;

public static class DataPipelineEngine
{
    public static decimal[] FilterTransactions(decimal[] source, Predicate<decimal> condition)
    {
        int count = 0;
        foreach (decimal value in source)
            if (condition(value))
                count++;

        decimal[] result = new decimal[count];
        int index = 0;
        foreach (decimal value in source)
            if (condition(value))
                result[index++] = value;

        return result;
    }

    public static decimal[] TransformBatch(decimal[] source, Func<decimal, decimal> transformer)
    {
        decimal[] result = new decimal[source.Length];
        for (int i = 0; i < source.Length; i++)
            result[i] = transformer(source[i]);

        return result;
    }

    public static void ExecuteWorkflow(decimal[] source, Action<decimal> stepAction)
    {
        foreach (decimal value in source)
            stepAction(value);
    }
}
```

## Скриншоты работы программы

### Скриншот 1

![Скриншот 1 — Prakt-15: код и результат выполнения](01.png)

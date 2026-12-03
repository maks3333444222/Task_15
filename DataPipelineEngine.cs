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

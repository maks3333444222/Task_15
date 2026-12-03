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

using System.Globalization;

namespace Monopoliya;

public static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Monopoliya ===\n");

        IDataProvider dataProvider = new SampleDataProvider();
        var wallets = dataProvider.GetData();
        Console.WriteLine("\nСгенерированы тестовые кошельки:");
        foreach (var w in wallets)
        {
            Console.WriteLine(w);
        }

        DateTime reportMonth = GetReportMonth();
        var year = reportMonth.Year;
        var month = reportMonth.Month;

        Console.WriteLine($"\nОтчет за {year}-{month:D2}\n");
        IReportPrinter reportPrinter = new ConsoleReportPrinter();
        reportPrinter.PrintGroupedTransactions(ReportGenerator.GetTransactionsGroupedByType(wallets, year, month));
        reportPrinter.PrintMostExpensiveTransactions(ReportGenerator.GetMostExpensiveTransactions(wallets, year, month, 3));

        Console.ReadKey();
    }

    private static DateTime GetReportMonth()
    {
        DateTime reportMonth;
        Console.WriteLine("\nВведите месяц для отчета в формате yyyy-MM (например 2025-10)");
        Console.Write("Месяц: ");
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input))
        {
            reportMonth = DateTime.Now;
        }
        else if (!DateTime.TryParseExact(input + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out reportMonth))
        {
            Console.WriteLine("Неправильный формат. Используется текущий месяц.");
            reportMonth = DateTime.Now;
        }

        return reportMonth;
    }
}
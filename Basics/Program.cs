using System.Globalization;
using System.Text;
using Humanizer;

static void HumanizeQuantities()
{
    Console.WriteLine("case".ToQuantity(0));
    Console.WriteLine("case".ToQuantity(1));
    Console.WriteLine("case".ToQuantity(5));
}

static void HumanizeDates()
{
    Console.WriteLine(DateTime.UtcNow.AddHours(-24).Humanize());
    Console.WriteLine(DateTime.UtcNow.AddHours(-2).Humanize());
    Console.WriteLine(TimeSpan.FromDays(1).Humanize());
    Console.WriteLine(TimeSpan.FromDays(16).Humanize());
}

static void GenerateSalesReport(string dataDir, string reportPath)
{
    Directory.CreateDirectory(dataDir);

    var files = Directory.GetFiles(dataDir, "*.txt")
        .Where(file => !string.Equals(Path.GetFileName(file), Path.GetFileName(reportPath), StringComparison.OrdinalIgnoreCase))
        .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
        .ToList();

    var totals = new List<(string FileName, decimal Total)>();
    var grandTotal = 0m;

    foreach (var file in files)
    {
        var fileTotal = 0m;
        foreach (var line in File.ReadLines(file))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (!decimal.TryParse(line.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
                throw new FormatException($"Invalid number '{line}' in {Path.GetFileName(file)}");

            fileTotal += value;
        }

        totals.Add((Path.GetFileName(file), fileTotal));
        grandTotal += fileTotal;
    }

    var report = new StringBuilder();
    report.AppendLine("Sales Summary");
    report.AppendLine("----------------------------");
    report.AppendLine($" Total Sales: {grandTotal.ToString("C", CultureInfo.CurrentCulture)}");
    report.AppendLine();
    report.AppendLine(" Details:");

    foreach (var (fileName, total) in totals)
    {
        report.AppendLine($"  {fileName}: {total.ToString("C", CultureInfo.CurrentCulture)}");
    }

    File.WriteAllText(reportPath, report.ToString());
}

Console.WriteLine("Quantities:");
HumanizeQuantities();

Console.WriteLine("\nDate/Time Manipulation:");
HumanizeDates();

var salesDataDir = Path.Combine(Directory.GetCurrentDirectory(), "SalesData");
var salesReportPath = Path.Combine(salesDataDir, "sales-report.txt");
GenerateSalesReport(salesDataDir, salesReportPath);
Console.WriteLine($"\nSales report written to: {salesReportPath}");

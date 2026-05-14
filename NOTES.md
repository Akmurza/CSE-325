W01 Notes

1. Create a web API with ASP.NET Core controllers

- Proof of existing module content: see res.png (Microsoft Learn completion evidence) and the Contoso Pizza API in this repo.
- Extra pizza entry added to the data store: "BBQ Chicken" in PizzaService (id 3).
- CRUD tests (manual): GET /pizza returns list, GET /pizza/{id} returns item, POST returns 201 with new id, PUT returns 204, DELETE returns 204.

2. Sales summary function (text copy)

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

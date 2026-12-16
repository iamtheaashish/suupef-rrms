
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Suupef.RRMS.Data;
using Suupef.RRMS.Models;

namespace Suupef.RRMS.Services;

public class CsvImportResult
{
    public List<Retailer> ValidRetailers { get; set; } = [];
    public List<string> Errors { get; set; } = [];
    public List<string> Duplicates { get; set; } = [];
}

public class CsvService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    private static readonly string[] Headers =
    [
        "RetailerName",
        "ShopName",
        "Mobile",
        "Longitude",
        "Latitude",
        "CreatedAt",
        "ModifiedAt"
    ];

    public CsvService(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    public async Task<string> ExportAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        var retailers = await db.Retailers
            .AsNoTracking()
            .OrderBy(r => r.Id)
            .ToListAsync();

        var rows = new List<string> { string.Join(",", Headers) };

        foreach (var r in retailers)
        {
            rows.Add(ToCsvRow([
                r.RetailerName,
                r.ShopName,
                r.Mobile,
                r.Longitude.ToString(CultureInfo.InvariantCulture),
                r.Latitude.ToString(CultureInfo.InvariantCulture),
                r.CreatedAt.ToString("O"),
                r.ModifiedAt?.ToString("O") ?? ""
            ]));
        }

        return string.Join(Environment.NewLine, rows);
    }

    public string CreateTemplate()
    {
        return string.Join(",", Headers) + Environment.NewLine;
    }

    public async Task<CsvImportResult> ImportAsync(string csv)
    {
        var result = new CsvImportResult();

        try
        {
            var rows = ParseCsv(csv);

            if (rows.Count < 2)
            {
                result.Errors.Add("CSV contains no retailer records.");
                return result;
            }

            if (!rows[0].Select(x => x.Trim())
                    .SequenceEqual(Headers))
            {
                result.Errors.Add(
                    "Invalid CSV headers. Please use the supplied template.");
                return result;
            }

            await using var db = await _factory.CreateDbContextAsync();

            var existingMobiles = (await db.Retailers
                    .Select(r => r.Mobile)
                    .ToListAsync())
                .Select(m => m.Trim())
                .ToHashSet(StringComparer.Ordinal);

            var seenMobiles = new HashSet<string>(
                StringComparer.Ordinal);

            for (int i = 1; i < rows.Count; i++)
            {
                var row = rows[i];

                if (row.Count != Headers.Length)
                {
                    result.Errors.Add(
                        $"Row {i + 1}: Incorrect number of columns.");
                    continue;
                }

                var mobile = row[2].Trim();

                if (string.IsNullOrWhiteSpace(mobile))
                {
                    result.Errors.Add(
                        $"Row {i + 1}: Mobile number is missing.");
                    continue;
                }

                if (existingMobiles.Contains(mobile))
                {
                    result.Duplicates.Add(
                        $"Row {i + 1}: {mobile} already exists in database.");
                    continue;
                }

                if (!seenMobiles.Add(mobile))
                {
                    result.Duplicates.Add(
                        $"Row {i + 1}: {mobile} is duplicated in this CSV.");
                    continue;
                }

                if (!double.TryParse(row[3],
                        CultureInfo.InvariantCulture, out var longitude) ||
                    !double.TryParse(row[4],
                        CultureInfo.InvariantCulture, out var latitude))
                {
                    result.Errors.Add(
                        $"Row {i + 1}: Invalid coordinates.");
                    continue;
                }

                if (!DateTime.TryParse(row[5],
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind,
                        out var createdAt))
                {
                    result.Errors.Add(
                        $"Row {i + 1}: Invalid CreatedAt date.");
                    continue;
                }

                DateTime? modifiedAt = null;

                if (!string.IsNullOrWhiteSpace(row[6]))
                {
                    if (!DateTime.TryParse(row[6],
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.RoundtripKind,
                            out var parsedModified))
                    {
                        result.Errors.Add(
                            $"Row {i + 1}: Invalid ModifiedAt date.");
                        continue;
                    }

                    modifiedAt = parsedModified;
                }

                var retailer = new Retailer
                {
                    RetailerName = row[0].Trim(),
                    ShopName = row[1].Trim(),
                    Mobile = mobile,
                    Longitude = longitude,
                    Latitude = latitude,
                    CreatedAt = createdAt,
                    ModifiedAt = modifiedAt
                };

                var validationResults = new List<ValidationResult>();

                if (!Validator.TryValidateObject(
                        retailer,
                        new ValidationContext(retailer),
                        validationResults,
                        true))
                {
                    result.Errors.Add(
                        $"Row {i + 1}: " +
                        string.Join("; ",
                            validationResults.Select(v => v.ErrorMessage)));
                    continue;
                }

                result.ValidRetailers.Add(retailer);
            }
        }
        catch (Exception ex)
        {
            result.Errors.Add($"CSV processing failed: {ex.Message}");
        }

        return result;
    }

    public async Task<int> SaveImportedAsync(
        List<Retailer> retailers)
    {
        await using var db = await _factory.CreateDbContextAsync();

        // Recheck duplicates in case database changed after preview.
        var mobiles = retailers.Select(r => r.Mobile).ToList();

        var existing = (await db.Retailers
                .Where(r => mobiles.Contains(r.Mobile))
                .Select(r => r.Mobile)
                .ToListAsync())
            .ToHashSet(StringComparer.Ordinal);

        var toInsert = retailers
            .Where(r => !existing.Contains(r.Mobile))
            .ToList();

        await db.Retailers.AddRangeAsync(toInsert);
        await db.SaveChangesAsync();

        return toInsert.Count;
    }

    public async Task<int> GetRetailerCountAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();
        return await db.Retailers.CountAsync();
    }

    public async Task<int> ClearDatabaseAsync()
    {
        await using var db = await _factory.CreateDbContextAsync();

        int count = await db.Retailers.CountAsync();

        await db.Retailers.ExecuteDeleteAsync();

        // Prevent demo-data seeding on next startup.
        Preferences.Default.Set(
            "DatabaseResetAndSeed_v1", true);

        return count;
    }

    private static string ToCsvRow(IEnumerable<string> values)
    {
        return string.Join(",", values.Select(value =>
            "\"" + value.Replace("\"", "\"\"") + "\""));
    }

    private static List<List<string>> ParseCsv(string csv)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        bool quoted = false;

        for (int i = 0; i < csv.Length; i++)
        {
            char c = csv[i];

            if (c == '"')
            {
                if (quoted && i + 1 < csv.Length &&
                    csv[i + 1] == '"')
                {
                    field.Append('"');
                    i++;
                }
                else
                {
                    quoted = !quoted;
                }
            }
            else if (c == ',' && !quoted)
            {
                row.Add(field.ToString());
                field.Clear();
            }
            else if ((c == '\r' || c == '\n') && !quoted)
            {
                row.Add(field.ToString());
                field.Clear();

                if (row.Any(x => !string.IsNullOrWhiteSpace(x)))
                    rows.Add(row);

                row = [];

                if (c == '\r' && i + 1 < csv.Length &&
                    csv[i + 1] == '\n')
                    i++;
            }
            else
            {
                field.Append(c);
            }
        }

        if (quoted)
            throw new FormatException("Unclosed quoted CSV field.");

        row.Add(field.ToString());

        if (row.Any(x => !string.IsNullOrWhiteSpace(x)))
            rows.Add(row);

        return rows;
    }
}

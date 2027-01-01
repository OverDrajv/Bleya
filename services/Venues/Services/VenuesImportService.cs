using System.Diagnostics;
using System.Security.Cryptography;
using Npgsql;
using Venues.Data;
using Venues.Entities;

namespace Venues.Services;

public class VenuesImportService
{
    private const string ImportKey = "venues_json";

    private readonly VenuesDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly IWebHostEnvironment _environment;

    public VenuesImportService(
        VenuesDbContext context,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        _context = context;
        _configuration = configuration;
        _environment = environment;
    }

    public async Task RunAsync()
    {
        var scriptsDirectory = Path.Combine(
            _environment.ContentRootPath,
            "Scripts");

        var importDirectory = Path.Combine(
            _environment.ContentRootPath,
            "Import");

        var typeNamesPath = Path.Combine(
            scriptsDirectory,
            "type_names.sql");

        var venuesPath = Path.Combine(
            importDirectory,
            "venues.json");

        var importSqlPath = Path.Combine(
            importDirectory,
            "import.sql");

        // 1. Seed venue types on every startup.
        await ExecuteSqlFileAsync(typeNamesPath);

        // 2. Calculate SHA-256 hash of the JSON file.
        await using var stream = File.OpenRead(venuesPath);
        var hashBytes = await SHA256.HashDataAsync(stream);
        var currentHash = Convert.ToHexString(hashBytes)
            .ToLowerInvariant();

        // 3. Check the last successfully imported hash.
        var importState = await _context.ImportStates
            .FindAsync(ImportKey);

        if (importState?.FileHash == currentHash)
        {
            return;
        }

        // 4. Import JSON if it is new or has changed.
        await ExecuteSqlFileAsync(importSqlPath);

        // 5. Save the hash only after successful import.
        if (importState is null)
        {
            importState = new ImportState
            {
                Key = ImportKey,
                FileHash = currentHash,
                ImportedAt = DateTimeOffset.UtcNow
            };

            _context.ImportStates.Add(importState);
        }
        else
        {
            importState.FileHash = currentHash;
            importState.ImportedAt = DateTimeOffset.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    private async Task ExecuteSqlFileAsync(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException(
                $"SQL script not found: {filePath}");
        }

        var connectionString = _configuration
            .GetConnectionString("VenuesDatabase")
            ?? throw new InvalidOperationException(
                "VenuesDatabase connection string is missing.");

        var connection = new NpgsqlConnectionStringBuilder(
            connectionString);

        var startInfo = new ProcessStartInfo
        {
            FileName = "psql",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        startInfo.ArgumentList.Add("-X");
        startInfo.ArgumentList.Add("-v");
        startInfo.ArgumentList.Add("ON_ERROR_STOP=1");
        startInfo.ArgumentList.Add("-f");
        startInfo.ArgumentList.Add(filePath);

        startInfo.Environment["PGHOST"] = connection.Host;
        startInfo.Environment["PGPORT"] =
            connection.Port.ToString();
        startInfo.Environment["PGDATABASE"] = connection.Database;
        startInfo.Environment["PGUSER"] = connection.Username;
        startInfo.Environment["PGPASSWORD"] = connection.Password;

        using var process = new Process
        {
            StartInfo = startInfo
        };

        process.Start();

        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();

        var output = await outputTask;
        var error = await errorTask;

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"Failed to execute SQL script: {filePath}\n{error}");
        }
    }    
}
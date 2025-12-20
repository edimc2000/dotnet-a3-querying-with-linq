using Spectre.Console;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;
using CsvHelper;
using CsvHelper.Configuration;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using JsonShortcut = System.Text.Json.JsonSerializer;
using Table = Spectre.Console.Table;

namespace QueryingWithLinq;

/// <summary>
/// Main program for serializing database data and queries.
/// </summary>
/// <remarks>
/// <para>Author: Eddie C.</para>
/// <para>Version: 1.0</para>
/// <para>Since: 2025</para>
/// </remarks>
internal partial class Program
{
    /// <summary>JSON serializer configuration options.</summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        IncludeFields = true,
        PropertyNameCaseInsensitive = false,
        WriteIndented = true,
        IgnoreReadOnlyProperties = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Allows more characters to display
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    /// <summary>Serializes a DbSet to file in CSV, XML, or JSON format.</summary>
    /// <typeparam name="T">Entity type to serialize.</typeparam>
    /// <param name="formatType">Format: "CSV", "XML", or "JSON".</param>
    /// <param name="dataSet">Data to serialize.</param>
    /// <param name="outputDirectory">Directory to save file.</param>
    /// <param name="fileName">Output filename.</param>
    private static void SerializeToFile<T>
        (string formatType, DbSet<T> dataSet, string outputDirectory, string fileName)
        where T : class
    {
        string filePath = Combine(outputDirectory, fileName);
        switch (formatType)
        {
            case "CSV":
                CsvConfiguration csvConfiguration = new(CultureInfo.InvariantCulture)
                {
                    Encoding = new UTF8Encoding(true)
                };
                using (TextWriter writer =
                       new StreamWriter(filePath, false, csvConfiguration.Encoding))
                using (CsvWriter csv = new(writer, csvConfiguration))
                {
                    csv.WriteRecords(dataSet);
                }
                break;

            case "XML":
                XmlSerializer xmlSerializer = new(dataSet.GetType());
                using ( FileStream fileStream = File.Create(filePath))
                {
                    xmlSerializer.Serialize(fileStream, dataSet);
                }
                break;

            case "JSON":
                using ( FileStream fileStream = File.Create(filePath))
                {
                    JsonShortcut.Serialize(fileStream, dataSet, JsonOptions);
                }
                break;

            default:
                WriteLine("Invalid format or parameters");
                break;
        }

        // add file entry to dictionary for sorting 
        FileInfo currentFileInfo = new(filePath);
        double currentFileSizeInBytes = currentFileInfo.Length;
        FileSizeByFileName.Add(fileName, currentFileSizeInBytes);
    }

    /// <summary>Displays unique customer cities in formatted columns.</summary>
    /// <param name="customerData">Customer data source.</param>
    /// <remarks>Shows distinct cities in a grid layout with box border.</remarks>
    private static void DisplayCustomerCities(DbSet<Customer> customerData)
    {
        IQueryable<string> uniqueCities = customerData
            .Select(customer => customer.City)
            .Where(city => city != null)
            .Distinct()
            .OrderBy(city => city);


        WriteLine(new string('─', CitiesDisplayBoxWidth));
        List<string> cities = uniqueCities.ToList();

        for (int i = 0; i < cities.Count; i++)
        {
            // Format each item
            string formatted = string.Format(" {0,-" + (CitiesColumnWidth - 4) + "}",
                cities[i]);

            Write(formatted);

            // Add new line at column boundary
            if ((i + 1) % CitiesPerRow == 0 || i == cities.Count - 1) WriteLine();
        }
        WriteLine(new string('─', CitiesDisplayBoxWidth));
    }



    /// <summary>Displays customer search results in a table.</summary>
    /// <param name="searchResults">Customer query results.</param>
    /// <remarks>Shows company, address, city, country, and phone in formatted table.</remarks>
    private static void DisplaySearchResults(IQueryable<Customer> searchResults)
    {
        int customerCounter = 1;
        Table customerResultsTable = new();
        customerResultsTable.AddColumn("Item");
        customerResultsTable.AddColumn("Company Name");
        customerResultsTable.AddColumn("Address");
        customerResultsTable.AddColumn("City");
        customerResultsTable.AddColumn("Country");
        customerResultsTable.AddColumn("Phone");

        foreach (Customer customer in searchResults)
        {
            customerResultsTable.AddRow($"{customerCounter}",
                customer.CompanyName ?? "N/A",
                customer.Address ?? "N/A",
                customer.City ?? "N/A",
                customer.Country ?? "N/A",
                customer.Phone ?? "N/A");
            customerCounter++;
        }
        AnsiConsole.Write(customerResultsTable);
    }

    /// <summary>Displays serialized file sizes in ranking order.</summary>
    /// <remarks>Shows files ranked by size from smallest to largest.</remarks>
    private static void DisplayFilenamesAndSize()
    {
        Table serializedFilesTable = new();
        serializedFilesTable.AddColumn("Rank");
        serializedFilesTable.AddColumn("Size in bytes");
        serializedFilesTable.AddColumn("Filename");
        int rank = 1;

        foreach (KeyValuePair<string, double> fileEntry in
                 FileSizeByFileName.OrderBy(entry => entry.Value))
        {
            serializedFilesTable.AddRow($"{rank}", $"{fileEntry.Value}", fileEntry.Key);
            rank++;
        }

        AnsiConsole.Write(serializedFilesTable);
    }


    // Copied from the previous code submission 
    /// <summary>Cleans up temporary files and directories.</summary>
    /// <param name="directory">The directory to clean up.</param>
    //internal static void TeardownOnExit(string directory)
    internal static async Task TeardownOnExit(string directory)
    {
        try
        {
            if (Directory.Exists(directory))
            {
                Write("\nClean up temporary files? (Y for Yes / Any key for No) : ");
                if (ReadKey().Key == ConsoleKey.Y)
                {
                    Delete(directory, true);
                    WriteLine($"\nCleaned up folder: {GetFileName(directory)}");
                }
            }
        }

        catch (Exception ex)
        {
            WriteLine($"\nWarning: Could not clean up: {GetFileName(directory)} folder\n" +
                      $"   {ex.Message}");
        }

        WriteLine("\n\n");
    }
}
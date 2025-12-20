using Table = Spectre.Console.Table;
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

namespace QueryingWithLinq;

internal partial class Program
{
    private const int CitiesDisplayBoxWidth = 84;
    private const int CitiesColumnWidth = 25;
    private const int CitiesPerRow = 4;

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

    private static void Serialize<T>
        (string formatType, DbSet<T> dataSet, string outputDirectory, string fileName)
        where T : class
    {
        FileStream fileStream;
        string filePath = Combine(outputDirectory, fileName);
        switch (formatType)
        {
            case "CSV":
                CsvConfiguration csvConfiguration = new(CultureInfo.InvariantCulture)
                {
                    Encoding = new UTF8Encoding(true)
                };
                using (TextWriter writer = new StreamWriter(filePath, false, csvConfiguration.Encoding))
                using (CsvWriter csv = new(writer, csvConfiguration))
                {
                    csv.WriteRecords(dataSet);
                }

                break;

            case "XML":
                XmlSerializer serializeProductXml = new(dataSet.GetType());
                using (fileStream = File.Create(filePath))
                {
                    serializeProductXml.Serialize(fileStream, dataSet);
                }

                break;

            case "JSON":
                using (fileStream = File.Create(filePath))
                {
                    JsonShortcut.Serialize(fileStream, dataSet, JsonOptions);
                }

                break;

            default:
                break;
        }

        // add to dictionary for sorting 
        currentFileInfo = new FileInfo(filePath);
        currentFileSizeInBytes = currentFileInfo.Length;
        SerializedFilesData.Add(fileName, currentFileSizeInBytes);
    }


    private static void DisplayCustomerCities(DbSet<Customer> data)
    {
        IQueryable<string> uniqueCities = data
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
                    WriteLine($"\nCleaned up: {GetFileName(directory)}");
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


    private static void DisplaySearchResults(IQueryable<Customer> data)
    {
        int customerCounter = 1;
        Table customerList = new();
        customerList.AddColumn("Item");
        customerList.AddColumn("Company Name");
        customerList.AddColumn("Address");
        customerList.AddColumn("City");
        customerList.AddColumn("Phone");

        foreach (Customer customer in data)
        {
            customerList.AddRow($"{customerCounter}",
                customer.CompanyName,
                customer.Address,
                customer.City,
                $"{customer.Phone}");
            customerCounter++;
        }

        AnsiConsole.Write(customerList);
    }

    private static void DisplayFilenamesAndSize()
    {
        Table serializedFilesTable = new();
        serializedFilesTable.AddColumn("Rank");
        serializedFilesTable.AddColumn("Size in bytes");
        serializedFilesTable.AddColumn("Filename");
        int rank = 1;

        foreach (KeyValuePair<string, double> file in
                 SerializedFilesData.OrderBy(file => file.Value))
        {
            serializedFilesTable.AddRow($"{rank}", $"{file.Value}", file.Key);
            rank++;
        }

        AnsiConsole.Write(serializedFilesTable);
    }
}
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
        (string type, DbSet<T> data, string path, string file) where T : class
    {
        FileStream fileStream;
        string filePath = Combine(path, file);
        switch (type)
        {
            case "CSV":
                CsvConfiguration config = new(CultureInfo.InvariantCulture)
                {
                    Encoding = new UTF8Encoding(true)
                };
                using (TextWriter writer = new StreamWriter(filePath, false, config.Encoding))
                using (CsvWriter csv = new(writer, config))
                {
                    csv.WriteRecords(data);
                }

                break;

            case "XML":
                XmlSerializer serializeProductXml = new(data.GetType());
                using (fileStream = File.Create(filePath))
                {
                    serializeProductXml.Serialize(fileStream, data);
                }

                break;

            case "JSON":
                using (fileStream = File.Create(filePath))
                {
                    JsonShortcut.Serialize(fileStream, data, JsonOptions);
                    // No need for Flush() when using 'using'
                }

                break;

            default:
                break;
        }

        // add to dictionary for sorting 
        FileInfo = new FileInfo(filePath);
        FileSizeInBytes = FileInfo.Length;
        SerializedFilesData.Add(file, FileSizeInBytes);
    }


    private static void DisplayCities(DbSet<Customer> data)
    {
        IQueryable<string> uniqueCities = data
            .Select(customer => customer.City)
            .Where(city => city != null)
            .Distinct()
            .OrderBy(city => city);

        int boxWidth = 84;
        int columnWidth = 25;
        int itemsPerRow = 4;
        WriteLine(new string('─', boxWidth));
        List<string> cities = uniqueCities.ToList();

        for (int i = 0; i < cities.Count; i++)
        {
            // Format each item
            string formatted = string.Format(" {0,-" + (columnWidth - 4) + "}",
                cities[i]);

            Write(formatted);

            // Add new line at column boundary
            if ((i + 1) % itemsPerRow == 0 || i == cities.Count - 1) WriteLine();
        }

        WriteLine(new string('─', boxWidth));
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


    private static void DisplayTable2(IQueryable<Customer> data)
    {
        int counter = 1;
        Table customerList = new();
        customerList.AddColumn("Item");
        customerList.AddColumn("Company Name");
        customerList.AddColumn("Address");
        customerList.AddColumn("City");
        customerList.AddColumn("Phone");

        foreach (Customer customer in data)
        {
            customerList.AddRow($"{counter}",
                customer.CompanyName,
                customer.Address,
                customer.City,
                $"{customer.Phone}");
            counter++;
        }

        AnsiConsole.Write(customerList);
    }

    private static void DisplayTable1()
    {
        Table table = new();
        table.AddColumn("Rank");
        table.AddColumn("Size in bytes");
        table.AddColumn("Filename");
        int counter = 1;

        foreach (KeyValuePair<string, double> file in
                 SerializedFilesData.OrderBy(file => file.Value))
        {
            table.AddRow($"{counter}", $"{file.Value}", file.Key);
            counter++;
        }

        AnsiConsole.Write(table);
    }
}
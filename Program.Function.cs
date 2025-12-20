using Table = Spectre.Console.Table;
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
                fileStream = File.Create(filePath);
                serializeProductXml.Serialize(fileStream, data);
                fileStream.Flush();
                break;

            case "JSON":
                fileStream = File.Create(filePath);
                JsonShortcut.Serialize(fileStream, data, JsonOptions);
                fileStream.Flush();
                break;

            default:
                break;
        }


        FileInfo = new FileInfo(filePath);
        FileSizeInBytes = FileInfo.Length;
        SerializedFilesData.Add(file, FileSizeInBytes);
    }


    private static void FilterAndSort()
    {
        //SectionTitle("Filter and sort");
        using NorthwindDb db = new();
        DbSet<Product> allProducts = db.Products;
        //IQueryable<Product> filteredProducts =
        //    allProducts.Where(product => product.UnitPrice < 10);
        //IOrderedQueryable<Product> sortedAndFilteredProducts =
        //    filteredProducts.OrderByDescending(product => product.UnitPrice);


        IQueryable<Product> sortedAndFilteredProducts = allProducts
            .Where(product => product.UnitPrice < 10)
            .OrderByDescending(product => product.UnitPrice);


        WriteLine("Products that cost less than $10:");
        WriteLine(sortedAndFilteredProducts.ToQueryString());
        foreach (Product p in sortedAndFilteredProducts)
            WriteLine("{0}: {1} costs {2:$#,##0.00}",
                p.ProductId,
                p.ProductName,
                p.UnitPrice);

        WriteLine();
    }


    private static void DisplayAllCities(DbSet<Customer> data)
    {
        IQueryable<string> uniqueCities = data
            .Select(customer => customer.City)
            .Where(city => city != null)  // Filter out nulls
            .Distinct()
            .OrderBy(city => city);

        WriteLine(uniqueCities.ToQueryString());
        WriteLine(new string('=', 110) );
        int columnWidth = 25;
        int itemsPerRow = 5;

        List<string> cities = uniqueCities.ToList();

        for (int i = 0; i < cities.Count; i++)
        {
            // Format each item
            string formatted = string.Format(" {0,-" + (columnWidth - 4) + "}",
                 cities[i]);

            Console.Write(formatted);

            // Add new line at column boundary
            if ((i + 1) % itemsPerRow == 0 || i == cities.Count - 1)
            {
                Console.WriteLine();
            }
        }
        WriteLine(new string('=', 110) );
    }
}
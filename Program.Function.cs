using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;
using CsvHelper;
using CsvHelper.Configuration;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Unicode;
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

    private static void SerializeToJson<T>(DbSet<T> data, string path, string file) where T : class
    {
        WriteLine("Data serialization to JSON");
        using Stream fileStream = File.Create(path);
        JsonShortcut.Serialize(fileStream, data, JsonOptions);
        fileStream.Flush();
        FileInfo = new FileInfo(path);
        double FileSizeInBytes = FileInfo.Length;
        SerializedFilesData.Add(file, FileSizeInBytes);
    }

    private static void SerializeToXml<T>(DbSet<T> data, string path, string file) where T : class
    {
        WriteLine("Data serialization to XML");
        XmlSerializer serializeProductXml = new(data.GetType());
        using FileStream fileStream = File.Create(path);
        serializeProductXml.Serialize(fileStream, data);
        fileStream.Flush();
        FileInfo = new FileInfo(path);
        FileSizeInBytes = FileInfo.Length;
        SerializedFilesData.Add(file, FileSizeInBytes);
    }


    private static void Serialize<T>
        (string type, DbSet<T> data, string path, string file) where T : class
    {
        FileStream fileStream; 
        WriteLine($"Data serialization to {type.ToUpper()}");
        switch (type)
        {
            case "CSV":
                CsvConfiguration config = new(CultureInfo.InvariantCulture)
                {
                    Encoding = new UTF8Encoding(true)
                };
                using (TextWriter writer = new StreamWriter(path, false, config.Encoding))
                using (CsvWriter csv = new(writer, config))
                {
                    csv.WriteRecords(data);
                }

                break;

            case "XML":
                XmlSerializer serializeProductXml = new(data.GetType());
                fileStream = File.Create(path);
                serializeProductXml.Serialize(fileStream, data);
                fileStream.Flush();
                break;

            case "JSON":
                fileStream = File.Create(path);
                JsonShortcut.Serialize(fileStream, data, JsonOptions);
                fileStream.Flush();
                break;

            default:
                WriteLine(" \"Serialization format must be specified. \" +\r" +
                          "\n\"Use 'JSON', 'XML', or 'CSV'.\", ");
                break;
        }


        FileInfo = new FileInfo(path);
        FileSizeInBytes = FileInfo.Length;
        SerializedFilesData.Add(file, FileSizeInBytes);
    }

    //private static void serializeProductsJson()
    //{
    //    CreateDirectory(OutputPath);
    //    string fullPathJsonFile = Combine(OutputPath, JsonFileNameProducts);
    //    string fullPathXmlFile = Combine(OutputPath, XmlFileNameProducts);
    //    string fullPathCsvFile = Combine(OutputPath, CsvFileNameProducts);


    //    using NorthwindDb db = new();
    //    DbSet<Product> allProducts = db.Products;
    //    //var productsList = allProducts.ToList();
    //    WriteLine("json serialization ");
    //    using Stream fileStream = File.Create(fullPathJsonFile);

    //    JsonShortcut.Serialize(fileStream, allProducts, JsonOptions);
    //    WriteLine(fullPathJsonFile);
    //    WriteLine(fullPathJsonFile.Length);

    //    FileInfo fileInfo = new(fullPathJsonFile);
    //    double fileSizeInBytes = fileInfo.Length;
    //    WriteLine($"File size: {fileSizeInBytes} bytes");
    //    WriteLine($"File size: {fileSizeInBytes < 50000} bytes");


    //    serializedFiles.Add(JsonFileNameProducts, fileSizeInBytes);


    //    // xml 
    //    WriteLine($"xml serialization {allProducts.GetType()}");
    //    XmlSerializer serializeProductXml = new(allProducts.GetType());
    //    using FileStream stream = File.Create(fullPathXmlFile);
    //    serializeProductXml.Serialize(stream, allProducts);

    //    fileInfo = new FileInfo(fullPathXmlFile);
    //    fileSizeInBytes = fileInfo.Length;
    //    serializedFiles.Add(XmlFileNameProducts, fileSizeInBytes);


    //    // csv using an additional package 
    //    CsvConfiguration config = new(CultureInfo.InvariantCulture)
    //    {
    //        Encoding = new UTF8Encoding(true) // true = include BOM
    //    };
    //    using (TextWriter writer = new StreamWriter(fullPathCsvFile, false, config.Encoding))
    //        //using (CsvWriter csv = new CsvWriter(writer, config))
    //    using (CsvWriter csv = new(writer, config))
    //    {
    //        csv.WriteRecords(allProducts);
    //    }

    //    fileInfo = new FileInfo(fullPathCsvFile);
    //    fileSizeInBytes = fileInfo.Length;
    //    serializedFiles.Add(CsvFileNameProducts, fileSizeInBytes);

    //    foreach (KeyValuePair<string, double> file in serializedFiles.OrderBy(file => file.Value))
    //        WriteLine(file);
    //}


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
}
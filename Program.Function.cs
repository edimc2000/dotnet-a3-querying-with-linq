//using LinqWithEFCore; 

using Microsoft.EntityFrameworkCore; // To use DbSet<T>.
using System;
using System.Globalization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;
using ProtoBuf;
using JsonShortcut = System.Text.Json.JsonSerializer;
using CsvHelper;
using CsvHelper.Configuration;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Unicode;



namespace QueryingWithLinq;

internal partial class Program

{
    // file names for the serialized data 
    private const string XmlFileNameProducts = "serializedProducts.xml";
    private const string JsonFileNameProducts = "serializedProducts.json";
    private const string CsvFileNameProducts = "serializedProducts.csv";
    
    
    
    private const string OutputFolderName = "Output";
    private static readonly string OutputPath = Path.Combine(CurrentDirectory, OutputFolderName);
    
    private static Dictionary<string, double> serializedFiles = new();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        IncludeFields = true,
        PropertyNameCaseInsensitive = false,
        WriteIndented = true,
        IgnoreReadOnlyProperties = true, 

        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Allows more characters
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        
    };
    


    private static void serializeProductsJson()
    {
        //string dir = Combine(CurrentDirectory, OutputDirectory);
        CreateDirectory(OutputPath);
        string fullPathJsonFile = Combine(OutputPath, JsonFileNameProducts); //file

        string fullPathXmlFile = Combine(OutputPath, XmlFileNameProducts); //file
        string fullPathCsvlFile = Combine(OutputPath, CsvFileNameProducts); //file
        

        using NorthwindDb db = new();
        DbSet<Product> allProducts = db.Products;
        var productsList = allProducts.ToList();
        WriteLine("json serialization ");
        using Stream fileStream = File.Create(fullPathJsonFile);

        JsonShortcut.Serialize(fileStream, allProducts, JsonOptions);
        WriteLine(fullPathJsonFile);
        WriteLine(fullPathJsonFile.Length);

        FileInfo fileInfo = new(fullPathJsonFile);
        double fileSizeInBytes = fileInfo.Length;
        WriteLine($"File size: {fileSizeInBytes} bytes");
        WriteLine($"File size: {fileSizeInBytes < 50000} bytes");


        serializedFiles.Add(JsonFileNameProducts, fileSizeInBytes);



        // xml 
        WriteLine($"xml serialization {allProducts.GetType()}");
        XmlSerializer serializeProductXml = new(allProducts.GetType());
        using FileStream stream = File.Create(fullPathXmlFile);
        serializeProductXml.Serialize(stream, allProducts);

        fileInfo = new FileInfo(fullPathXmlFile);
        fileSizeInBytes = fileInfo.Length;
        serializedFiles.Add(XmlFileNameProducts, fileSizeInBytes);


        // csv using an additional package 
        CsvConfiguration config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Encoding = new UTF8Encoding(true) // true = include BOM
        };
        using (TextWriter writer = new StreamWriter(fullPathCsvlFile, false, config.Encoding))
        //using (CsvWriter csv = new CsvWriter(writer, config))
        using (CsvWriter csv = new CsvWriter(writer, config))
        {
            csv.WriteRecords(allProducts);
        }
        fileInfo = new FileInfo(fullPathCsvlFile);
        fileSizeInBytes = fileInfo.Length;
        serializedFiles.Add(CsvFileNameProducts, fileSizeInBytes);

        foreach (KeyValuePair<string, double> file in serializedFiles.OrderBy(file => file.Value))
            WriteLine(file);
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

}
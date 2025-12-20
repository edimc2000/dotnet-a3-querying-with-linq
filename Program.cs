using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Spectre.Console;

//using LinqWithEFCore;
using System.Linq;
using System.Text;
using System.Text.Json;
using Table = Spectre.Console.Table;


namespace QueryingWithLinq;

internal partial class Program
{
    // file names for the serialized data 
    private const string XmlFileNameProducts = "Products.xml";
    private const string JsonFileNameProducts = "Products.json";
    private const string CsvFileNameProducts = "Products.csv";

    private const string XmlFileNameCategories = "Categories.xml";
    private const string JsonFileNameCategories = "Categories.json";
    private const string CsvFileNameCategories = "Categories.csv";

    // output path
    private const string OutputFolderName = "Output";
    private static readonly string OutputPath = Combine(CurrentDirectory, OutputFolderName);

    private static Dictionary<string, double> SerializedFilesData = new();
    private static FileInfo FileInfo;
    private static double FileSizeInBytes;

    private static void Main(string[] args)
    {
        CreateDirectory(OutputPath);
        string fullPathJsonFileProducts = Combine(OutputPath, JsonFileNameProducts);
        string fullPathXmlFileProducts = Combine(OutputPath, XmlFileNameProducts);
        string fullPathCsvFileProducts = Combine(OutputPath, CsvFileNameProducts);

        string fullPathJsonFileCategories = Combine(OutputPath, JsonFileNameCategories);
        string fullPathXmlFileCategories = Combine(OutputPath, XmlFileNameCategories);
        string fullPathCsvFileCategories = Combine(OutputPath, CsvFileNameCategories);


        using NorthwindDb db = new();
        DbSet<Product> allProducts = db.Products;
        DbSet<Category> allCategories = db.Categories;

        Serialize("JSON", allProducts, fullPathJsonFileProducts, JsonFileNameProducts);
        Serialize("JSON", allCategories, fullPathJsonFileCategories, JsonFileNameCategories);

        Serialize("XML", allProducts, fullPathXmlFileProducts, XmlFileNameProducts);
        Serialize("XML", allCategories, fullPathXmlFileCategories, XmlFileNameCategories);

        Serialize("CSV", allProducts, fullPathCsvFileProducts, CsvFileNameProducts);
        Serialize("CSV", allCategories, fullPathCsvFileCategories, CsvFileNameCategories);

        Table table = new();
        // Add two columns with markup for colors.
        table.AddColumn("[yellow]Rank[/]");
        table.AddColumn("[yellow]Size in bytes[/]");
        table.AddColumn("[yellow]Filename[/]");
        
        int counter =  1;

        foreach (KeyValuePair<string, double> file in
                 SerializedFilesData.OrderBy(file => file.Value))
        {
            table.AddRow($"{counter}", $"{file.Value}",file.Key);
            counter++;
        }


        AnsiConsole.Write(table);
    }
}
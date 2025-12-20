using Microsoft.EntityFrameworkCore;
using Spectre.Console;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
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
    private static FileInfo currentFileInfo;
    private static double currentFileSizeInBytes;

    private static async Task Main(string[] args)
    {
        Clear();
        using NorthwindDb db = new();
        DbSet<Product> allProducts = db.Products;
        DbSet<Category> allCategories = db.Categories;
        DbSet<Customer> allCustomers = db.Customers;


        if (args.Length > 0 && args[0].Equals("1"))
        {
            Formatting.DisplayTitle("Serialization", "all", 40);
            CreateDirectory(OutputPath);

            Serialize("JSON", allProducts, OutputPath, JsonFileNameProducts);
            Serialize("JSON", allCategories, OutputPath, JsonFileNameCategories);

            Serialize("XML", allProducts, OutputPath, XmlFileNameProducts);
            Serialize("XML", allCategories, OutputPath, XmlFileNameCategories);

            Serialize("CSV", allProducts, OutputPath, CsvFileNameProducts);
            Serialize("CSV", allCategories, OutputPath, CsvFileNameCategories);

            DisplayFilenamesAndSize();
            TeardownOnExit(OutputPath);
        }

        else if (args.Length > 0 && args[0].Equals("2"))
        {
            Formatting.DisplayTitle("Customer Search By City", "all", 80);

            DisplayCustomerCities(allCustomers);
            WriteLine();
            Write("Input the name of the city\t: ");
            string inputCity = ReadLine().Trim().ToUpper();
            WriteLine("\n\n");
            IQueryable<Customer> queryCustomerByCity = allCustomers
                .Where(customer =>  customer.City.ToUpper().StartsWith(inputCity))
                .OrderBy(customer => customer.City);

            switch (queryCustomerByCity.Count())
            {
                case int n when n > 1:
                    WriteLine(
                        $"There are {queryCustomerByCity.Count()} customers in '{inputCity}'.");
                    DisplaySearchResults(queryCustomerByCity);
                    break;
                case 1:
                    WriteLine(
                        $"There is {queryCustomerByCity.Count()} customer in '{inputCity}'.");
                    DisplaySearchResults(queryCustomerByCity);
                    break;
                default:
                    WriteLine(
                        $"There are no customers in '{(inputCity.Length == 0 ? "<empty>" : inputCity)}'.");
                    break;
            }
            WriteLine("\n\n");
        }
        else
        {
            WriteLine("\nError: Invalid or missing required argument.");
            WriteLine("Usage:");
            WriteLine("     dotnet run 1   <for the answer to Q1>");
            WriteLine("     dotnet run 2   <for the answer to>\n\n");
        }
    }
}
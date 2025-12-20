using Microsoft.EntityFrameworkCore;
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

    private static Dictionary<string, double> FileSizeByFileName = new();

    private const int CitiesDisplayBoxWidth = 84;
    private const int CitiesColumnWidth = 25;
    private const int CitiesPerRow = 4;
    private static void  Main(string[] args)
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

            SerializeToFile("JSON", allProducts, OutputPath, JsonFileNameProducts);
            SerializeToFile("JSON", allCategories, OutputPath, JsonFileNameCategories);

            SerializeToFile("XML", allProducts, OutputPath, XmlFileNameProducts);
            SerializeToFile("XML", allCategories, OutputPath, XmlFileNameCategories);

            SerializeToFile("CSV", allProducts, OutputPath, CsvFileNameProducts);
            SerializeToFile("CSV", allCategories, OutputPath, CsvFileNameCategories);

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
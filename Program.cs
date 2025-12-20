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

    // a dictionary for sorting file size
    private static Dictionary<string, double> FileSizeByFileName = new();

    // program specific formatting variables 
    private const int CitiesDisplayBoxWidth = 84;
    private const int CitiesColumnWidth = 25;
    private const int CitiesPerRow = 4;


    /// <summary>Main entry point for the application.</summary>
    /// <param name="args">Command line arguments.</param>
    /// <remarks>
    /// Argument 1: Serialize database data to multiple formats.
    /// Argument 2: Search customers by city prefix.
    /// </remarks>
    private static void Main(string[] args)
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
            Write("\nInput the name of the city or * for all\t: ");
            
            string rawInput = ReadLine()?.Trim() ?? string.Empty;
            string cityInput = rawInput.ToUpper();
            string displayCity; // For display purposes
            string searchCity;

            // handle empty input to avoid showing all the records in the database
            // wildcard search '*' to show all customers with cities
            if (string.IsNullOrEmpty(cityInput))
            {
                WriteLine("\nError: City name cannot be empty. Use * to show all cities.\n\n");
                return;
            }
            else if (cityInput == "*")
            {
                displayCity = "all cities";
                searchCity = string.Empty; 
            }
            else
            {
                displayCity = cityInput;
                searchCity = cityInput;
            }
            
            IQueryable<Customer> queryCustomerByCity = allCustomers
                .Where(customer =>
                    searchCity == string.Empty || // Show all if search is empty
                    (customer.City != null && customer.City.ToUpper().StartsWith(searchCity)))
                .OrderBy(customer => customer.City);

            WriteLine(
                $"You are searching for customers from cities starting with '{displayCity}'...\n\n");
            switch (queryCustomerByCity.Count())
            {
                case int n when n > 1:
                    WriteLine(
                        $"There are {queryCustomerByCity.Count()} customers in cities starting with '{displayCity}'.");
                    DisplaySearchResults(queryCustomerByCity);
                    break;
                case 1:
                    WriteLine(
                        $"There is {queryCustomerByCity.Count()} customer in a city starting with '{displayCity}'.");
                    DisplaySearchResults(queryCustomerByCity);
                    break;
                default:
                    WriteLine(
                        $"There are no customers in '{(cityInput.Length == 0 ? "<empty>" : displayCity)}'.");
                    break;
            }
            WriteLine("\n\n");
        }
        else
        {
            WriteLine("\nError: Invalid or missing required argument.");
            WriteLine("Usage:");
            WriteLine("     dotnet run 1   <for the answer to Q1>");
            WriteLine("     dotnet run 2   <for the answer to Q2>\n\n");
        }
    }
}
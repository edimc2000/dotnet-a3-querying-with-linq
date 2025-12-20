using Microsoft.EntityFrameworkCore;
using Spectre.Console;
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
        Clear();
        using NorthwindDb db = new();
        DbSet<Product> allProducts = db.Products;
        DbSet<Category> allCategories = db.Categories;
        DbSet<Customer> allCustomers = db.Customers;


        if (args.Length > 0 && args[0].Equals("1"))
        {
            Formatting.DisplayTitle("Serialization", "all", 40);
            WriteLine(args.Length);
            CreateDirectory(OutputPath);
            
            Serialize("JSON", allProducts, OutputPath, JsonFileNameProducts);
            Serialize("JSON", allCategories, OutputPath, JsonFileNameCategories);

            Serialize("XML", allProducts, OutputPath, XmlFileNameProducts);
            Serialize("XML", allCategories, OutputPath, XmlFileNameCategories);

            Serialize("CSV", allProducts, OutputPath, CsvFileNameProducts);
            Serialize("CSV", allCategories, OutputPath, CsvFileNameCategories);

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
            TeardownOnExit(OutputPath);
        }

        else if (args.Length > 0 && args[0].Equals("2"))
        {
           
            Formatting.DisplayTitle("Customer Search By City", "all",80);

            //      
            //using NorthwindDb db = new();

            DisplayAllCities(allCustomers);

            string inputCity = ReadLine();

            IQueryable<Customer> sortedAndFilteredProducts = allCustomers
                .Where(customer => customer.City.Equals(inputCity));

            //WriteLine(sortedAndFilteredProducts.ToQueryString());


            WriteLine($"There are {sortedAndFilteredProducts.Count()} in {inputCity}:");

            int itemCounter = 1; 

            Table customerList = new();
            customerList.AddColumn("Item");
            customerList.AddColumn("Company Name");
            customerList.AddColumn("Address");
            customerList.AddColumn("Phone");

            foreach (Customer customer in sortedAndFilteredProducts)
            {
                customerList.AddRow($"{itemCounter}", customer.CompanyName, customer.Address, $"{customer.Phone}");
                itemCounter++;
            }


            AnsiConsole.Write(customerList);


        }
        else
        {
            WriteLine("invalid arguments");
        }




    }
}
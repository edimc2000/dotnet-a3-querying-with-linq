﻿﻿_This README.md file was created with assistance from AI - DeepSeek. 
The remaining code was developed without AI support, except where explicitly 
indicated in the code comments._

# Querying with LINQ — Console App

A .NET console application for serializing database data and querying customer information from the Northwind database.

# Files and Folders
```
│   .gitignore
│   Program.cs
│   Program.Function.cs
│   readme.md
│   QueryingWithLinq.csproj
│   QueryingWithLinq.slnx
└───support
│      AnsiColorCodes.cs
│      Formatting.cs
└───screenshots
└───database
│      Northwind.db
└───EntityModels
       NorthwindDb.cs
       Product.cs
       Customer.cs
       Category.cs
```


# Files in this repository 


**_Files are located at the project root:_**
* **QueryingWithLinq.csproj**
  * Project file for the console application (targets .NET 10).

* **QueryingWithLinq.slnx**
  * Solution file for opening the project in Visual Studio.

* **.gitignore**
  * Repository ignore rules.

* **Program.cs** 
  * Console program entry point. Presents options to create, serialize, and deserialize shapes.
 
* **Program.Function.cs** 
  * Contains all the support methods for the main program.

* **readme.md**
  * This documentation file.

* **screenshots/**
  * Folder for screen captures and sample runs.

* **database/**
  * Folder containing the database file.

* **EntityModels/**
  * Folder containing the data model for the database.

* **support/**
  * Helper and domain source files.


## Requirements

- .NET SDK: Version 10.0.100
- Some external libraries for csv and spectre console display 
- ANSI-capable terminal (optional, for colors)

## Build and Run (powershell)

> Restore dependencies 
```
dotnet restore
```

> Build
```
dotnet build
```

> Run
```
dotnet run 1 // this the code answering requirement 1
dotnet run 2 // this the code answering requirement 2
```

## Usage

Some session screenshots 

```
dotnet run 1
```
![Serialization](screenshots/switch_1.png)

```
dotnet run 2
```

![Database Query](screenshots/switch_2.png)

## Contact

If you have questions or need further changes, reply here or refer to the course materials.
# Point-of-Sales (POS) System

A C# console-based Point-of-Sales and inventory management project developed from **Group 7 – A54 / IT111L**. The project demonstrates the basic use of the four pillars of Object-Oriented Programming (OOP): **Abstraction, Inheritance, Polymorphism, and Encapsulation**.

The application includes user-related operations and basic product management. It uses local text files to store and retrieve application data.

## Project Objectives

- Apply the four fundamental principles of Object-Oriented Programming in C#.
- Practice organizing application features into classes and methods.
- Implement basic user and product management operations.
- Read from and write to text files for simple local data storage.
- Use input validation to reduce invalid user entries.

## Features

The following features are indicated by the supplied `Program.cs` and class files:

| Feature | Description | Related file(s) |
|---|---|---|
| User login | Calls the login menu when the application starts. | `LoginUser.cs`, `Program.cs` |
| Add user | Collects user details and appends them to `LogIn.txt`. | `AddUser.cs` |
| Delete user | Calls the user-deletion operation from the main menu. | `DeleteUser.cs`, `Program.cs` |
| Add product | Collects product information and writes a record to `Product.txt`. | `AddProduct.cs`, `Program.cs` |
| View products | Reads product records from `Product.txt` and displays them in the console. | `ViewProduct.cs` |
| Modify product | Finds a product by code and updates its record in `Product.txt`. | `ModifyProduct.cs` |
| Input validation | Validates product codes, quantities, prices, and text input. | `Validation.cs` |
| Purchase input | Contains a method for collecting and validating three product entries. | `PurchaseProduct.cs` |

## The Four Pillars of OOP

### 1. Abstraction

Abstraction is demonstrated through abstract classes that define methods for derived classes to implement.

| Abstract class | Abstract method(s) | Derived implementation |
|---|---|---|
| `Add` | `ToTextFile(...)` | `AddProduct` |
| `Data` | `Product()` | `ViewProduct` |
| `AbstractValue` | `InputInt(...)`, `Price_Input(...)`, `InputString(...)` | `Validation` |

For example, `Add` declares the `ToTextFile()` method without defining how product data is written. The `AddProduct` class provides that implementation.

### 2. Inheritance

Inheritance allows a class to use and extend the contract defined by another class. The project uses these relationships:

```csharp
class AddProduct : Add
class ViewProduct : Data
class Validation : AbstractValue
```

`AddProduct`, `ViewProduct`, and `Validation` inherit from their respective abstract base classes and provide implementations for the inherited abstract methods.

### 3. Polymorphism

Polymorphism is demonstrated through method overriding. The derived classes implement abstract methods using the `override` keyword:

- `AddProduct` overrides `ToTextFile()`.
- `ViewProduct` overrides `Product()`.
- `Validation` overrides `InputInt()`, `Price_Input()`, and `InputString()`.

This allows derived classes to provide behavior specific to their responsibilities while following the method contracts declared by their abstract base classes.

### 4. Encapsulation

Encapsulation is shown in `Validation.cs` through the private field and property:

```csharp
private int inputInt;
public string inputString { get; set; }
```

The `inputInt` field can only be accessed directly within the `Validation` class. The `inputString` property uses `get` and `set` accessors to control how its value is read and assigned.

The class also contains `public bool checkValue`, which is publicly accessible. Therefore, the example demonstrates basic encapsulation, although not every field in the class is restricted.

### Source file responsibilities

| File | Responsibility |
|---|---|
| `Program.cs` | Creates the application classes, starts the login flow, displays the main menu, and directs menu selections to the corresponding operations. |
| `AddUser.cs` | Collects user details, validates basic name and contact-number input, and appends the details to `LogIn.txt`. |
| `AddProduct.cs` | Implements `Add.ToTextFile()` and writes product details to `Product.txt`. The abstract `Add` class is declared in this file. |
| `ViewProduct.cs` | Implements `Data.Product()` to read and display product records. The abstract `Data` class is declared in this file. |
| `ModifyProduct.cs` | Searches for a product code and rewrites the matching product record with updated details. |
| `PurchaseProduct.cs` | Contains product-entry validation and a method that requests three product entries. |
| `Validation.cs` | Implements the abstract input-validation methods declared by `AbstractValue`. The abstract `AbstractValue` class is declared in this file. |
| `LoginUser.cs` | Referenced by `Program.cs` to start the login flow. |
| `DeleteUser.cs` | Referenced by `Program.cs` for the delete-user menu option. |
| `App.config` | Application configuration file. |

## Data Files

The application uses text files in its runtime working directory. The supplied project path for these files is:

```text
Point-of-Sales-POS-System/Group7_A54_IT111L/bin/Debug/
```

The code uses relative file names such as `Product.txt` and `LogIn.txt`, so the actual location used at runtime depends on the application's working directory.

| File | Purpose / format |
|---|---|
| `LogIn.txt` | User login records. In the supplied `AddUser.cs`, each record is written as `Username|Password|FirstName|LastName|Email|ContactNumber|`. |
| `Menu.txt` | Contains the text displayed as the console application's main menu. `Program.cs` reads and prints this file. |
| `Product.txt` | Stores product records using five fields: `ProductCode|ProductName|Description|Price|Quantity|`. |
| `User.txt` | Listed as a project data file, but its usage and record format are not established by the supplied source code. |

### Product record example

The `AddProduct` and `ViewProduct` classes expect **five values** in each product record. For example:

```text
23432|Sample Product|A rich, soft Italian dairy product|1049|47|
```

The four-value example supplied with the project description does not include a separate product-name field; the example above follows the five-field structure used by the source code.


## Technologies Used

- **Language:** C#
- **Application type:** Console application
- **Development environment shown:** Microsoft Visual Studio
- **Data storage:** Local text files (`.txt`)
- **Additional .NET namespace used:** `System.Windows.Forms` for message-box notifications

## Getting Started

### Requirements

- Windows
- Microsoft Visual Studio or another compatible C# development environment
- The .NET Framework or .NET runtime version targeted by the project configuration

> The exact target framework was not included in the supplied code, so use the target specified in the project's `.csproj` file.

### Run using Visual Studio

1. Clone or download this repository.
2. Open the solution file in Visual Studio.
3. Confirm that the project targets a compatible .NET version and that all required source files are included.
4. Make sure `Menu.txt` is available in the application's runtime working directory.
5. Ensure `Product.txt` exists before using the add-product or view-product functions. Add the required file with valid five-field records, or create an empty file if starting with no products.
6. Build the project.
7. Run the application.

The application starts by calling `LoginUser.ShowMenu()`. After the login flow, `Program.cs` displays the main menu and processes the selected operation.

## Main Menu

The supplied `Program.cs` handles these selections:

| Selection | Operation |
|---:|---|
| 1 | Add a user |
| 2 | Delete a user |
| 3 | Add a product |
| 4 | View products |
| 5 | Modify a product |
| 6 | Exit the application |

## Project Scope

This is an educational project intended to demonstrate introductory OOP concepts and basic file-based user and product operations. It is not presented as a production-ready point-of-sale platform. Before using it with real users or business data, authentication, credential storage, data validation, error handling, and file management would need further security and reliability improvements.

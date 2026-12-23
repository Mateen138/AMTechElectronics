# AM Tech & Electronics

## E-Commerce Web Application

AM Tech & Electronics is an online electronics shopping website developed using ASP.NET Core MVC and SQL Server. It allows customers to browse electronic products, manage shopping carts, place orders and submit product reviews. Administrators can manage products, categories, orders and reviews.

## Technologies Used

- HTML5
- CSS3
- JavaScript
- Bootstrap
- C#
- ASP.NET Core MVC (.NET 10)
- Microsoft SQL Server Express
- Entity Framework Core
- ASP.NET Core Identity
- Git and GitHub
- GitHub Actions

## Main Features

### Customer Features
- Customer registration and login
- Customer profile management
- Delivery address management
- Browse and search products
- Filter and sort products
- Shopping cart management
- Cash on Delivery checkout
- Order history and order details
- Product ratings and reviews

### Admin Features
- Admin dashboard
- Product management (Add, Edit and Delete)
- Category management
- Order management
- Order status updates
- Customer review management
- Dashboard statistics and reports

## Database

The application uses Microsoft SQL Server with Entity Framework Core Code First migrations.

Main application tables include:

- Categories
- Products
- Reviews
- CustomerProfiles
- Carts
- CartItems
- Orders
- OrderItems
- Addresses

ASP.NET Core Identity provides the user and role management tables.

## Installation and Setup

1. Install the .NET 10 SDK.
2. Install Microsoft SQL Server Express.
3. Open the project folder in Visual Studio Code.
4. Update the database connection string in `appsettings.json` if required.
5. Open the terminal in the project folder.
6. Run the following command:

```powershell
dotnet restore
```

7. Apply database migrations:

```powershell
dotnet ef database update
```

8. Run the application:

```powershell
dotnet run
```

9. Open the local website using the URL displayed in the terminal.

## Version Control and CI

The project source code is maintained using Git and GitHub. GitHub Actions is configured to build the project automatically when changes are pushed to the repository.

GitHub Repository:

https://github.com/Mateen138/AMTechElectronics

## Project Documentation

Additional project documents are available in the `Documentation` folder:

- ER Diagram
- Project Report
- Testing Report
- Website Screenshots

## Conclusion

AM Tech & Electronics demonstrates the development of an e-commerce web application using ASP.NET Core MVC, SQL Server, Entity Framework Core and GitHub Actions.
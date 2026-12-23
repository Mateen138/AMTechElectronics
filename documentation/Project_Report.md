# AM Tech & Electronics
## E-Commerce Web Application Project Report

### 1. Introduction
AM Tech & Electronics is an e-commerce web application developed to sell electronic products online. Customers can browse products, search for items, add products to their shopping cart, place orders and manage their profiles.

### 2. Project Objectives
- Develop an online electronics shopping website.
- Provide secure user registration and login.
- Allow administrators to manage products and categories.
- Enable customers to place and track orders.
- Manage product stock and inventory.
- Provide product reviews and ratings.

### 3. Technologies Used
- Frontend: HTML5, CSS3, JavaScript and Bootstrap.
- Backend: C# and ASP.NET Core MVC.
- Database: Microsoft SQL Server.
- ORM: Entity Framework Core (Code First).
- Authentication: ASP.NET Core Identity.
- Version Control: Git and GitHub.
- Continuous Integration: GitHub Actions.

### 4. Main System Modules

**User Authentication:** Registration, login, logout and Admin/Customer roles.

**Product Management:** Add, edit, delete and view electronic products, including images and stock quantities.

**Category Management:** Manage product categories.

**Shopping Cart:** Add products, update quantities and remove items.

**Order Management:** Place orders using Cash on Delivery and view order history.

**Customer Profile:** Manage personal information and delivery addresses.

**Reviews and Ratings:** Customers can submit product ratings and comments.

**Admin Dashboard:** View statistics and manage products, categories, orders and reviews.

### 5. Database Design
The application uses SQL Server with Entity Framework Core Code First migrations. The database includes nine application tables and seven ASP.NET Identity tables. The Entity Relationship Diagram is provided separately in the Documentation folder.

### 6. Security
ASP.NET Core Identity is used for user authentication and password hashing. Role-based authorization separates administrative and customer functionality.

### 7. Version Control and CI
Git and GitHub are used to maintain project source code. GitHub Actions is configured to build the application automatically when changes are pushed to the repository.

### 8. Conclusion
AM Tech & Electronics provides an online platform for purchasing electronic products. It includes product management, customer accounts, shopping cart, order processing, inventory management and product reviews. The project demonstrates the practical use of ASP.NET Core MVC, SQL Server, Entity Framework Core and GitHub Actions.
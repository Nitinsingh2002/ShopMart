# ShopSmart

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![Angular](https://img.shields.io/badge/Angular-%23DD0031.svg?&logo=angular&logoColor=white)](https://angular.io/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-6DA55F?style=for-the-badge&logo=asp.net&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/en-us/sql-server/)

ShopSmart is a modern, full-stack e-commerce web application designed for a seamless and secure shopping experience. It features robust authentication, role-based access control (RBAC), and intuitive address management for users.

## Tech Stack

| Layer              | Technology                  |
|--------------------|-----------------------------|
| **Frontend**       | Angular                     |
| **Backend**        | ASP.NET Core Web API        |
| **Database**       | SQL Server                  |
| **Authentication** | ASP.NET Core Identity       |
| **Architecture**   | RESTful API                 |

## Project Status

**🧩 Under Active Development**

- 🔨 Core backend modules (Authentication, Roles, Address Management) completed
- 📱 Frontend integration in progress
- 🚀 Planned release: Q4 2025

## Authentication & Role Management

This module provides secure user registration, login, and role-based authorization using ASP.NET Core Identity.

### Key Entities

- **ApplicationUser**: Core user information (Email, Password, Name, etc.).
- **Customer**: Customer-specific details (e.g., Date of Birth).
- **Vendor**: Vendor-specific details (e.g., Shop Name, Verification Status).

Roles are predefined as **Admin**, **Vendor**, and **User**.

```mermaid
erDiagram
    ApplicationUser {
        string Id PK
        string UserName
        string Email
        string PasswordHash
        string FirstName
        string LastName
        DateTime CreatedAt
        bool IsActive
    }
    Customer {
        int Id PK
        string UserId FK
        DateTime DateOfBirth
        string DefaultShippingAddress
    }
    Vendor {
        int Id PK
        string UserId FK
        string ShopName
        bool IsVendorVerified
    }

    ApplicationUser ||--o{ Customer : "has one"
    ApplicationUser ||--o{ Vendor : "has one"
```

### Highlights
- ✅ Secure password hashing with ASP.NET Identity
- ✅ Role-based API access control for Admin, Vendor, and User
- ✅ JWT-based authentication for stateless sessions

## User & Address Management

Users can manage multiple shipping addresses, with support for setting a default address.

### Key Relationships
- **One-to-Many**: One `ApplicationUser` has many `Address` entities.
- Each `Address` belongs to exactly one user.
- `IsDefault` flag designates the primary shipping address.

```mermaid
erDiagram
    ApplicationUser {
        string Id PK
        string UserName
        string Email
        string PasswordHash
        string FirstName
        string LastName
        DateTime CreatedAt
        bool IsActive
    }
    Address {
        string Id PK
        string UserId FK
        string Street
        string City
        string State
        string ZipCode
        string Country
        string PhoneNumber
        bool IsDefault
    }

    ApplicationUser ||--o{ Address : "has many"
```

### Features
- ➕ Add new addresses
- ✏️ Update existing addresses
- ❌ Delete addresses
- 🔍 Retrieve all addresses for the authenticated user
- 📍 Automatic management of default shipping address

All operations are secured via authorization middleware.

## Upcoming Modules
- 🛍️ Product Management
- 🛒 Cart & Checkout
- 🚚 Order Tracking
- 🏪 Vendor Dashboard
- 📊 Admin Analytics Panel

## Architecture Notes
- Authentication is handled entirely via ASP.NET Core Identity.
- Address operations are protected by custom authorization middleware.
- The design emphasizes scalability, clean architecture, and modular expansion for future features.

## Contributing
Contributions are welcome! Please fork the repository and submit a pull request for any improvements.

## License
This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Author
**Nitin Kumar Singh**  
Full Stack Developer | .NET & Angular  

🌐 [LinkedIn](https://www.linkedin.com/in/nitin-kumar-singh) | [Portfolio](https://nitinsingh.dev)  

*More updates coming soon...*

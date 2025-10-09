🛒 ShopSmart

ShopSmart is a full-stack e-commerce web application built with:

Backend: ASP.NET Core Web API + SQL Server

Frontend: Angular

🚧 Project is under development. 🚧

🔐 Authentication & Role Management (Backend)

This diagram shows the structure of authentication and role management in the backend:

ApplicationUser stores common user information (Email, Password, Name, etc.)

Customer stores customer-specific details (Date of Birth, etc.)

Vendor stores vendor-specific details (Shop Name, Verification status, etc.)

Roles are managed using ASP.NET Identity (Admin, Vendor, User)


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
        DateOfBirth DateTime
        DefaultShippingAddress string
    }
    Vendor {
        int Id PK
        string UserId FK
        ShopName string
        IsVendorVerified bool
    }

     ApplicationUser ||--o{ Customer : "has one"}
    ApplicationUser ||--o{ Vendor : "has one"}


📦 User & Address Management

The Address entity stores multiple addresses for each user.
This is a one-to-many relationship:

One ApplicationUser can have many Address records.

Each Address belongs to exactly one user.

IsDefault indicates the primary shipping address.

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

    ApplicationUser ||--o{ Address : "has many"}

✅ Notes

Users can add, update, delete, and list addresses via the API.

The default address is used for checkout and shipping purposes.

Addresses are linked to users via the UserId foreign key, ensuring only the owner can modify them.

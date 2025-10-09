🛒 ShopSmart

ShopSmart is a modern, full-stack e-commerce web application built for a seamless shopping experience.
It provides secure authentication, role-based access control, and user-friendly address management.

| Layer               Technology            |
| :----------------  -------------------- |
| 🖥️ Frontend       | Angular               |
| ⚙️ Backend        | ASP.NET Core Web API  |
| 🗄️ Database       | SQL Server            |
| 🔐 Authentication | ASP.NET Core Identity |
| ☁️ Architecture   | RESTful API           |

API
🚧 Project Status

🧩 Under Active Development
🔨 Core backend modules (Authentication, Roles, Address Management) completed

🔐 Authentication & Role Management

This module handles user registration, login, and role-based authorization.

Entities Overview:

ApplicationUser → Common user info (Email, Password, Name, etc.)

Customer → Customer-specific details (Date of Birth, etc.)

Vendor → Vendor-specific details (Shop Name, Verification status, etc.)

Roles are managed using ASP.NET Identity (Admin, Vendor, User)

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
        DateOfBirth DateTime
        DefaultShippingAddress string
    }
    Vendor {
        int Id PK
        string UserId FK
        ShopName string
        IsVendorVerified bool
    }

    ApplicationUser ||--o{ Customer : "has one"
    ApplicationUser ||--o{ Vendor : "has one"
```

🧩 Highlights
✅ Secure password hashing via ASP.NET Identity

✅ Role-based API access for Admin, Vendor, and User

✅ JWT-based authentication for stateless sessions

🏠 User & Address Management
This module allows users to manage multiple shipping addresses.

Key Relationships:

One ApplicationUser ➡️ Many Address

Each Address belongs to exactly one user

IsDefault marks the primary shipping address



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


📦 Features
➕ Add, ✏️ Update, ❌ Delete user addresses

🔍 Retrieve all addresses for the authenticated user

📍 Automatically manage default shipping address

🧩 Upcoming Modules
🛍️ Product Management

🛒 Cart & Checkout

🚚 Order Tracking

🏪 Vendor Dashboard

📊 Admin Analytics Panel

💡 Notes
Authentication handled via ASP.NET Identity

Address operations secured through authorization middleware

Designed for scalability, clean architecture, and easy modular expansion

👨‍💻 Author
Nitin Kumar Singh
Full Stack Developer | .NET & Angular
🌐 More updates coming soon...


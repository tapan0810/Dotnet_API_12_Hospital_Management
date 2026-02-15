🏥 Hospital Management System – ASP.NET Core Web API

A secure and scalable Hospital Management System built using ASP.NET Core Web API following clean architecture principles and best practices.

This project implements JWT-based Authentication, Role-Based Authorization, Pagination, and structured layering using Controllers, Services, DTOs, and Helpers to ensure maintainability, security, and scalability.

🚀 Features
🔐 Authentication & Authorization

User Registration & Login

JWT Token Generation using custom JwtTokenGenerator helper

Role-Based Authorization (Admin / User)

Secure endpoint protection using [Authorize] attributes

📄 Pagination

Server-side pagination support

Optimized data retrieval for large datasets

Structured paginated API responses

🏥 Hospital Management

Create Hospital

Get All Hospitals (Paginated)

Get Hospital by ID

Update Hospital

Clean request/response handling using separate DTOs

🧱 Clean Architecture Structure

Controllers → API Layer

Services → Business Logic Layer

DTOs → Request/Response Models

Models → Entity Models

Helpers → JWT Token Generator

DbContext → Database Configuration

🛠️ Tech Stack

ASP.NET Core Web API

Entity Framework Core

SQL Server

JWT Authentication

Role-Based Authorization

RESTful API Design

Dependency Injection

📂 Project Structure
Hospital_Management/
│
├── Controllers/
│
├── Models/
│   ├── Hospital.cs
│   └── User.cs
│
├── HospitalDtos/
│   ├── CreateHospitalDto.cs
│   ├── GetAllHospitalDto.cs
│   ├── GetHospitalByIdDto.cs
│   └── UpdateHospitalDto.cs
│
├── UserDtos/
│   ├── RegisterDto.cs
│   └── LoginDto.cs
│
├── Services/
│   ├── Interfaces/
│   └── Implementations/
│
├── Helper/
│   ├── ITokenGenerator.cs
│   └── JwtTokenGenerator.cs
│
├── Data/
│   └── HospitalContextDb.cs
│
└── Program.cs

🔐 JWT Authentication Flow

User registers with role (Admin/User).

User logs in with credentials.

Server validates credentials.

JWT token is generated using JwtTokenGenerator.

Token is returned to client.

Client includes token in Authorization header:

Authorization: Bearer <token>


Protected endpoints validate token & role.

⚙️ Getting Started
1️⃣ Clone the Repository
git clone https://github.com/your-username/hospital-management-system.git
cd hospital-management-system

2️⃣ Configure Database

Update your appsettings.json:

"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=HospitalDb;Trusted_Connection=True;"
}

3️⃣ Apply Migrations
dotnet ef migrations add InitialCreate
dotnet ef database update

4️⃣ Run the Application
dotnet run

🧪 API Testing

You can test the APIs using:

Swagger UI

Postman

Thunder Client (VS Code)

🔒 Security Best Practices Implemented

Password hashing

JWT expiration handling

Role-based endpoint protection

Separation of concerns using DTOs

Service-layer validation

Dependency Injection

📌 Future Enhancements

Refresh Token implementation

Global Exception Handling Middleware

Logging with Serilog

Repository Pattern integration

Caching using Redis

Soft Delete functionality

Advanced filtering & sorting

👨‍💻 Author

Developed as a structured backend system focusing on clean architecture, security, and scalable API design.

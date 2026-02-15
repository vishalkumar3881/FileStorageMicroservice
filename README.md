File Storage Microservice (.NET 8)

**Overview**
A secure and reusable file storage microservice built with ASP.NET Core 8 using Clean Architecture principles.

**Features**
1.File Upload
2.File Download
3.Soft Delete
4.SQL Server Metadata Storage
5.JWT Authentication
6.Global Exception Middleware
7.Standard API Response Wrapper

**Architecture**
API → Application → Domain → Infrastructure
Domain: Core entities
Application: Interfaces & contracts
Infrastructure: EF Core & storage implementation
API: Controllers, JWT, middleware

**Tech Stack**
.NET 8
ASP.NET Core Web API
EF Core 8
SQL Server
JWT
Swagger

**Security**
Bearer Token Authentication
Secure file naming
Centralized error handling

![Swagger UI](Screenshot 2026-02-15 131448.png)

Student Management System (ASP.NET Core Web API)
Project Overview
This project is a Student Management System built using ASP.NET Core Web API. It allows users to perform CRUD operations on student data with secure access using JWT Authentication.
Features
•	Get all students
•	Add new student
•	Update student
•	Delete student
•	Secure APIs using JWT Authentication
•	Layered Architecture (Controller, Service, Repository)
•	Swagger API Documentation
•	Global Exception Handling (Middleware)
•	Logging using ILogger
Tech Stack
•	ASP.NET Core Web API
•	C#
•	Entity Framework Core
•	SQL Server
•	JWT Authentication
•	Swagger
Database Schema - Students Table
•	Id - int (Primary Key)
•	Name - nvarchar(100)
•	Email - nvarchar(100)
•	Age - int
•	Course - nvarchar(100)
•	CreatedDate - datetime
JWT Authentication
•	Token is generated after successful login
•	Token is required in API requests
•	Authorization header format: Bearer token
Setup Instructions
•	Clone the repository
•	Update connection string in appsettings.json
•	Create Students table in SQL Server
•	Run the application using dotnet run
•	Open Swagger in browser
API Endpoints
•	GET /api/student - Get all students
•	GET /api/student/{id} - Get student by Id
•	POST /api/student - Add student
•	PUT /api/student - Update student
•	DELETE /api/student/{id} - Delete student
Exception Handling
Global exception handling is implemented using middleware.
Logging
Logging is implemented using ILogger to track application activities.
Security
JWT Authentication is used to secure APIs.
Author
Neha Patil - .NET Developer

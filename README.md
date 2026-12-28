# AI-Powered Inventory Management System

An AI-powered inventory management web application built using ASP.NET Core MVC, C#, SQL Server, and Entity Framework Core.

## Project Overview

Developed independently as part of the ITI .NET Web Development training. The application combines inventory management functionality with Generative AI to help users access product information through natural-language questions.

## Technologies Used

- C#
- ASP.NET Core MVC
- SQL Server
- Entity Framework Core
- LINQ
- HTML
- CSS
- Bootstrap
- Google Gemini API

## Main Features

- **Product Management:** Create, view, edit, and manage products.
- **Category Management:** Organize products into categories.
- **Database Integration:** Store and retrieve inventory data using SQL Server and Entity Framework Core.
- **AI Product Assistant:** Ask natural-language questions about inventory data.
- **AI-Powered Responses:** Generate answers based on product information retrieved from the database.

## AI Integration

The application integrates the Google Gemini API to provide an AI-powered product assistant.

The assistant:
- Retrieves product information from the database.
- Uses the retrieved data as context for AI queries.
- Answers questions about products and their quantities.
- Indicates when requested information is unavailable in the provided product data.

## Project Structure

- `Controllers/` – Handles application requests.
- `Models/` – Contains application data models.
- `DbContext/` – Database context.
- `Migrations/` – Entity Framework database migrations.
- `Services/` – AI integration and service logic.
- `ViewModels/` – View models.
- `Views/` – MVC views and user interface.
- `wwwroot/` – Static files such as CSS, images, and other frontend assets.
- `Properties/` – Application launch settings.

## Setup and Run

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Configure the SQL Server connection string.
4. Configure your Gemini API key using .NET User Secrets.
5. Apply Entity Framework migrations.
6. Build and run the application.

**Important:** Never commit API keys, passwords, or other sensitive configuration values to the repository.

## Author

**Malak Mohsen**

Computer Science Student | Aspiring .NET Developer

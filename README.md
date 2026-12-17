# Inventory Tracking System

## Project Description

This is my final project for my Object-Oriented Programming class. I created an Inventory Tracking System using C# Windows Forms and Microsoft SQL Server.

The application allows employees to manage products, locations, and inventory quantities.

## Features

- Employee login with hashed passwords
- Add, update, and delete products
- Add, update, and delete locations
- Add and remove inventory quantities
- Prevent inventory quantities from becoming negative
- View current inventory on the dashboard
- Input validation and error messages
- Object-oriented programming using classes, inheritance, polymorphism, and interfaces

## Technologies Used

- C#
- Windows Forms (.NET Framework 4.7.2)
- Microsoft SQL Server
- SQL Server Management Studio
- Visual Studio

## How to Run the Project

1. Download or clone this GitHub repository.
2. Open `InventoryTrackingDB_GitHub.sql` in SQL Server Management Studio.
3. Execute the SQL script to create the database and sample records.
4. Open `InventoryTrackingSystem.slnx` in Visual Studio.
5. Open `Data/DatabaseConnection.cs` and change the SQL Server name to match your computer.
6. Build and run the application.

## Demo Login

**Username:** admin

**Password:** InventoryDemo2026!

## Object-Oriented Programming

The project demonstrates OOP principles through the `InventoryItem` base class, the `Product` and `Location` derived classes, and the `IInventoryDisplay` interface.

Both the Product and Location classes override the `GetDetails()` method to demonstrate polymorphism.


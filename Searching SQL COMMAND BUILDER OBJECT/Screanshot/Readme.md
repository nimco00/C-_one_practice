# Student Management System

## Introduction
Student Management System is a C# Windows Forms application connected to a SQL Server database. It is designed to manage student information easily.

## Project Features

The system provides four main operations:

### 1. Add Student
Allows users to enter and save new student information, including full name, age, and phone number.

### 2. Read Student
Displays student records stored in the SQL Server database using a DataGridView.

### 3. Update Student
Allows users to modify existing student information.

### 4. Delete Student
Allows users to remove student records from the database.

## Technologies Used
- C#
- Windows Forms
- SQL Server
- ADO.NET
- Visual Studio

## Database Information

**Database Name:** SCHOOLDB

**Table Name:** students

| Column | Description |
|---|---|
| std | Student ID (Primary Key) |
| fullname | Student Full Name |
| dada | Student Age |
| telephone | Student Phone Number |

## How to Run the Project

1. Open the project in Visual Studio.
2. Make sure SQL Server is installed and running.
3. Create the SCHOOLDB database.
4. Create the students table.
5. Check the database connection string.
6. Run the application.
7. Use Add, Read, Update, and Delete to manage student records.

## Conclusion

The Student Management System makes it easier to store, display, update, and delete student information. It provides a simple Windows Forms interface connected to SQL Server for managing student records.
# Banking Management System

A beginner-friendly **Banking Management System** desktop application developed using **C# Windows Forms** and **SQL Server**.

This project is part of my journey of learning C# and .NET development. I built it to understand Windows Forms, database connectivity, SQL queries, and basic CRUD operations.

## 📌 Project Overview

The Banking Management System allows users to manage basic banking operations through a simple desktop interface. It connects to a SQL Server LocalDB database to store customer information, account balances, and transaction records.

##  Features

- **Create Account:** Register a new customer with an account number.
- **Deposit Money:** Add money to an existing account.
- **Withdraw Money:** Withdraw money while checking the available balance.
- **Check Balance:** View the current account balance.
- **Transaction History:** View deposit and withdrawal records.
- **Clear Fields:** Clear the input fields.

## 🛠️ Technologies Used

- **Programming Language:** C#
- **Framework:** .NET Windows Forms
- **IDE:** Visual Studio Community
- **Database:** SQL Server LocalDB
- **Database Connectivity:** ADO.NET
- **SQL Package:** Microsoft.Data.SqlClient

## 🗄️ Database Structure

The application uses a database named `BankingDB` with two tables:

### 1. Customers

| Column | Description |
|---|---|
| AccountNumber | Unique account number |
| CustomerName | Customer's name |
| Balance | Current account balance |

### 2. Transactions

| Column | Description |
|---|---|
| TransactionID | Unique transaction ID |
| AccountNumber | Associated account number |
| TransactionType | Deposit or Withdraw |
| Amount | Transaction amount |
| TransactionDate | Date and time of transaction |

## ⚙️ How to Run the Project

1. Clone this repository:

   ```bash
   git clone https://github.com/YOUR-USERNAME/Banking-Management-System.git
   ```

2. Open the solution file in Visual Studio Community.

3. Make sure SQL Server LocalDB is installed.

4. Open SQL Server Management Studio.

5. Create the database and tables using the SQL queries provided in the project.

6. Check the connection string in `Form1.cs`:

   ```csharp
   Data Source=(localdb)\MSSQLLocalDB;
   Initial Catalog=BankingDB;
   Integrated Security=True;
   TrustServerCertificate=True;
   ```

7. Restore NuGet packages if required.

8. Build and run the application using Visual Studio.

##  Learning Objectives

Through this project, I am learning:

- C# Windows Forms application development.
- Object-Oriented Programming concepts.
- SQL Server database creation and management.
- Connecting C# applications with SQL Server.
- Executing SQL queries using ADO.NET.
- Performing basic database operations.

##  Future Improvements

- Add a login and authentication system.
- Improve the user interface.
- Add customer search functionality.
- Add account management features.
- Improve input validation and error handling.

##  About This Project

This is a beginner-level practice project created while exploring C# and .NET development.

I am continuously learning and improving my programming skills by building practical applications.

**Feedback and suggestions are welcome!**

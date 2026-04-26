# Hospital Management System 🏥

A full-stack web application designed for Activity 2. This project manages patient appointments, doctor records, and administrative tasks using the **MVC (Model-View-Controller)** architectural pattern.

## 🚀 Features (5+ Functional Pages)
1. **Home Page**: Overview of hospital services and navigation.
2. **Book Appointment (Data Entry)**: A form-driven page for patients to register their details and symptoms into the database.
3. **Patient Records (Reports Page)**: A dynamic table that fetches and displays all appointments from SQL Server with filtering capability.
4. **Admin Dashboard (CRUD)**: An interface for administrators to manage, edit, or delete existing appointment records.
5. **Billing/Status Update (Transaction)**: A functional logic page to update the status of appointments (Pending to Confirmed) and simulate bill generation.
6. **About/Contact**: Professional information regarding the medical staff and hospital location.

## 🛠️ Tech Stack
* **Frontend**: Razor Views, HTML5, CSS3, Bootstrap 5.
* **Backend**: C# (ASP.NET Core MVC 10.0).
* **Database**: SQL Server (MSSQLLocalDB).
* **Data Access**: Pure **ADO.NET** (`SqlConnection`, `SqlCommand`, `SqlDataReader`) for manual database management.

## 📋 Database Setup
To run this project locally, execute the following script in SQL Server Management Studio (SSMS):

```sql
CREATE DATABASE HospitalManagement;
GO
USE HospitalManagement;
GO

CREATE TABLE Appointments (
    Id INT PRIMARY KEY IDENTITY(1,1),
    PatientName VARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    Department VARCHAR(50),
    Description TEXT,
    Status VARCHAR(20) DEFAULT 'Pending',
    AppointmentDate DATETIME DEFAULT GETDATE()
);

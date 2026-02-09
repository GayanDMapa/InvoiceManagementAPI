-- Use the database
USE InvoiceManagementDB;
GO

-- Drop tables if they exist (for clean setup)
IF OBJECT_ID('PaymentLogs', 'U') IS NOT NULL DROP TABLE PaymentLogs;
IF OBJECT_ID('Invoices', 'U') IS NOT NULL DROP TABLE Invoices;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
GO

-- Create Users Table
CREATE TABLE Users (
                       Id INT PRIMARY KEY IDENTITY(1,1),
                       Name NVARCHAR(100) NOT NULL,
                       Email NVARCHAR(255) NOT NULL UNIQUE,
                       Password NVARCHAR(255) NOT NULL,
                       Role NVARCHAR(50) NOT NULL CHECK (Role IN ('Admin', 'User')),
                       CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Create Invoices Table
CREATE TABLE Invoices (
                          InvoiceId INT PRIMARY KEY IDENTITY(1,1),
                          InvoiceNumber NVARCHAR(50) NOT NULL UNIQUE,
                          CustomerName NVARCHAR(200) NOT NULL,
                          Amount DECIMAL(18,2) NOT NULL,
                          Status NVARCHAR(20) NOT NULL CHECK (Status IN ('Draft', 'Paid', 'Cancelled')),
                          CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Create Payment Logs Table (for async processing)
CREATE TABLE PaymentLogs (
                             LogId INT PRIMARY KEY IDENTITY(1,1),
                             InvoiceId INT NOT NULL,
                             Message NVARCHAR(500),
                             LoggedAt DATETIME NOT NULL DEFAULT GETDATE(),
                             FOREIGN KEY (InvoiceId) REFERENCES Invoices(InvoiceId)
);
GO

-- Insert sample admin user (password: Admin@123)
INSERT INTO Users (Name, Email, Password, Role, CreatedAt)
VALUES ('Admin User', 'admin@invoiceapi.com', '$2a$12$HeUFEBiM8Nd4MLXJhutKqOHUYmWe.2UoXoXL5WFsrZ/e1M7JCf2UC', 'Admin', GETDATE());
GO

PRINT 'Database schema created successfully!';
GO
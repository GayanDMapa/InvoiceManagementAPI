# Invoice Management API

A RESTful Backend API for Invoice Management System built with ASP.NET Core 8.0, featuring JWT Authentication, Role-based Authorization, and async background processing.

## 🚀 Tech Stack

- **Framework**: ASP.NET Core 8.0 Web API
- **Database**: SQL Server
- **ORM**: Dapper
- **Authentication**: JWT (JSON Web Tokens)
- **Password Hashing**: BCrypt.Net
- **Documentation**: Swagger/OpenAPI

## ✨ Features

### Authentication & Authorization
- ✅ JWT-based authentication
- ✅ Role-based authorization (Admin & User roles)
- ✅ Secure password hashing with BCrypt
- ✅ Token expiration handling

### User Management
- ✅ User registration with role assignment
- ✅ User login with JWT token generation
- ✅ Email validation and uniqueness check

### Invoice Management (CRUD)
- ✅ Create invoice (Admin only)
- ✅ Get all invoices (Authenticated users)
- ✅ Get invoice by ID (Authenticated users)
- ✅ Update invoice (Admin only)
- ✅ Delete invoice (Admin only)
- ✅ Invoice number uniqueness validation

### Async Background Processing
- ✅ Background task queue system
- ✅ Automatic payment confirmation logging when invoice marked as "Paid"
- ✅ Non-blocking async operations
- ✅ Payment logs stored in database

## 🗄️ Database Schema

### Users Table
- `Id` (Primary Key)
- `Name`
- `Email` (Unique)
- `Password` (Hashed)
- `Role` (Admin/User)
- `CreatedAt`

### Invoices Table
- `InvoiceId` (Primary Key)
- `InvoiceNumber` (Unique)
- `CustomerName`
- `Amount`
- `Status` (Draft/Paid/Cancelled)
- `CreatedDate`

### PaymentLogs Table
- `LogId` (Primary Key)
- `InvoiceId` (Foreign Key)
- `Message`
- `LoggedAt`

## 🛠️ Setup Instructions

### Prerequisites
- .NET 8.0 SDK
- SQL Server 
- JetBrains Rider

## 📚 API Endpoints

### Authentication (Public)

#### Register User
- **POST** `/api/Auth/register`
- **Body**:
```json
  {
    "name": "gayan dhananjaya",
    "email": "gayan@gmail.com",
    "password": "Gayan@123",
    "role": "User"
  }
```

#### Login
- **POST** `/api/Auth/login`
- **Body**:
```json
  {
    "email": "gayan@gmail.com",
    "password": "Gayan@123"
  }
```
- **Response**: JWT token with user details

### Invoices (Requires Authentication)

#### Get All Invoices
- **GET** `/api/Invoices`
- **Headers**: `Authorization: Bearer <token>`
- **Access**: All authenticated users

#### Get Invoice by ID
- **GET** `/api/Invoices/{id}`
- **Headers**: `Authorization: Bearer <token>`
- **Access**: All authenticated users

#### Create Invoice
- **POST** `/api/Invoices`
- **Headers**: `Authorization: Bearer <token>`
- **Access**: Admin only
- **Body**:
```json
  {
    "invoiceNumber": "INV-001",
    "customerName": "ABC Company",
    "amount": 1500.00,
    "status": "Draft"
  }
```

#### Update Invoice
- **PUT** `/api/Invoices/{id}`
- **Headers**: `Authorization: Bearer <token>`
- **Access**: Admin only
- **Body**:
```json
  {
    "customerName": "ABC Company Ltd",
    "amount": 1800.00,
    "status": "Paid"
  }
```
- **Note**: Changing status to "Paid" triggers async background task

#### Delete Invoice
- **DELETE** `/api/Invoices/{id}`
- **Headers**: `Authorization: Bearer <token>`
- **Access**: Admin only

### Payment Logs (Requires Authentication)

#### Get All Payment Logs
- **GET** `/api/PaymentLogs`
- **Headers**: `Authorization: Bearer <token>`

#### Get Payment Logs by Invoice
- **GET** `/api/PaymentLogs/invoice/{invoiceId}`
- **Headers**: `Authorization: Bearer <token>`

## 🧪 Testing with Swagger

1. **Register a new user** or use default admin:
   - Email: `admin@invoiceapi.com`
   - Password: `Admin@123`

2. **Login** to get JWT token

3. **Click "Authorize"** button in Swagger

4. **Enter token** (without "Bearer" prefix)

5. **Test protected endpoints**

### Test Scenarios

**As Regular User:**
- ✅ Can view invoices
- ❌ Cannot create/update/delete invoices (403 Forbidden)

**As Admin:**
- ✅ Can view invoices
- ✅ Can create invoices
- ✅ Can update invoices
- ✅ Can delete invoices

**Async Processing Test:**
- Update invoice status to "Paid"
- Check console for background task log
- Verify PaymentLogs table has new entry

## 🔐 Default Credentials

**Admin User** (pre-seeded in database):
- Email: `admin@invoiceapi.com`
- Password: `Admin@123`

## 🎯 Key Implementation Details

### JWT Authentication
- Tokens expire after 60 minutes (configurable)
- Secret key stored in `appsettings.json`
- Claims include: UserId, Email, Name, Role

### Role-Based Authorization
- `[Authorize]` - Requires authentication
- `[Authorize(Roles = "Admin")]` - Requires Admin role
- Public endpoints have no authorization attribute

### Async Background Processing
- Uses `BackgroundService` for continuous task processing
- `ConcurrentQueue` for thread-safe task queuing
- Non-blocking operations (API responds immediately)
- Error handling and logging for failed tasks

### Password Security
- BCrypt hashing with salt rounds
- Passwords never stored in plain text
- Secure password verification

## 👨‍💻 Developer

**[Gayan Dhananjaya]**
- Email: [gayandhananjaya2022@gmail.com]
- GitHub: [@GayanDMapa](https://github.com/GayanDMapa)

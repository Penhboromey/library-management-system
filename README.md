# 📚 Library Management System

A desktop management system for a library, built with **C# (WinForms, .NET 8)** and **Microsoft SQL Server**. It replaces manual, paper-based tracking with a single application for managing books, members, students, librarians, and the full borrow/return cycle — with printable reports and PDF/Excel export.

## ✨ Features

- **Book management** — add, edit, and catalog books (title, barcode, ISBN, edition, etc.)
- **Student & member management** — track internal students and external members separately, with photo/ID capture
- **Librarian management** — maintain librarian accounts
- **Borrowing & returns** — record borrowed books and process returns
- **Reports** — generate borrowed/returned books reports, exportable to PDF and Excel
- **Authentication** — login and registration screens
- **Dashboard** — at-a-glance overview of library activity

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| UI | C#, Windows Forms (.NET 8) |
| Database | Microsoft SQL Server |
| PDF generation/export | iTextSharp, Spire.PDF, Spire.PDFViewer |
| Excel export | ClosedXML |
| Icons / styling | FontAwesome.Sharp |

## 📂 Project Structure

```
.
├── src/
│   └── LibraryManagementSystem/             # Visual Studio solution
│       ├── LibraryManagementSystem.slnx
│       └── LibraryManagementSystem_Project/
│           ├── Form1.cs                     # App entry / splash
│           ├── MainForm.cs                  # App shell / navigation
│           ├── Dashboard.cs                 # Overview dashboard
│           ├── AddBooks.cs / BookModel.cs   # Book management
│           ├── Students.cs / StudentModel.cs # Internal student management
│           ├── Members.cs / MemberModel.cs  # External member management
│           ├── Librarians.cs / LibrarianModel.cs # Librarian management
│           ├── BorrowedBooks.cs / BorrowedBookModel.cs  # Borrowing
│           ├── ReturnedBooks.cs / ReturnedBookModel.cs  # Returns
│           ├── BorrowedBooksReport.cs / ReturnedBooksReport.cs  # Reports
│           ├── LoginForm.cs / RegisterForm.cs  # Authentication
│           └── Data*.cs                     # Data-access classes per module
├── database/
│   └── 01_CreateObjects.sql                 # Schema (tables, constraints)
└── docs/
    ├── form-specs/                          # Field-mapping notes per form/module
    ├── assets/                              # App icons, cover art, sample photos
    ├── Membership Application Form.docx
    └── Membership Application Form.pdf
```

## 🗄️ Database Schema

The system is backed by a SQL Server database (`LibraryManagementSystem`) with the following core tables: `Book`, `Member`, `Student`, `BorrowedBook`, `ReturnedBook`, `Librarian`, `Users`.

Field-level mapping notes for each form (which UI field maps to which column) are documented per module in [`docs/form-specs/`](docs/form-specs).

## 🚀 Getting Started

### Prerequisites

- Windows with **Visual Studio 2022** (or later) — .NET desktop development workload
- **.NET 8 SDK**
- **SQL Server** (Express edition is fine) with SQL Server Management Studio (SSMS)

### 1. Set up the database

1. Open SSMS and connect to your local SQL Server instance.
2. Run [`database/01_CreateObjects.sql`](database/01_CreateObjects.sql) to create the database and tables.
3. Sample/seed data isn't included in this repo, since the original dataset contained real students' and members' personal information (names, national IDs, phone numbers, emails). Insert your own test rows, or write an anonymized seed script if you'd like one for local testing.

### 2. Configure the connection string

The app currently connects with a hardcoded connection string, e.g.:

```
Data Source=YOUR_MACHINE_NAME\SQLEXPRESS;Initial Catalog=LibraryManagementSystem;Integrated Security=True;Trust Server Certificate=True
```

Update the `Data Source` in each `Data*.cs` file (and `LoginForm.cs` / `RegisterForm.cs` / `Dashboard.cs`) under
`src/LibraryManagementSystem/LibraryManagementSystem_Project/` to match your own SQL Server instance name.

### 3. Run the app

1. Open `src/LibraryManagementSystem/LibraryManagementSystem.slnx` in Visual Studio.
2. Let NuGet restore the packages listed in the `.csproj` (this happens automatically on build).
3. Press **F5** to build and run.

## 👥 Contributors

- DY PICHPENHBOROMEY (bboromeypich@gmail.com)

## 📄 License

This project was created for academic purposes as part of a group assignment.

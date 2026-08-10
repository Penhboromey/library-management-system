/* ============================= */
/* STEP 2: RECREATE DATABASE     */
/* ============================= */
CREATE DATABASE LibraryManagementSystem
COLLATE SQL_Latin1_General_CP850_BIN;
GO

USE LibraryManagementSystem;
GO

/* ============================= */
/* TABLE : Book                  */
/* ============================= */
CREATE TABLE Book (
    book_id INT PRIMARY KEY IDENTITY(1,1),
    barcode NVARCHAR(50) UNIQUE NOT NULL,
    title NVARCHAR(255),
    isbn_code NVARCHAR(20),
    edition NVARCHAR(50),
    author NVARCHAR(200),
    contributor NVARCHAR(200),
    publisher NVARCHAR(200),
    countryofpublication NVARCHAR(100),
    publicationdate DATE,
    description NVARCHAR(MAX),
    bookcase NVARCHAR(50),
    shelf NVARCHAR(50),
    totalqty INT,
    availableqty INT,
    coverbook VARBINARY(MAX),

    CONSTRAINT CK_Book_Qty CHECK (availableqty <= totalqty)
);
GO

/* ============================= */
/* TABLE : Member                */
/* ============================= */
CREATE TABLE Member (
    member_id NVARCHAR(50) PRIMARY KEY,
    national_id NVARCHAR(50),
    khname NVARCHAR(100),
    engname NVARCHAR(100),
    gender BIT,
    dob DATE,
    pob NVARCHAR(200),
    address NVARCHAR(255),
    phonenumber NVARCHAR(20),
    email NVARCHAR(100) UNIQUE,
    occupation NVARCHAR(255),
    organization NVARCHAR(200),
    membershiptype NVARCHAR(50),
    memberfee DECIMAL(10,2),
    starteddate DATE,
    endeddate DATE,
    applicationform VARBINARY(MAX),
    photo VARBINARY(MAX),
    status BIT DEFAULT 1,
    createddate DATETIME DEFAULT GETDATE()
);
GO

/* ============================= */
/* TABLE : Student               */
/* ============================= */
CREATE TABLE Student (
    student_id NVARCHAR(50) PRIMARY KEY,
    national_id NVARCHAR(50),
    khname NVARCHAR(100),
    engname NVARCHAR(100),
    gender BIT,
    dob DATE,
    pob NVARCHAR(200),
    address NVARCHAR(255),
    phonenumber NVARCHAR(20),
    email NVARCHAR(100) UNIQUE,
    program NVARCHAR(100),
    faculty NVARCHAR(50),
    major NVARCHAR(100),
    batch INT,
    yearofstudy INT,
    shift NVARCHAR(50),
    room NVARCHAR(50),
    studentphoto VARBINARY(MAX)
);
GO

/* ============================= */
/* TABLE : BorrowedBook          */
/* ============================= */
CREATE TABLE BorrowedBook (
    borrowedbook_id INT PRIMARY KEY IDENTITY(1,1),
    student_id NVARCHAR(50) NULL,
    member_id NVARCHAR(50) NULL,
    barcode NVARCHAR(50) NOT NULL,
    borrowed_date DATE NOT NULL,
    due_date DATE NOT NULL,
    renewedcount INT DEFAULT 0,
    lastrenewdate DATE,
    return_status NVARCHAR(20) DEFAULT 'Not Returned',
    coverbook VARBINARY(MAX),

    CONSTRAINT FK_Borrow_Student
        FOREIGN KEY (student_id) REFERENCES Student(student_id),

    CONSTRAINT FK_Borrow_Member
        FOREIGN KEY (member_id) REFERENCES Member(member_id),

    CONSTRAINT FK_Borrow_Book
        FOREIGN KEY (barcode) REFERENCES Book(barcode),

    CONSTRAINT CK_Borrow_User
        CHECK (
            (student_id IS NOT NULL AND member_id IS NULL)
            OR
            (student_id IS NULL AND member_id IS NOT NULL)
        )
);
GO

/* ============================= */
/* TABLE : ReturnedBook          */
/* ============================= */
CREATE TABLE ReturnedBook (
    returnedbook_id INT PRIMARY KEY IDENTITY(1,1),
    borrowedbook_id INT NOT NULL,
    returned_date DATE,
    latedday INT,
    fineamount DECIMAL(10,2),

    CONSTRAINT FK_Return_Borrow
        FOREIGN KEY (borrowedbook_id)
        REFERENCES BorrowedBook(borrowedbook_id)
);
GO

/* ============================= */
/* TABLE : Librarian             */
/* ============================= */
CREATE TABLE Librarian (
    librarian_id NVARCHAR(50) PRIMARY KEY,
    national_id NVARCHAR(50),
    khname NVARCHAR(100),
    engname NVARCHAR(100),
    gender BIT,
    dob DATE,
    pob NVARCHAR(200),
    address NVARCHAR(255),
    phonenumber NVARCHAR(20),
    email NVARCHAR(100) UNIQUE,
    position NVARCHAR(100),
    department NVARCHAR(100),
    degree NVARCHAR(100),
    specialization NVARCHAR(150),
    experience INT,
    starteddate DATE,
    endeddate DATE,
    reason NVARCHAR(200),
    librarianphoto VARBINARY(MAX)
);
GO

/* ============================= */
/* TABLE : Users                 */
/* ============================= */
CREATE TABLE Users (
    user_id INT PRIMARY KEY IDENTITY(1,1),
    username NVARCHAR(50) UNIQUE NOT NULL,
    password NVARCHAR(255) NOT NULL,
    email NVARCHAR(100) UNIQUE NOT NULL
);
GO

/* ============================= */
/* INDEXES (Performance)         */
/* ============================= */
CREATE INDEX IX_BorrowedBook_barcode ON BorrowedBook(barcode);
CREATE INDEX IX_BorrowedBook_student ON BorrowedBook(student_id);
CREATE INDEX IX_BorrowedBook_member ON BorrowedBook(member_id);
GO
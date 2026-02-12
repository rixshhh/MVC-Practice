
# 🎓 SIMS – Student Information Management System

A web-based **Student Information Management System (SIMS)** built using **ASP.NET MVC**, **Entity Framework**, and **SQL Server**.

This project manages students, faculty, subjects, enrollments, attendance, exams, results, and fees in a structured and efficient way.

---

## 🚀 Tech Stack

* **Frontend:** ASP.NET MVC (Razor Views), HTML, CSS, Bootstrap
* **Backend:** C#, .NET
* **ORM:** Entity Framework (Code First / Database First)
* **Database:** SQL Server
* **IDE:** Visual Studio / VS Code

---

## 📌 Features

### 👨‍🎓 Student Management

* Add, Edit, Delete Students
* View student details
* Manage personal and academic information

### 👨‍🏫 Faculty Management

* Add and manage faculty records
* Assign departments

### 📚 Subject Management

* Create subjects
* Assign subjects to faculty

### 📝 Enrollment

* Enroll students in subjects
* Maintain student-subject relationships

### 📅 Attendance

* Mark attendance (Present/Absent)
* Track attendance by date
* Unique constraint to avoid duplicate attendance per day

### 🧾 Exams & Results

* Create exams (Midterm / Final)
* Store marks obtained
* Generate grades

### 💰 Fees Management

* Track total amount, paid amount, and due amount
* Payment status (Paid / Partial / Due)

---

## 🗂️ Project Structure (MVC Pattern)

```
SIMS/
│
├── Controllers/        → Handles user requests
├── Models/             → Entity models & ViewModels
├── Views/              → Razor UI files
├── Data/               → DbContext & Database Config
├── wwwroot/            → Static files (CSS, JS, Images)
└── appsettings.json    → Database connection string
```

---

## 🗄️ Database Schema Overview

Main Tables:

* Students
* Faculty
* Subjects
* Enrollment
* Attendance
* Exams
* Results
* Fees

All tables are connected using:

* Primary Keys (PK)
* Foreign Keys (FK)
* Unique Constraints
* Proper Indexing

---

## ⚙️ Installation & Setup

### 1️⃣ Clone the Repository

```bash
git clone https://github.com/your-username/SIMS.git
```

### 2️⃣ Open in Visual Studio

* Open the `.sln` file
* Restore NuGet packages

### 3️⃣ Configure Database

Update `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=SIMS;Trusted_Connection=True;"
}
```

### 4️⃣ Apply Migrations (If Code First)

```bash
Add-Migration InitialCreate
Update-Database
```

### 5️⃣ Run the Project

```bash
dotnet run
```

---

## 🔐 Validations & Constraints

* Gender check constraint (`M`, `F`, `O`)
* Unique attendance per student per subject per day
* Proper foreign key relationships
* Required fields validation
* ModelState validation in controllers

---

## 🧠 Learning Objectives

This project demonstrates:

* MVC Architecture
* Entity Framework Relationships (1:1, 1:N, N:N)
* LINQ Queries
* CRUD Operations
* Database Constraints
* ViewModels usage
* Clean UI with Bootstrap
* Industry-level database design practices

---

## 📊 Sample Modules Covered

✔ Simple & Complex SELECT Queries
✔ JOINs (INNER / LEFT / RIGHT)
✔ Subqueries & CTEs
✔ Stored Procedures
✔ Functions
✔ Triggers
✔ Views
✔ Indexing
✔ Transactions

---

## 👨‍💻 Author

**Rishikesh Moon**
Full Stack Developer (C# | .NET CORE | SQL SERVER)


* 🔥 Industry-level README (resume-ready)
* 🏢 Corporate style documentation
* 📊 With ER diagram explanation
* 🚀 GitHub optimized version with badges

# 📦 ASP.NET Core MVC Machine Test Project  

## 📖 Overview  
This project is a **Product & Category Management System** built using **ASP.NET Core MVC** with **Entity Framework Core (Code-First)** approach.  
It was developed as part of an interview **machine test assignment**, showcasing skills in:  
- ASP.NET Core MVC  
- EF Core Code First Migrations  
- CRUD Operations (without scaffolding)  
- Navigation Properties & Relationships  
- Bootstrap UI for responsive design  
- Server-side Pagination  

---

## 🚀 Features  

### 🔹 Category Master  
- Create, Edit, Delete Categories  
- Validation using Data Annotations  
- Display Category details  

### 🔹 Product Master  
- Create, Edit, Delete Products  
- Each Product belongs to a Category  
- Dropdown selection for Category when creating/editing Products  
- Product list includes both `ProductId`, `ProductName`, and related `CategoryName`  

### 🔹 Product List with Server-side Pagination  
- Displays product list with Category details  
- Pagination implemented using `Skip` and `Take` in EF Core (server-side)  
- Only loads records for the current page → optimized performance  

### 🔹 UI / Styling  
- Responsive design with **Bootstrap 5**  
- Custom dashboard-style **Home Page** with cards & icons  
- Validation messages styled with Bootstrap  
- Pagination controls styled with Bootstrap  

---

## 🛠️ Tech Stack  

- **Backend:** ASP.NET Core MVC (.NET 6/7)  
- **Database:** SQL Server with EF Core Code-First


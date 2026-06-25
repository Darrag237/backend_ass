# 🖥️ Backend Assignments — C# .NET Track

> A structured collection of C# backend development assignments covering core and advanced .NET concepts, organized by topic for progressive learning.

![Language](https://img.shields.io/badge/Language-C%23-239120?style=flat-square&logo=csharp)
![Platform](https://img.shields.io/badge/Platform-.NET-512BD4?style=flat-square&logo=dotnet)
![Status](https://img.shields.io/badge/Status-Active-brightgreen?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)

---

## 📁 Repository Structure

```
backend_ass/
├── OOP/                  # Object-Oriented Programming principles
├── C#_Advanced/          # Advanced C# language features
├── LINQ/                 # Language Integrated Query exercises
└── EF_CORE/              # Entity Framework Core & data access
```

---

## 📚 Topics Covered

### 🔷 OOP — Object-Oriented Programming
Foundational and applied OOP concepts in C#:
- Classes, Objects, Constructors, and Destructors
- Inheritance & Polymorphism (method overriding, method overloading)
- Encapsulation & Access Modifiers
- Abstraction — Abstract Classes & Interfaces
- Static members and design patterns introduction

---

### 🔷 C# Advanced
Deep-dive into advanced C# language features:
- Generics (`List<T>`, `Dictionary<TKey,TValue>`, custom generic types)
- Delegates, Events, and Lambda Expressions
- Extension Methods
- `async`/`await` — Asynchronous Programming
- Nullable types, Pattern Matching, and Records
- Reflection and Attributes

---

### 🔷 LINQ — Language Integrated Query
Querying collections and data sources using LINQ syntax:
- LINQ to Objects (`Where`, `Select`, `OrderBy`, `GroupBy`, `Join`)
- Method syntax vs. Query syntax
- Deferred vs. Immediate execution
- Aggregate functions (`Sum`, `Count`, `Average`, `Min`, `Max`)
- Custom projections and anonymous types

---

### 🔷 EF Core — Entity Framework Core
ORM-based data access layer with EF Core:
- DbContext & DbSet configuration
- Code-First approach and Migrations
- CRUD operations with EF Core
- Relationships: One-to-One, One-to-Many, Many-to-Many
- Eager Loading (`Include`), Lazy Loading, Explicit Loading
- Raw SQL queries and Stored Procedures integration

---

## 🚀 Getting Started

### Prerequisites
- [.NET SDK 8+](https://dotnet.microsoft.com/download) installed
- An IDE: [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) with C# extension
- SQL Server / LocalDB (for EF Core assignments)

### Clone the Repository
```bash
git clone https://github.com/Darrag237/backend_ass.git
cd backend_ass
```

### Run a Project
Navigate to any topic folder and run the relevant `.csproj`:
```bash
cd EF_CORE
dotnet restore
dotnet run
```

For EF Core assignments, apply migrations first:
```bash
dotnet ef database update
```

---

## 🛠️ Tech Stack

| Technology | Purpose |
|---|---|
| C# 12 / .NET 8 | Core language and runtime |
| Entity Framework Core | ORM & database management |
| LINQ | Data querying |
| SQL Server / LocalDB | Database backend |
| Visual Studio 2022 | Primary IDE |

---

## 👤 Author

**Ahmed Darrag**
- 🎓 B.Sc. Artificial Intelligence — Delta University for Science and Technology
- 💼 Backend Developer · AI/ML Engineer · Cybersecurity Enthusiast
- 🌐 Portfolio: [darrag237.github.io](https://darrag237.github.io)
- 🐙 GitHub: [@Darrag237](https://github.com/Darrag237)

---

## 📄 License

This repository is licensed under the [MIT License](LICENSE) — free to use for learning and reference purposes.

---

<p align="center">Made with ☕ and C# by <a href="https://github.com/Darrag237">Darrag237</a></p>

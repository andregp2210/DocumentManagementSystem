# 📁 Document Management System (DMS)

A full-featured **enterprise-grade Document Management System** built
with **ASP.NET 9**, **React 19**, **Vite 7**, **Entity Framework Core**,
**SQL Server**, and **Docker**.

This project was designed to demonstrate strong software engineering
principles, clean architecture, secure file management, domain-driven
design, and production-ready API design.

---

# 📚 Table of Contents

1.  Overview
2.  Features
3.  Tech Stack
4.  Architecture Overview
5.  Folder Structure
6.  Running the Project
    - Option A --- Docker (recommended)
    - Option B --- Manual Setup
7.  Environment Configuration
8.  Database
9.  Authentication (Mocked)
10. API Documentation
11. Security
12. Rate Limiting
13. Testing
14. Azure Deployment Guide
15. Known Limitations and Future Improvements
16. Author

---

# 📝 Overview

The **Document Management System (DMS)** is an internal enterprise
platform that allows authenticated users to securely upload, manage,
share, and search documents with fine‑grained permissions.

Authentication is **mocked using JWT** with predefined users.

---

# ⭐ Features

### 🔐 Authentication & Authorization

- JWT-based mocked authentication\
- Roles: Admin, Manager, Contributor, Viewer

### 📄 Document Management

- Upload (pdf, docx, txt) up to 10MB\
- Edit metadata\
- Download & delete\
- Public / Private / Restricted access\
- Full CRUD

### 👥 Sharing

- Share documents with users\
- Read / Write permissions\
- Revoke access

### 🔍 Search

- Title, description, tags, content type\
- Case-insensitive\
- Paginated

### 🗂 Database

- EF Core migrations\
- DocumentTags many-to-many\
- DocumentShares mapping\

### ⚙️ API

- RESTful\
- Versioning (`/api/v1`)\
- Global error handling\
- Swagger

### 🔒 Security

- CORS\

### 🚦 Rate Limiting

- 100 req/min configured

---

# 🧰 Tech Stack

### Backend

- ASP.NET 9\
- EF Core\
- SQL Server\
- JWT\
- Docker Compose

### Frontend

- React 19\
- Vite 7\
- TypeScript\
- React Query\
- Zustand\
- TailwindCSS 4\
- Radix UI\
- Axios

---

# 🏛 Architecture Overview

                          ┌───────────────────────────┐
                          │         Frontend          │
                          │   React + Vite + TS       │
                          └─────────────┬─────────────┘
                                        │ HTTP / JSON
                             ┌──────────▼──────────┐
                             │      ASP.NET API     │
                             │ Controllers / DTOs   │
                             │ Auth / Validation    │
                             └──────────┬──────────┘
                                        │
                             ┌──────────▼──────────┐
                             │ Application Layer    │
                             │ Services / Handlers  │
                             └──────────┬──────────┘
                                        │
                             ┌──────────▼──────────┐
                             │   Domain Layer       │
                             │ Entities / Rules     │
                             └──────────┬──────────┘
                                        │
                             ┌──────────▼──────────┐
                             │ Infrastructure Layer │
                             │ EF Core / SQL Server │
                             └──────────────────────┘

---

# 📁 Folder Structure

    root
    │
    ├── BE/
    │   └── document_management_system/
    │       ├── dms.Api
    │       ├── dms.Application
    │       ├── dms.Domain
    │       └── dms.Infrastructure
    │           └── Persistence
    │
    ├── FE/
    │   └── src/
    │       ├── assets/
    |       ├── modules/
    │       │   ├── auth/
    │       │   │  ├── components/
    │       │   │  ├── hooks/
    │       │   │  ├── pages/
    │       │   │  ├── schemas/
    │       │   │  ├── services/
    │       │   │  ├── states/
    │       │   │  ├── types/
    │       │   │  └── utils/
    │       │   ├── core/
    │       │   └── documents/
    │       │        └─ Same structure as auth
    │       ├── App.tsx
    │       ├── main.tsx
    │       └── index.css
    └── SQL/

---

# 🚀 Running the Project

## ✔️ Option A --- Run with Docker (recommended)

    docker compose up --build

This launches: in port 5173:80 for FE and 5000 for BE

- ASP.NET 9 API\
- SQL Server\
- React Vite frontend

---

# 🧩 Option B --- Run manually (no Docker)

### Backend

    dotnet restore
    dotnet ef database update --project dms.Persistence --startup-project dms.API
    dotnet run

### Frontend

    npm install
    npm run dev

---

# 🔧 Environment Configuration

Handled through `appsettings.json` and frontend `.env`.

---

# 🗄 Database

- Name: `Document_Management_System`\
- All migrations included\
- No initial SQL script needed

---

# 🔐 Authentication (Mocked)

Email Password Role

---

| User                    | Role        | Password        |
| ----------------------- | ----------- | --------------- |
| admin@company.com       | Admin       | Admin@123       |
| manager@company.com     | Manager     | Manager@123     |
| contributor@company.com | Contributor | Contributor@123 |
| viewer@company.com      | Viewer      | Viewer@123      |

---

# 📘 API Documentation

Swagger available at:

    http://localhost:<api-port>/swagger/index.html
        if Docker build used <api-port> = 5000 http://localhost:5000/swagger/index.html

---

# 🔒 Security

- CORS\
- EF Core SQL Injection protection\
- File extension whitelist\
- File size limits

---

# 🚦 Rate Limiting

Configured via:

    "RateLimiting": {
      "RequestsPerMinute": 100
    }

---

# 🧾 Auditing

Added audit columns in BD

---

# 🧪 Testing

Includes domain-layer unit tests.

---

# ☁️ Azure Deployment Guide

### Option A --- Azure App Service (Docker)

- Build Docker image\
- Push to ACR\
- Deploy App Service with container\
- Use Azure SQL

---

# 🚧 Known Improvements

- Additional integration tests\
- CI/CD pipelines\
- Caching layer
- Document Search
- Revoke access
- Auditing improvements (e.g., logging, audit user)

---

# 👤 Author

**André Alexander Gil**\
**FullStack Developer**\
Arequipa, Peru

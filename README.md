# Give-AID — Donation & NGO Management Platform

> **Institute:** Aptech GDN
> **Course:** ADSE — Advanced Diploma in Software Engineering
> **Semester:** 3rd Semester
> **Team:** Haura | Sidra | Mehak | Murad Bibi
> **Submission Date:** 30 November 2026

---

## Table of Contents

1. [Introduction](#1-introduction)
2. [Technology Stack](#2-technology-stack)
3. [System Architecture](#3-system-architecture)
4. [Database Design](#4-database-design)
5. [Features & Modules](#5-features--modules)
6. [Installation & Setup](#6-installation--setup)
7. [Project Structure](#7-project-structure)
8. [Testing](#8-testing)
9. [Conclusion](#9-conclusion)

---

## 1. Introduction

### 1.1 Project Overview

Give-AID is a full-stack web application built on **ASP.NET Core 8.0 MVC** that connects generous donors with verified Non-Governmental Organisations (NGOs) and meaningful causes across Pakistan. The platform enables transparent, secure, and impactful charitable giving.

### 1.2 Problem Statement

Pakistan has thousands of NGOs working across health, education, women empowerment, disaster relief and more. However, donors often lack a trusted, centralised platform to discover verified causes and donate securely. Give-AID bridges this gap by providing a unified platform for donors and NGOs.

### 1.3 Objectives

- Provide a secure and user-friendly donation platform.
- Allow administrators to manage causes, NGOs, partners and gallery.
- Send automated donation receipts via email to donors.
- Display real-time fundraising progress for each cause.
- Support both registered and anonymous donations.

---

## 2. Technology Stack

| Layer | Technology | Purpose |
|---|---|---|
| Backend | ASP.NET Core 8.0 MVC | Web application framework |
| Language | C# 12 | Primary programming language |
| ORM | Entity Framework Core 8 | Database access and migrations |
| Database | Microsoft SQL Server | Relational data storage |
| Auth | ASP.NET Identity | User authentication & role management |
| Email | MailKit / Gmail SMTP | Automated donation receipt emails |
| Frontend | Razor Views / Bootstrap 5 | Responsive UI rendering |
| IDE | Visual Studio 2022 | Development environment |

---

## 3. System Architecture

### 3.1 MVC Architecture

Give-AID follows the **Model-View-Controller (MVC)** design pattern:

- **Model** — C# entity classes mapped to SQL Server tables via EF Core. Key models include `ApplicationUser`, `Cause`, `Donation`, `NGO`, `Partner`, `GalleryImage`, `Programme`, and `Query`.
- **View** — Razor (`.cshtml`) pages rendered server-side. Separate layouts for the public site (`_Layout.cshtml`) and the admin panel (`_AdminLayout.cshtml`).
- **Controller** — Handles HTTP requests, applies business logic, and returns appropriate views or redirects.

### 3.2 Key Design Patterns

- **Service Pattern** — `EmailService` is injected via the `IEmailService` interface.
- **Options Pattern** — `EmailSettings` is bound from `appsettings.json` via `IOptions<EmailSettings>`.
- **Dependency Injection** — All services are registered in `Program.cs` using the built-in DI container.
- **Code-First Migrations** — Database schema is generated from C# entity classes using EF Core.

---

## 4. Database Design

### 4.1 Tables

| Table | Description |
|---|---|
| `AspNetUsers` | Extended Identity user — stores `FirstName`, `LastName`, `Phone`, `DOB`, `Address`, `City`, `Occupation`, `IsActive`. |
| `AspNetRoles` | Roles: `Admin`, `User`. |
| `Causes` | Charitable causes with `GoalAmount`, `RaisedAmount`, `Slug`, `Icon`, `IsActive`. Pre-seeded with 9 causes. |
| `Donations` | Donation records linked to `Cause` and optional `User`. Stores amount, receipt number, donor info, and status. |
| `NGOs` | Registered NGOs with contact details, focus area and status. |
| `Partners` | Partner organisations with tier (Gold / Silver / Bronze), logo and website. |
| `GalleryImages` | Gallery images with caption, category and active flag. |
| `Programmes` | Community programmes with location, date info, status and interest count. |
| `Queries` | Contact form submissions with admin reply support. |
| `ProgrammeInterests` | Many-to-many link between `Users` and `Programmes`. |

---

## 5. Features & Modules

### 5.1 Public Website

- **Home** — Hero section, cause cards with live progress bars, stats counters, partner logos and upcoming programmes.
- **Causes** — Browse all active causes with goal and raised amounts.
- **Donate Now** — Multi-step donation form; supports anonymous and registered donations; generates a unique receipt number.
- **Gallery** — Categorised image gallery.
- **Programmes** — Community programme listings with "Register Interest".
- **Partners** — Gold / Silver / Bronze tier partner showcase.
- **Contact / Help** — Contact form with query submission.

### 5.2 User Dashboard

- User registration and login (ASP.NET Identity).
- View personal donation history with receipt numbers.
- Edit profile — update name, phone, address, city, occupation.
- View registered programme interests.

### 5.3 Admin Panel

- **Dashboard** — Total members, donations, amount raised and pending queries at a glance.
- **Members** — View all registered users, activate / deactivate accounts.
- **Donations** — View all donations and update status.
- **Causes** — Add, edit and delete causes; track fundraising progress.
- **NGOs** — Add and manage verified NGO partners.
- **Partners** — Manage sponsor / partner organisations with logo upload.
- **Gallery** — Upload and manage gallery images.
- **Programmes** — Create and manage community programmes.
- **Queries** — View and reply to contact form submissions; reply is sent to the user via email.

### 5.4 Email System

- Automated donation receipt emails sent via **Gmail SMTP** using **MailKit**.
- Email includes receipt number, cause name, amount (PKR), donor name and timestamp.
- Configured securely using a **Gmail App Password** (not the account password).

---

## 6. Installation & Setup

### 6.1 Prerequisites

- Visual Studio 2022 (with ASP.NET and web development workload)
- Microsoft SQL Server (Express or Developer edition)
- .NET 8.0 SDK

### 6.2 Setup Steps

**Step 1 — Open the project**

Open Visual Studio 2022 → `File → Open → Project/Solution` → select `GiveAID.csproj`.

**Step 2 — Restore NuGet packages**

Visual Studio restores packages automatically on build. Alternatively: right-click the solution → `Restore NuGet Packages`.

**Step 3 — Configure the database**

Open `appsettings.json` and verify the connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=GiveAIDDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

**Step 4 — Configure email**

Add your Gmail SMTP credentials to `appsettings.Development.json` (excluded from git):

```json
"EmailSettings": {
  "Host": "smtp.gmail.com",
  "Port": 587,
  "SenderEmail": "your-email@gmail.com",
  "SenderName": "Give-AID",
  "Password": "your-gmail-app-password"
}
```

> Use a [Gmail App Password](https://myaccount.google.com/apppasswords), not your account password.

**Step 5 — Run database migrations**

Open `Tools → NuGet Package Manager → Package Manager Console` and run:

```powershell
Update-Database
```

This creates all 11 tables and seeds 9 default causes.

**Step 6 — Run the application**

Press `F5` or click the **▶ GiveAID** button. The app seeds default roles (`Admin`, `User`) and an admin account on first run.

### 6.3 Default Admin Credentials

| Field | Value |
|---|---|
| Email | `admin@giveaid.org` |
| Password | `Admin@123` |
| Role | Admin |

---

## 7. Project Structure

```
GiveAID/
├── Controllers/
│   ├── AdminController.cs       # Admin panel — all management actions
│   ├── DonationController.cs    # Donate form & receipt flow
│   ├── HomeController.cs        # Public pages
│   └── UserController.cs        # Register, login, dashboard, profile
├── Data/
│   └── AppDbContext.cs          # EF Core DbContext + seeded causes
├── Migrations/                  # EF Core auto-generated migration files
├── Models/
│   ├── ApplicationUser.cs
│   ├── Cause.cs
│   ├── Donation.cs
│   ├── GalleryImage.cs
│   ├── NGO.cs
│   ├── Partner.cs
│   ├── Programme.cs
│   ├── ProgrammeInterest.cs
│   └── Query.cs
├── Services/
│   └── EmailService.cs          # MailKit SMTP email service
├── ViewModels/
│   ├── DonateVM.cs
│   ├── LoginVM.cs
│   └── RegisterVM.cs
├── Views/
│   ├── Admin/                   # Admin panel views
│   ├── Donation/                # Donate & ThankYou views
│   ├── Home/                    # Public site views
│   ├── User/                    # Login, Register, Dashboard views
│   └── Shared/
│       ├── _Layout.cshtml       # Public site layout
│       └── _AdminLayout.cshtml  # Admin panel layout
├── wwwroot/
│   ├── css/style.css
│   ├── js/main.js
│   └── images/                  # Uploaded gallery & partner logos
├── appsettings.json             # Base configuration (committed)
├── appsettings.Development.json # Local secrets — NOT committed
├── Program.cs                   # DI setup, middleware, role/admin seed
└── GiveAID.csproj
```

---

## 8. Testing

### 8.1 Manual Test Cases

| Test Case | Expected Result | Status |
|---|---|---|
| Admin login with correct credentials | Redirect to Admin Dashboard | ✅ Pass |
| Admin login with wrong password | Show error message | ✅ Pass |
| New user registration | Account created, redirected to dashboard | ✅ Pass |
| Make a donation (registered user) | Donation saved, receipt email sent | ✅ Pass |
| Make an anonymous donation | Donation saved without user link | ✅ Pass |
| Admin adds a new Cause | Cause appears on public site | ✅ Pass |
| Admin deactivates a user | User cannot log in | ✅ Pass |
| Contact form submission | Query appears in admin panel | ✅ Pass |
| Database migration | All 11 tables created successfully | ✅ Pass |
| Responsive layout on mobile | No horizontal scroll, readable layout | ✅ Pass |

---

## 9. Conclusion

Give-AID successfully delivers a fully functional, full-stack donation and NGO management platform built on ASP.NET Core 8.0 MVC. The project demonstrates:

- MVC architecture with clean separation of concerns
- Entity Framework Core Code-First database design and migrations
- ASP.NET Identity for secure authentication and role-based authorisation
- Dependency Injection and the Options pattern for clean configuration
- Email integration using MailKit and Gmail SMTP with App Passwords
- Responsive UI design using Bootstrap 5 and custom CSS

The platform is ready for real-world deployment and can be extended with features such as:

- Online payment integration (JazzCash / EasyPaisa)
- NGO self-registration workflows
- Mobile applications

---

*Give-AID | ADSE 3rd Semester | Aptech GDN | November 2026*

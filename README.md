# 🎓 EduMaster - Advanced Learning Management System (LMS)

> An Enterprise-Grade Backend API Solution for Modern Education, built with .NET 8 and Clean Architecture.

![.NET](https://img.shields.io/badge/.NET-8.0-512bd4?style=flat&logo=dotnet)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-green?style=flat)
![Integrations](https://img.shields.io/badge/Integrations-Zoom%20%7C%20Fawaterak-blue?style=flat)
![Database](https://img.shields.io/badge/Database-SQL%20Server-red?style=flat&logo=microsoftsqlserver)
![Status](https://img.shields.io/badge/Status-Completed-success)

---

## 📋 Table of Contents
* [General Info](#-general-info)
* [Screenshots (All 10 Modules)](#-screenshots-all-10-modules)
* [Features & Roles](#-features--roles)
* [Learning Outcomes](#-learning-outcomes)
* [System Architecture](#-system-architecture)
* [Dependencies](#-dependencies)
* [Installation](#-installation)
* [Usage](#-usage)

---

## 🧐 General Info
EduMaster is a comprehensive RESTful API designed to digitize and unify the complex ecosystem of online education. It acts as a centralized engine connecting Teachers, Students, and Administrators in a seamless, real-time environment.

Unlike basic CRUD APIs, EduMaster solves critical educational and operational problems:
1.  Scheduling Conflicts: A smart booking engine that checks teacher availability and specific date overrides before confirming private sessions.
2.  Fragmented Tools: Deep integration with Zoom API for live classes and Fawaterak for secure course enrollments.
3.  Assessment Bottlenecks: A dynamic exam engine featuring exam duplication, strict time validation, and instant auto-grading.

---

## 📸 Screenshots (All 10 Modules)

Here is a complete visual tour of all 10 API modules documented via Swagger:

### 🔐 1. Identity & Operations
| 1. Account Management | 2. Announcements & Overrides |
|:---:|:---:|
| JWT, Refresh Tokens, and OTP. | System alerts and schedule overrides. |
| ![Account](EduMaster.App/Screens/1.png) | ![Announcements](EduMaster.App/Screens/2.png) |

### 📚 2. Core Learning
| 3. Courses & Bookings | 4. Dashboard & Enrollment |
|:---:|:---:|
| Course lifecycle and private bookings. | Statistics and grade-level validation. |
| ![Courses](EduMaster.App/Screens/3.png) | ![Dashboard](EduMaster.App/Screens/4.png) |

### 📝 3. Assessments & Content
| 5. Exam Engine | 6. Lessons Management |
|:---:|:---:|
| Builder, duplication, and auto-grading. | Online/Offline hierarchical structures. |
| ![Exams](EduMaster.App/Screens/5.png) | ![Lessons](EduMaster.App/Screens/6.png) |

### 🔔 4. Engagement & Finance
| 7. Materials & Notifications | 8. Payments & Reviews |
|:---:|:---:|
| Secure files and SignalR hubs. | Fawaterak integration and feedback. |
| ![Materials](EduMaster.App/Screens/7.png) | ![Payments](EduMaster.App/Screens/8.png) |

### 👥 5. Users & Integrations
| 9. Student & Teacher Profiles | 10. Teacher Availability & Zoom |
|:---:|:---:|
| Identity separation and profiles. | Weekly schedules and OAuth2 meetings. |
| ![Profiles](EduMaster.App/Screens/9.png) | ![Zoom](EduMaster.App/Screens/10.png) |

---

## 🌟 Features & Roles

The system is engineered around Role-Based Access Control (RBAC):

### 1. 🛡️ Admin (System Overseer)
The orchestrator of the platform.
* System Moderation: Registers and verifies teacher accounts.
* Content Control: Hides or removes inappropriate reviews to maintain platform integrity.
* Global Monitoring: Tracks system-wide statistics and user growth.
* 🎥 Live Classes: Connect Zoom accounts and auto-generate meeting links directly from the system.
* 📝 Exam Management: Build complex exams, set timers, and utilize the "Duplicate Exam" feature.
* 🕒 Availability Engine: Define weekly working hours and specify exact "Time Off" overrides.

### 3. 👨‍🎓 Student (Learner)
* Smart Enrollment: System ensures the course matches the student's Grade Level before processing payment.
* Booking System: Book private slots safely with real-time conflict detection.
* Assessments: Take exams and receive instant results.
* Engagement: Receive real-time push notifications via SignalR for announcements.

---

## 🧠 Learning Outcomes
Building EduMaster required mastering advanced backend concepts:

1.  Clean Architecture (Onion): Strict separation of Core domain logic from Infrastructure and external dependencies.
2.  Design Patterns:
    * Specification Pattern: Decoupled complex LINQ queries (filtering, pagination, includes) to make repositories reusable and clean.
    * Unit of Work: Ensuring atomic database transactions.
3.  Advanced Integrations:
    * Implementing OAuth2 flows to securely connect and manage Zoom meetings.
    * Handling secure financial webhooks via Fawaterak.
4.  Real-Time WebSockets: Utilizing SignalR to push instant notifications for bookings and announcements without client polling.

---

## 🏗️ System Architecture

* Core Layer: Domain Entities, Enums, Interfaces, and Specifications.
* Repository Layer: Entity Framework Core implementations (IGenericRepository, UnitOfWork).
* Service Layer: Business logic, external API integrations, and AutoMapper configurations.
* API Layer (EduMaster.App): Controllers, Global Error Handling Middlewares, and SignalR Hubs.

---

## 📦 Dependencies
The project relies on these key NuGet packages:

* Microsoft.EntityFrameworkCore.SqlServer
* Microsoft.AspNetCore.Authentication.JwtBearer
* Microsoft.AspNetCore.SignalR
* AutoMapper.Extensions.Microsoft.DependencyInjection
* FluentValidation.AspNetCore
* MailKit (For OTP and Email integrations)

---

## 🛠️ Installation

Follow these steps to run the project locally:

1.  Clone the Repository:
   
    git clone [https://github.com/NaderRh/EduMaster.git](https://github.com/NaderRh/EduMaster.git)
    
2.  Configure Environment:
    Open appsettings.json in EduMaster.App and update the keys:
   
    "ConnectionStrings": {
      "DefaultConnection": "Server=.;Database=EduMasterDb;Trusted_Connection=True;TrustServerCertificate=True;"
    },
    "Zoom": { "ClientId": "...", "ClientSecret": "..." },
    "Fawaterak": { "ApiKey": "..." },
    "JWT": { "Key": "YOUR_SECRET_KEY" }
    
3.  Apply Migrations:
    Open the Package Manager Console in Visual Studio and run:
   
    Update-Database
    
4.  Run the Application:
    Press F5 or run:
   
    dotnet run --project EduMaster.App
    
---

## 📂 Assets
* Screenshots: Located in the EduMaster.App/Screens/ folder.
* Postman Collection: (Optional: Link to JSON if available).

---

## 🚀 Usage Scenario (The "Happy Path")

1.  Admin creates and verifies a new Teacher account.
2.  Teacher logs in, links their Zoom account via OAuth, and sets their weekly availability.
3.  Teacher creates a Course, adds lessons, builds an Exam, and publishes them.
4.  Student registers, verifies their email via OTP, and logs in.
5.  Student browses courses and pays for enrollment via Fawaterak.
6.  Student books a private 1-on-1 session based on the teacher's available slots.
7.  *System triggers a SignalR notification to the teacher about the new booking.*
8.  Student takes the exam and gets an auto-graded result instantly.

---
Developed with ❤️ by [Nader Rahoumah](https://github.com/NaderRh)

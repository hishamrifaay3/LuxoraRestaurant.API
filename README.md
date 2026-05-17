# 🍽️ Luxora - Enterprise Restaurant Management System & Operational Core


An advanced, production-ready RESTful Web API engineered from the ground up to orchestrate complex restaurant operations, financial matrix logging, and multi-tier organizational pipelines. Built using **.NET Core 10.0 Web API**, this enterprise core seamlessly unifies back-of-house commercial kitchen workflows with client-facing digital transaction layers.

---

## 📄 Executive Project Overview (TL;DR)
> **Luxora** is a high-performance, enterprise-grade restaurant orchestration engine designed to optimize food lifecycle delivery, financial analytics tracking, and strict administrative control. Powered by **Entity Framework Core**, it partitions backend business workflows into isolated operational views through highly granular, role-based security layers (`Admin`, `Cashier`, `User`). Featuring server-side multi-parameter query deferred execution, smart profile delta patching, and a strict perimeter firewall (CORS), the system minimizes database I/O latency while maximizing global transaction throughput.

---

## 🏗️ Architectural Design & System Topology

The system drops generic multi-layered boilerplate abstractions in favor of a high-efficiency, pragmatic backend model. Business validation logic resides natively within optimized controller frameworks interfacing directly with the `ApplicationDbContext` infrastructure.

### 1. Data Layer & Deferred Query Engine (Models & LINQ)
The relational schema maps perfectly to Microsoft SQL Server via Code-First migrations. The system leverages **Deferred Execution (`IQueryable`)**, ensuring that structural filters, complex substrings, and numerical boundaries are compiled incrementally and executed as a single optimized query at the database server level rather than flooding system memory.

### 2. Isolation of Concerns & Transaction Operations
Every continuous pipeline—from shopping cart array deserialization down to multi-table profile saves—is bounded within strict transactional boundaries to maintain strict atomic, consistent, isolated, and durable (ACID) compliance across database nodes.

---

## ⚡ In-Depth Technical Features & Implementations

### 🔐 Role-Based Access Control (RBAC) & Perimeter Hardening
The platform isolates corporate processes from external cross-site exploits using a multi-tier authorization matrix powered by **ASP.NET Core Identity** and **JSON Web Tokens (JWT)**:
* **The Status-Machine Protection Guard:** When a client initiates line-item modifications or quantity adjustments within an active order, the engine executes a rigid state evaluation loop. If the targeted order status has migrated past `Pending` (signaling that kitchen assembly or delivery dispatch has begun), the thread triggers an immediate `400 BadRequest` state, permanently blocking illegal mid-lifecycle modifications.
* **Safe Structural Re-calculation:** For authorized adjustments, the API wipes obsolete records safely via `RemoveRange`, re-validates the inbound DTO matrices directly against pricing master data, updates navigation property states, and rewrites the cumulative transaction sums atomically before committing to disk.

### 🔄 Smart Profile Delta Patching Engine
To streamline frontend integration and minimize payload friction, the user profile engine implements a safe, non-destructive state update mechanism:
* **Partial Updates (Delta Processing):** Inbound payloads are scanned sequentially. If optional parameters (such as `FullName`, `PhoneNumber`, or `Address`) contain values, they write to the tracking record. If a parameter arrives empty, null, or unmapped, the engine retains the existing database records intact, eliminating accidental data wiping.
* **Identity Sync & Cryptographic Hash:** When an email modification is introduced, the engine alters both the tracking column and the `UserName` token claim in a single step to prevent login locks. If password variables are present, they route automatically through an official `ResetPasswordAsync` loop, ensuring raw inputs are never exposed as plaintext.

### ⚡ One-Click Operational Reorder Engine
To deliver a smooth client user experience, the system features a structural cloning utility. After verifying resource security boundaries against token ownership claims (`UserId`), the endpoint instantly duplicates an historical item list matrix, maps up-to-date pricing boundaries, creates a tracking instance stamped as `Pending`, and saves it to the tracking ledger in a single transaction.

### 📊 Context-Isolated Dashboard Pipelines
The metrics calculation core splits analytics to match separate business roles:
- **Admin Analytics Engine:** Aggregates macro financial tracking metrics, exposing net total sales revenue margins and high-volume item velocities.
- **Cashier Real-Time Pipeline (`today-orders`):** An ultra-fast, performance-tuned view returning orders tracked **exclusively within the current 24-hour cycle**. It natively processes dynamic status variables to filter immediate kitchen pipelines, maximizing cashier throughput without polling historical logs.

---

## 🛠️ Complete Technology Stack & Ecosystem

### Backend Architecture & Tools
* **Framework:** `.NET 10.0 (C# 14)`
* **API Runtime Engine:** `ASP.NET Core Web API` (featuring advanced JSON serialization policies)
* **Identity & Token Security:** `Microsoft.AspNetCore.Identity.EntityFrameworkCore` & `System.IdentityModel.Tokens.Jwt`
* **ORM Infrastructure:** `Entity Framework Core 10.0` (utilizing Code-First data synchronization pipelines)
* **Database Host Engine:** `Microsoft SQL Server 2022 Enterprise / LocalDB`
* **Interactive Sandboxing:** `Swagger/OpenAPI UI Spec Engine`

---

## 🔒 Cross-Origin Network Hardening (CORS)

To defend against cross-site request forgery and unauthorized API hijacking, the codebase completely drops loose open configurations (`AllowAnyOrigin`). It enforces a strict **Strict Team Context Policy**, automatically filtering cross-origin metadata at the browser boundary layer.

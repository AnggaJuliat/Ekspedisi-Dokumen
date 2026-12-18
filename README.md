# Twinscorp Ekspedisi (Document & Package Expedition System)

An internal document & package delivery tracking system built with **ASP.NET MVC 5 (.NET Framework 4.7.2)**, **Entity Framework 6**, and **SQL Server**.

> **Portfolio / Demo Edition:** Corporate LDAP authentication and SMTP email notifications are abstracted behind a configurable `DemoMode` in `Web.config` so the application can be inspected and run locally without internal corporate servers.

---

## Key Features

- **Document & Package Order Tracking:** Create, dispatch, track, and confirm incoming/outgoing document and package deliveries with tracking numbers.
- **Courier & Sender/Receiver Management:** Manage couriers, companies, item categories, sub-categories, and delivery statuses.
- **Reporting & Dashboard:** Real-time order status overview and exportable delivery reports.
- **Role-Based Access Control (RBAC):** Dynamic menu permissions per user group, OWIN cookie authentication, and user management.
- **Email Notifications:** Configurable SMTP notification templates and CC routing (simulated in `DemoMode`).

---

## Workflow Overview

```mermaid
flowchart LR
    A["Create Delivery Order"] --> B["Assign Courier & Tracking No"]
    B --> C["In Transit / Dispatched"]
    C --> D["Received & Confirmed"]
    D --> E["Audit & Delivery Reports"]
```

---

## Tech Stack

- **Framework:** ASP.NET MVC 5 (.NET Framework 4.7.2), OWIN Security
- **Architecture:** Multi-layer (`TwinscorpEkspedisi`, `.Data`, `.Models`, `.Repository`)
- **Database:** SQL Server (Entity Framework 6 + Stored Procedures in `SQL Query/`)
- **Frontend:** Razor Views, Bootstrap, DataTables, jQuery

---

## Getting Started (Local Demo)

### Prerequisites
- Windows with **Visual Studio 2022** (or **ASP.NET and web development** workload + IIS Express)
- SQL Server / SQL Server Express LocalDB

### Setup
1. Open `TwinscorpEkspedisi.sln` in Visual Studio 2022.
2. Restore NuGet packages (if `packages/` is not present).
3. Update `connectionStrings` in `TwinscorpEkspedisi/Web.config` (see `Web.Example.config`) to point to your local SQL Server database and run any stored procedures in `TwinscorpEkspedisi/SQL Query/`.
4. Keep `DemoMode` set to `"true"` in `<appSettings>` to bypass corporate LDAP and SMTP (`Demo123!` for LDAP demo users).
5. Press **F5** (IIS Express) to run.

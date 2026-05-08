# Pharmacy Management System with AI (ASP.NET Core)

## 1. Project Overview
A complete, enterprise-level Pharmacy Management System built with Clean Architecture, featuring AI-powered drug validation and real-time monitoring.

## 2. Key Features
- **AI-Powered Safety**: Automatic detection of forbidden ingredients during medicine registration.
- **Smart Search**: Advanced medicine discovery by name, component, or category.
- **Inventory Management**: Detailed stock tracking for pharmacies with price and quantity control.
- **Admin Dashboard**: Visual analytics for total drugs, pharmacies, forbidden substances, and expiration risks.
- **Real-time Alerts**: SignalR-powered notifications for expiring medicines and low stock.
- **REST API**: Full integration support via JSON endpoints.

## 3. Architecture Layers
- **Domain**: Entities and core repository interfaces.
- **Application**: Data transfer objects and business logic.
- **Infrastructure**: Data access (EF Core), AI Analysis Service, and SignalR Hubs.
- **Web**: Professional MVC interface with modern styling (Bootstrap + Icons).
- **API**: Modular REST controllers for third-party integrations.

## 4. System Roles
- **Admin**: Full system audit, analytics monitoring, and user/pharmacy management.
- **Pharmacy Manager**: Inventory updates, pricing, and handling expiration alerts.
- **Company Manager**: Registering medicines and managing drug specifications.
- **Public User**: Browsing medicines and therapeutic alternatives.

## 5. REST API Endpoints
- `GET /api/drugs`: List all medicines.
- `GET /api/drugs/search?q={query}`: Smart search for medicines.
- `GET /api/drugs/{id}`: Detailed drug information.
- `GET /api/companies`: List pharmaceutical companies.
- `GET /api/pharmacies`: List registered pharmacies.

## 6. Setup Instructions
1. Ensure SQL Server (LocalDB) is installed.
2. Check `PharmacySystem.Web/appsettings.json` for the connection string.
3. Run `dotnet ef migrations add InitialCreate --project PharmacySystem.Infrastructure --startup-project PharmacySystem.Web --output-dir Data\Migrations`
4. Run `dotnet ef database update --project PharmacySystem.Infrastructure --startup-project PharmacySystem.Web`
5. Start the system: `dotnet run --project PharmacySystem.Web`

---
Build: 2026.03.09 | Architecture: Clean 1.0

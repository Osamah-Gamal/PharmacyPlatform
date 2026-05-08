# Pharmacy Management System: Technical Documentation

## 1. System Overview
An enterprise-grade Pharmacy Management System built with .NET 8, featuring AI-based drug validation, real-time notifications, and Clean Architecture.

## 2. Architecture
- **Layered approach**: Domain, Application, Infrastructure, Web, API.
- **Patterns**: Repository, Unit of Work, Service Layer.
- **Security**: ASP.NET Identity + JWT (API).

## 3. Database Schema
- **Entities**: Drugs, Companies, Pharmacies, Inventory, AuditLogs, ForbiddenIngredients.
- **Relationships**: One-to-Many (Company-Drugs), Many-to-Many (implicit via Inventory).

## 4. AI & Safety
- **DrugAIService**: Scans drug components against a forbidden database before allowing inventory entry.

## 5. API Documentation
- `GET /api/drugs`: List all medicines.
- `SEARCH /api/drugs/search?q={query}`: Advanced search engine.

## 6. Installation
1. Run `Full_Database_Script.sql` in SSMS.
2. Update `appsettings.json` connection string.
3. `dotnet run` from PharmacySystem.Web.

---
*Enterprise Solutions by Antigravity AI*


🚚 Enterprise Delivery System

A scalable, production-ready backend for a delivery platform built with ASP.NET Core 8 and Clean Architecture.


🏗️ Architecture

The solution follows Clean Architecture with clear separation of concerns across 6 projects:

DeliverySystem/
├── Delivery.Api             → Controllers, Entry Point
├── Delivery.Application     → Use Cases, Commands, Handlers, Interfaces
├── Delivery.Domain          → Entities, Enums, Business Rules
├── Delivery.Infrastructure  → EF Core, Repositories, Payment Gateways
├── Delivery.Identity        → Authentication & Authorization
└── Delivery.Dtos            → Data Transfer Objects


✨ Features


Order Management — Create, track, and manage delivery orders
Delivery Agent Assignment — Assign agents to orders dynamically
Pricing Engine — Calculate order prices per emirate with admin controls
Payment Integration — Stripe, Apple Pay, Google Pay via Factory Pattern
Role-Based Access Control — Client, Delivery Agent, Admin roles
JWT Authentication — Secure API access via ASP.NET Identity
CQRS Pattern — Commands and Handlers via MediatR



🛠️ Tech Stack

LayerTechnologyFrameworkASP.NET Core 8ORMEntity Framework CoreDatabaseSQL ServerAuthJWT + ASP.NET IdentityPatternsClean Architecture, CQRS, Repository Pattern, Factory PatternLibrariesMediatR, AutoMapper


📁 Key Modules

Application Layer


AssignDeliveryAgent — Command + Handler for agent assignment
CreateOrder — Order creation use case
CalculatePrice — Pricing logic per emirate
CreatePayment — Payment processing use case
UpdateEmiratePricing — Admin pricing management


Domain Layer

Entities: Client, Company, DeliveryAgent, Emirate, Message, Order, Payment, User

Enums: OrderStatus, OrderType, PaymentProvider, PaymentStatus, UserRole

Infrastructure Layer


Repositories: OrderRepository, DeliveryAgentRepository, EmirateRepository
Payments: StripePaymentGateway, ApplePayGateway, GooglePayGateway
Persistence: EF Core DbContext + Fluent API Configurations



🚀 Getting Started

Prerequisites


.NET 8 SDK
SQL Server
Visual Studio 2022 or VS Code


Setup

bash# Clone the repo
cd DeliverySystem

# Update connection string in appsettings.json
# "ConnectionStrings": { "DefaultConnection": "your-connection-string" }

# Apply migrations
dotnet ef database update --project Delivery.Infrastructure --startup-project Delivery.Api

# Run
dotnet run --project Delivery.Api


📌 API Endpoints

ControllerDescriptionOrdersControllerCore order operationsClientOrdersControllerClient-specific order actionsAdminOrdersControllerAdmin order managementAdminPricingControllerManage emirate pricing


👤 Author

Youssef Mohamed El-Tonse
# Abdullah's Web Application — Full-Stack E-Commerce Platform

A full-stack e-commerce web application built with **ASP.NET Core MVC & Web API (.NET 10)**, **React**, **TypeScript**, and **Azure SQL Database**, deployed live on **Microsoft Azure App Service**.

🔗 **Live Demo:** [https://aaa-befscqhadqabgufm.indiasouthcentral-01.azurewebsites.net](https://aaa-befscqhadqabgufm.indiasouthcentral-01.azurewebsites.net)

---

## ✨ Key Features

* **Dual-Role Account Registration (Buyer & Seller):** Dynamic account creation flow featuring smooth CSS keyframe animations and conditional form validation (requiring a `StoreName` exclusively for Seller accounts).
* **Real-Time Username Availability REST API:** Dedicated `[ApiController]` endpoint (`GET /api/customers/check-username`) paired with asynchronous `fetch()` validation on the registration form to verify username availability against Azure SQL without page reloads.
* **Modern Authentication UI:** Custom React + TypeScript login interface (`LoginForm.tsx`) styled with a responsive "Tidal Glass" glassmorphism design, password visibility toggle, and anti-forgery token protection.
* **Cloud Database Persistence:** Full CRUD integration with Azure SQL Database via Entity Framework Core (`AppDbContext`), storing and validating customer profiles and account types.
* **Automated Email Notifications:** Integrated SMTP email delivery using MailKit with externalized credentials.
* **Zero-Secret Source Control:** Sensitive connection strings and SMTP credentials are completely isolated from source code using **.NET User Secrets** locally and **Azure App Service Environment Variables** in production.

---

## 🛠️ Tech Stack

* **Backend:** ASP.NET Core MVC & RESTful Web API (`[ApiController]`), .NET 10, C#, Entity Framework Core, MailKit
* **Frontend:** React, TypeScript, Vite, Razor Views (`.cshtml`), Bootstrap 5, HTML5, CSS3, JavaScript (`fetch` API)
* **Database:** Azure SQL Database
* **Cloud & DevOps:** Microsoft Azure App Service (Linux), Azure Cloud Shell, Azure CLI, Microsoft Entra ID (`Azure.Identity` / `Azure.Identity.Broker`)
* **Tools & Version Control:** Visual Studio Code (macOS), Git, GitHub

---

## 🔌 REST API Endpoints

| Method | Endpoint | Description | Responses |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/customers/check-username?username={value}` | Asynchronously checks if a username is available in Azure SQL before form submission. | `200 OK` (`{"username": "...", "available": true}`), `400 Bad Request` |

---

## 🏗️ Project Architecture

```text
WebApplicationOne/
├── Controllers/
│   ├── HomeController.cs            # Handles MVC routing, login validation, account creation, and SMTP emails
│   └── CustomersApiController.cs    # REST API ([ApiController]) for real-time username availability checks
├── Data/
│   └── AppDbContext.cs              # Entity Framework Core database context
├── Models/
│   └── CustomerModel.cs             # Data annotations & schema for Buyer/Seller accounts
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml             # Landing page
│   │   ├── Login.cshtml             # Hosts the React login root & anti-forgery tokens
│   │   └── Create.cshtml            # Animated Buyer/Seller registration view with live API username check
│   └── Shared/
│       └── _Layout.cshtml           # Shared layout & Tidal Glass styling
├── ClientApp/                       # React + TypeScript + Vite frontend components
├── appsettings.json                 # Clean configuration template (no secrets committed)
└── Program.cs                       # Service registration, EF Core setup, and middleware pipeline
```

---

## 🚀 Running Locally

### Prerequisites
* [.NET 10 SDK](https://microsoft.com)
* [Node.js](https://nodejs.org) (for building React/TypeScript assets)
* Access to an Azure SQL Database (or local SQL Server instance)

### Setup Steps
1. **Clone the repository:**
   ```bash
   git clone https://github.com/DevAbdullah783/Ecommerce-ASP.NET-C--MVC-React.Js.git
   cd Ecommerce-ASP.NET-C--MVC-React.Js/WebApplicationOne
   ```

2. **Configure local secrets using .NET User Secrets:**
   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_AZURE_SQL_CONNECTION_STRING"
   dotnet user-secrets set "EmailSettings:AppPassword" "YOUR_SMTP_APP_PASSWORD"
   ```

3. **Run the application:**
   ```bash
   dotnet run
   ```
   Open `http://localhost:5267` in your browser.

---

## 🔒 Security Practices

* **Passwordless / Token-Based Database Auth:** Uses Microsoft Entra ID (`Azure.Identity`) in production and interactive Entra authentication during local development.
* **Environment-Based Configuration:** Production secrets are injected at runtime via Azure App Service Application Settings configured through Azure Cloud Shell.
* **CSRF Protection:** All form submissions are secured with ASP.NET Core `[ValidateAntiForgeryToken]` attributes.

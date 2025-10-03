# Todo Application

## Pregled projekta

Ovo je edukativna aplikacija za upravljanje zadacima (Todo app) koja koristi **React + TypeScript** za frontend i **.NET 8** za backend. Aplikacija demonstrira moderne pristupe u razvoju, uključujući:

- CQRS + MediatR pattern u backendu  
- SignalR za real-time obaveštavanje  
- JWT + refresh token authentication  
- MobX i Zustand za state management na frontend-u  
- Formik + Yup za validaciju formi  
- Background jobs sa Hangfire i WorkerService  
- Future improvements: React Query za fetching i caching podataka  

Cilj je pružiti brz, interaktivan i edukativan sistem za upravljanje zadacima.

---

## Arhitektura

### Backend (.NET 8)

**Layers / Modules:**

- **API:** REST endpoints za autentifikaciju, Todo items i SignalR hub  
- **Application:** CQRS + MediatR i poslovna logika  
- **Persistence:** Entity Framework Core za pristup bazi  
- **Infrastructure:** servisi za SignalR, email, token handling, background jobs  
- **Domain:** entiteti i osnovna pravila poslovanja  

**Ključne odluke:**

- CQRS + MediatR: jasna separacija komandi i upita  
- JWT + Refresh tokens: osigurava sigurnu autentifikaciju  
- SignalR: push notifikacije kada se Todo item menja  
- Background jobs: Hangfire sa recurring job-ovima i WorkerService za periodične zadatke  
- Global error handling i validacija  
- OpenAPI generator za frontend integraciju  

**Kompromisi:**

- Direktna implementacija CQRS povećava kompleksnost, ali omogućava skalabilnost  
- SignalR koristi token-based autentifikaciju što zahteva dodatnu logiku  
- Background jobs zahtevaju WorkerService i Hangfire konfiguraciju  

---

### Frontend (React + TypeScript)

**Ključni delovi:**

- **State management:** MobX za lokalno stanje + Zustand za dodatne store-ove  
- **UI Library:** MUI (Material UI)  
- **Routing:** React Router v6  
- **SignalR integration:** koristi env var za hub URL i token iz userStore  
- **Form validation:** Formik + Yup  
- **Authentication:** JWT + refresh token flow  
- **Toast notifications:** React Toastify za obaveštenja  

**Kompromisi:**

- MobX olakšava lokalno stanje, ali može biti teže za debugging u velikim aplikacijama  
- Real-time SignalR push se oslanja na backend token, što zahteva pažljivo upravljanje login/logout  
- React Query nije implementiran zbog ograničenog vremena (future improvement)  

---

## Setup i pokretanje

### Prerequisites

- Node.js >= 18.x  
- npm ili yarn  
- .NET 8 SDK  
- SQL Server ili bilo koja podržana baza  

---

### Backend

1. Clone repo i uđi u backend folder:  
```bash
cd backend
Kreiraj appsettings.json sa konekcijom na bazu i JWT podešavanjima:
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ToDoDiligenttDb;Trusted_Connection=True;TrustServerCertificate=True",
    "HangfireConnection": "Server=.;Database=ToDoDiligentHangfireDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "AllowedHosts": "*",
  "TokenKey": "super secret key JAFLFKAJSLFKJASLKFALSKJFKLASJFLKJASKLFJAKLSJFLAJSKLFJASKLFJALKSFJAKLSFKJLAFSFMSLKLČFS"
}
Kreiraj appsettings.json i u WorkerService folderu:
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ToDoDiligentDb;Trusted_Connection=True;TrustServerCertificate=True",
    "HangfireConnection": "Server=.;Database=ToDoDiligentHangfireDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
Pokreni migracije i seed podatke (ako ih ima):
Add-Migration Initial
Update-Database
Backend će biti dostupan na https://localhost:7069.

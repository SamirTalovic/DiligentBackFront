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
```
2. Kreiraj appsettings.json sa konekcijom na bazu i JWT podešavanjima:
```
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
```
3. Kreiraj appsettings.json i u WorkerService folderu:
```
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
```
4.Pokreni migracije i seed podatke (ako ih ima):
```
Add-Migration Initial
Update-Database
```
5. Backend se pokrece uz pomoc konfiguracije na visual studio tako sto se Api file i Working service pokrecu odjednom
Backend će biti dostupan na https://localhost:7069.

### Frontend
1. Frontend se nalazi na root projeta
2. Instaliraj zavistnosti
```
npm install
```
3. Kreiraj .env fajl u root-u frontend-a:
```
VITE_API_URL=https://localhost:7069/api
VITE_SOCKET_APP_API_URL=https://localhost:7069
```
4. Pokreni frontend:
```
vite
```
Frontend će biti dostupan na http://localhost:5173 (default Vite port).
## Pokretanje u razvoju

Pokreni backend i frontend simultano

Login sa inicijalnim korisnikom (ili kreiraj novog)

SignalR automatski povezuje hub i push-uje promene zadataka u real-time

Frontend redirect i toast notifications kada korisnik nije autorizovan

Refresh token flow: frontend automatski pokušava refresh kada JWT istekne

## Key Notes
SignalR Hub: koristi token iz frontend store-a. Ako korisnik nije login-ovan, veza neće biti kreirana

CORS: backend mora dozvoliti origin frontend-a (http://localhost:5173) sa AllowCredentials()

Background jobs: Hangfire recurring jobs i WorkerService izvršavaju periodične zadatke

Global error handling i validacija: backend validacija, frontend Formik + Yup

OpenAPI generator: olakšava integraciju API-ja na frontend

Zustand i MobX: kombinacija za upravljanje lokalnim i globalnim state-om

Toast notifications: React Toastify za obaveštenja o session expire, CRUD akcijama i greškama
## Future Improvements
Implementacija React Query za optimizaciju fetching-a i caching podataka

Jedinično i integraciono testiranje frontend-a i backend-a

Dokerizacija i docker compose

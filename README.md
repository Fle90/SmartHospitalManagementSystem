# Smart Hospital Management System

Back-end REST API for a hospital: appointments, prescriptions, lab tests, insurance, billing and payments. Built with ASP.NET Core and SQL Server.

This was my graduation project at Al-Mughtarebeen University. I worked on the back end (APIs, business logic and database). My teammates built the front end, which is not part of this repository.

## Features

- **Accounts and roles:** JWT authentication with ASP.NET Core Identity. Six roles: Admin, Manager, Doctor, Patient, Pharmacist and Lab Technician. Email confirmation and password reset.
- **Appointments:** 30-minute slots checked against the doctor's schedule. A patient can pick a time or get the first free slot in the next 14 days.
- **Billing and insurance:** each insurance plan has its own coverage percentage for appointments, lab tests and medication. Lab tests and drugs are added to the appointment's invoice.
- **Payments:** cash or a simulated bank card. Cancelling a paid appointment records a refund.
- **Prescriptions and pharmacy:** drug catalog, stock levels and dispensing.
- **Laboratory:** test catalog, orders and results (numeric, text or file).
- **Notifications:** in-app notifications and a cancellation email.
- **Symptom assistant:** suggests a medical specialization from the patient's described symptoms, using a model hosted on Groq.

## How a visit works

1. The patient books an appointment. It starts as `Pending` and an invoice is created with the insurance discount applied.
2. The patient pays the invoice and the appointment becomes `Scheduled`.
3. The doctor can order lab tests and write a prescription. Their cost goes on an invoice.
4. After payment, the lab can upload results and the pharmacist can dispense the drugs.
5. The doctor completes the appointment with notes.

## Tech stack

.NET 10, ASP.NET Core Web API, Entity Framework Core 10, SQL Server, ASP.NET Core Identity, JWT, AutoMapper, Swagger.

## Project structure

| Project | Contents |
|---|---|
| `SmartHospital` | Controllers, startup, error handling middleware, data seeding |
| `SmartHospitalSystem.Services` | Business logic and AutoMapper profiles |
| `SmartHospitalSystem.Infrastructure` | `DbContext`, entity configurations, migrations, generic repository |
| `SmartHospitalSystem.Core` | Entities, enums, DTOs and interfaces |

## Getting started

You need the .NET 10 SDK and a SQL Server instance.

**1. Create the settings file**

```bash
cp SmartHospital/appsettings.Example.json SmartHospital/appsettings.json
```

Then edit `SmartHospital/appsettings.json`:

| Setting | Purpose |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `JwtSettings:Key` | Signing key, a long random string (required) |
| `SeedSettings:Password` | Password for the demo accounts. At least 6 characters with upper case, lower case and a digit. Leave empty to skip demo users and appointments |
| `EmailSettings` | SMTP account used for confirmation and reset emails |
| `AiSettings:GroqApiKey` | Needed only for the symptom assistant |
| `FrontendUrl` | Allowed CORS origin and base address for email links |

`appsettings.json` is ignored by Git. Keep real secrets out of the repository.

**2. Create the database and run**

```bash
cd SmartHospital
dotnet tool restore
dotnet ef database update --project ../SmartHospitalSystem.Infrastructure --startup-project .
dotnet run
```

With `EnableSwaggerInProduction` set to `true` (the default in the example file), Swagger UI is at `/swagger` on the address printed in the console.

**3. Sign in**

If you set `SeedSettings:Password`, these demo accounts are created with it: `admin@hospital.com`, `manager@hospital.com`, `pharmacist@hospital.com`, `labtech@hospital.com` and `patient1@hospital.com`.

Send `POST /api/Register/Login`, then pass the returned token as `Authorization: Bearer <token>` (for example in Postman).

## API overview

| Route | Area |
|---|---|
| `/api/Register` | Login, registration, passwords, roles |
| `/api/Appointment` | Booking, cancelling, completing, medical history |
| `/api/Doctor`, `/api/DoctorSchedule` | Doctor profiles and working hours |
| `/api/Patient` | Patient profiles and insurance |
| `/api/Invoice`, `/api/Payment`, `/api/Banks` | Billing and payments |
| `/api/Prescription` | Prescriptions and drug catalog |
| `/api/TestCatalog`, `/api/TestOrder` | Lab tests, orders and results |
| `/api/Notification` | User notifications |
| `/api/Chatbot` | Symptom assistant |

## Known limitations

- Payments are simulated. There is no real payment gateway, and demo cards are not linked to users.
- Choosing cash marks an invoice as paid without confirmation from a cashier.
- Unpaid appointments are not cancelled automatically yet.
- Uploaded lab result files are served as static files without an authorization check.
- Patients can attach an insurance plan to their account without verification.
- Dispensing does not track how much of a prescribed quantity was already given.
- There are no automated tests yet.

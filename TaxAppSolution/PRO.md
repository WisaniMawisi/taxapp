"# TaxApp – Product Requirements Document

## Original problem statement
A full-stack tax tracking app with:
- MAUI mobile app for camera-based slip/receipt scanning
- Blazor web app for manual entry + PDF/image upload
- ASP.NET Core API with Tax Engine, OCR service, file storage
- SQL Server backend
- Clean-architecture solution structure (Domain / Application / Infrastructure / API / Shared / Blazor / MAUI)

## User personas
- Individual freelancer / salaried earner who wants to track PAYE, income and deductible expenses
- Mobile-first user who photographs receipts on the go
- Desktop user who uploads PDF/scanned slips and enters data manually

## Tech stack (user choice 1.b)
- **.NET 8** solution (MAUI + Blazor Server + ASP.NET Core API + EF Core 8 + SQL Server)
- Code-generation only — not runnable in this container; user opens in Visual Studio 2022

## Integrations
- **Google Gemini Vision** (`gemini-2.0-flash`, REST `generateContent`) — OCR on receipts, returns structured JSON `{amount, date, vendor, raw_text}`. User supplies their own key from <https://aistudio.google.com/apikey>.
- **JWT** auth + **Google OAuth** ID-token verification via `Google.Apis.Auth`

## Architecture
```
TaxApp.Domain   ← entities (User, MonthlyRecord, Expense, Slip)
TaxApp.Shared   ← DTOs
TaxApp.Application ← services + interfaces + tax engine (configurable brackets)
TaxApp.Infrastructure ← EF Core SQL Server, Gemini OCR, file storage, Auth (BCrypt + JWT + Google)
TaxApp.API      ← Controllers (Auth, Income, Tax, Expenses, Slips) + Swagger + JWT bearer
TaxApp.Blazor   ← Server pages (Login, Register, Dashboard, UploadSlip, Expenses, TaxSummary)
TaxApp.MAUI     ← Pages (Login, Dashboard, ScanSlip, Summary) + Camera/Api/Upload services
```

## What's implemented (Jan 2026)
- [x] **Phase 1**: income + tax paid per month, annual calculation, configurable tax brackets (default: SA SARS 2024/2025 PAYE)
- [x] **Phase 2**: manual expenses (create/edit/delete), expenses reduce taxable income
- [x] **Phase 3**: slip upload (image/PDF) + Gemini OCR + auto-Expense creation
- [x] Slip files stored on disk under `/storage/slips/{userId}/`; original always kept
- [x] OCR results editable via Expenses page
- [x] JWT auth (register/login)
- [x] Google Sign-In (server-side ID token validation)
- [x] Per-user data isolation in every service
- [x] Swagger at `/swagger`
- [x] Blazor dashboard with stat cards, forms and tables (dark theme, data-testid on every control)
- [x] MAUI mobile with camera capture (`MediaPicker`) + OCR pipeline

## Repo layout (in this workspace)
`/app/TaxAppSolution/` — full solution, 77 files, ready to open in Visual Studio 2022

## Prioritized backlog
**P1**
- Complete Blazor client-side Google Sign-In button → POST `idToken` to `/api/auth/google`
- Add EF Core initial migration files (currently relies on `Database.Migrate()` auto-create)
- Add editing UI on Expenses page (amount/category after OCR)

**P2**
- Export tax summary as PDF
- Import CSV bank statements to pre-fill expenses
- Multi-year comparison chart
- Push notifications on large expenses

**P3**
- Multi-currency support beyond `Tax.Currency` metadata
- Offline mode for MAUI with sync queue
- Sharing/co-owner mode (couples filing jointly)

## Key setup steps for the user
1. Install .NET 8 SDK + SQL Server LocalDB + Visual Studio 2022
2. Edit `src/TaxApp.API/appsettings.json`:
   - `Jwt:Secret` → 32+ char random string
   - `Gemini:ApiKey` → from Google AI Studio
   - `Google:ClientId` → from Google Cloud Console
3. `dotnet restore` → `dotnet build` → `dotnet ef database update -p src/TaxApp.Infrastructure -s src/TaxApp.API`
4. Run `TaxApp.API` (port 7001) and either `TaxApp.Blazor` (port 7010) or `TaxApp.MAUI` on emulator

## Known non-runnable notes
This solution targets Windows + SQL Server + MAUI — **NOT runnable in this Linux container**. All code was statically generated; the user must compile and run locally. No automated testing was performed because `.NET MAUI` cannot build here.
"
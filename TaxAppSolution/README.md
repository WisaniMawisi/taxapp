"# TaxApp — Full .NET 8 Solution

A production-ready tax tracking app with:
- 📱 **MAUI** mobile app — camera-based receipt scanning
- 🌐 **Blazor Server** web dashboard — manual entry + PDF/image upload
- 🧠 **ASP.NET Core API** — tax engine + OCR + file storage
- 🧾 **Google Gemini Vision** — OCR on receipts (returns structured JSON)
- 🗄️ **SQL Server** (via EF Core 8) — persistence
- 🔐 **JWT auth** with optional **Google Sign-In**

---

## 📁 Solution layout

```
TaxAppSolution/
├── TaxAppSolution.sln
├── src/
│   ├── TaxApp.Domain/          — entities (User, MonthlyRecord, Expense, Slip)
│   ├── TaxApp.Shared/          — DTOs shared by API + clients
│   ├── TaxApp.Application/     — services, interfaces, tax engine (SA PAYE default)
│   ├── TaxApp.Infrastructure/  — EF Core DbContext, Gemini OCR, file storage, Auth
│   ├── TaxApp.API/             — ASP.NET Core controllers + Swagger
│   ├── TaxApp.Blazor/          — Blazor Server web UI
│   └── TaxApp.MAUI/            — iOS / Android / Windows / Mac mobile app
└── storage/slips/              — uploaded receipts (on disk)
```

---

## ✅ Prerequisites

1. **.NET 8 SDK** → <https://dotnet.microsoft.com/download>
2. **SQL Server** — `LocalDB` (installed with Visual Studio) is fine for dev
3. **Visual Studio 2022 17.8+** (recommended) with these workloads:
   - ASP.NET and web development
   - .NET Multi-platform App UI development
4. **Android emulator / iOS simulator** for mobile (optional for web-only use)

---

## 🔑 API Keys you need

| Key | Where to get it | Required for |
|-----|-----------------|--------------|
| **Gemini API key** | <https://aistudio.google.com/apikey> | Receipt OCR |
| **Google OAuth Client ID** | <https://console.cloud.google.com> → APIs & Services → Credentials → OAuth 2.0 Client ID (Web) | Google Sign-In |

### Where to put them
Edit **`src/TaxApp.API/appsettings.json`**:

```json
\"Jwt\": {
  \"Secret\": \"REPLACE_WITH_32+_CHAR_RANDOM_STRING\"
},
\"Gemini\": {
  \"ApiKey\": \"YOUR_GEMINI_API_KEY\"
},
\"Google\": {
  \"ClientId\": \"YOUR_GOOGLE_OAUTH_CLIENT_ID.apps.googleusercontent.com\"
}
```

Also update the same **`ClientId`** in `src/TaxApp.Blazor/Pages/Login.razor`.

> 💡 For production use **User Secrets** or environment variables instead of `appsettings.json`.

---

## 🚀 First-run setup

```bash
# 1) Restore & build everything
cd TaxAppSolution
dotnet restore
dotnet build

# 2) Create the database (EF Core migrations)
cd src/TaxApp.API
dotnet tool install --global dotnet-ef          # if you don't have it
dotnet ef migrations add Init -p ../TaxApp.Infrastructure -s .
dotnet ef database update -p ../TaxApp.Infrastructure -s .
```

> The API `Program.cs` also calls `Database.Migrate()` at startup, so the DB is auto-created if you forget step 2.

---

## ▶️ Running the apps

### API
```bash
cd src/TaxApp.API
dotnet run
```
Opens Swagger at <https://localhost:7001/swagger>.

### Blazor web
```bash
cd src/TaxApp.Blazor
dotnet run
```
Opens at <https://localhost:7010>.

### MAUI mobile
Open the solution in Visual Studio 2022, select `TaxApp.MAUI` as the startup project, pick **Android Emulator** (or iOS/Windows), and press F5.

> The mobile app points at `https://10.0.2.2:7001` on Android (emulator-to-host) and `https://localhost:7001` everywhere else — adjust `ApiService.BaseUrl` if you deploy to a real server.

---

## 🧾 Tax engine

Default brackets in `appsettings.json` are **South Africa SARS PAYE 2024/2025**. To use any other country, just replace the `Tax` section:

```json
\"Tax\": {
  \"Country\": \"US\",
  \"Currency\": \"USD\",
  \"PrimaryRebate\": 0,
  \"TaxThreshold\": 0,
  \"Brackets\": [
    { \"Over\": 0,     \"UpTo\": 11600,  \"BaseTax\": 0,     \"RatePercent\": 10 },
    { \"Over\": 11600, \"UpTo\": 47150,  \"BaseTax\": 1160,  \"RatePercent\": 12 },
    ...
  ]
}
```

The engine:
1. Finds the bracket where annual taxable income falls (`Over < income ≤ UpTo`, `UpTo=0` means infinity)
2. `tax = BaseTax + (income − Over) × RatePercent / 100`
3. Subtracts `PrimaryRebate`
4. Returns 0 if income ≤ `TaxThreshold`

---

## 🔌 API Endpoints (all `/api/...` under Swagger)

### Auth
| Method | Path | Body | Purpose |
|---|---|---|---|
| POST | `/api/auth/register` | `{email, password, fullName}` | Create account |
| POST | `/api/auth/login` | `{email, password}` | Login |
| POST | `/api/auth/google` | `{idToken}` | Google sign-in (verifies ID token server-side) |

### Income
- `POST /api/income` — upsert `{month, year, income, taxPaid}`
- `GET  /api/income?year=2025`
- `GET  /api/income/{year}/{month}`
- `DELETE /api/income/{id}`

### Expenses
- `POST /api/expenses` — create manual expense
- `PUT /api/expenses/{id}` — edit
- `DELETE /api/expenses/{id}`
- `GET /api/expenses?year=&month=`

### Slips & OCR 🔥
- `POST /api/slips` — multipart upload ONLY (no OCR)
- `POST /api/slips/scan` — **upload + OCR + auto-create expense** (the magic endpoint)
- `POST /api/slips/{id}/process` — re-run OCR on an existing slip
- `GET  /api/slips` — list all slips for current user
- `GET  /api/slips/{id}/file` — download original image/PDF

### Tax
- `GET /api/tax/summary/{year}` — returns totals, taxable income, estimated annual tax, refund/owed, monthly breakdown
- `GET /api/tax/estimate/monthly?monthlyIncome=…`
- `GET /api/tax/estimate/annual?taxableIncome=…`

---

## 🧠 How the OCR pipeline works

```
MAUI camera / Blazor file input
          │ multipart POST /api/slips/scan
          ▼
SlipsController.Scan()
  1. FileStorageService saves the raw file to /storage/slips/{userId}/yyyyMMdd_{guid}.ext
  2. Slip row created (Processed=false)
  3. GeminiOcrService.ExtractAsync():
       - base64-encodes image
       - calls https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash:generateContent
       - prompt asks for JSON {amount, date, vendor, raw_text}
       - parses with tolerance (markdown fences, locale numbers)
  4. Slip row updated with extracted data
  5. An Expense row is created (Source=OCR, Category=Other)
          ▼
Returns ExpenseDto → user can edit amount/category in UI
```

---

## ✍️ Design decisions (from the spec)

- ✅ Original images are always kept (audit, re-OCR, trust)
- ✅ OCR errors are editable — the Expenses page lets users correct amount/category
- ✅ Categories: `Transport`, `Medical`, `Education`, `Business`, `Other`
- ✅ Clean Architecture layers: Domain ← Application ← Infrastructure ← API
- ✅ Per-user data isolation enforced in every service (uses `CurrentUserId` from JWT)

---

## 🔮 MVP phases implemented

- **Phase 1**: income + tax paid per month, annual calculation ✔
- **Phase 2**: manual expenses, tax-adjusted calculation ✔
- **Phase 3**: slip upload + Gemini OCR + auto-expense creation ✔

---

## 🛠️ Troubleshooting

| Problem | Fix |
|---|---|
| `SqlException: Cannot open database` | Install SQL Server LocalDB or change `ConnectionStrings:DefaultConnection` |
| `Jwt:Secret must be at least 32 characters` | Put a 32+ char random string in `appsettings.json` |
| Gemini returns 400 | Double-check API key, model name (`gemini-2.0-flash` or `gemini-1.5-flash`) |
| Android emulator can't reach API | Use `https://10.0.2.2:PORT` (it's already set in `ApiService.BaseUrl`) and trust the dev cert |
| MAUI: no camera on Android | Check `AndroidManifest.xml` has `CAMERA` permission |

---

## 📜 License

MIT — use freely.
"
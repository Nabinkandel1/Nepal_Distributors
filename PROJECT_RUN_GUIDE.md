# Nepal Distributors — Complete Project Run Guide

This guide explains how to run the complete application on macOS for a new developer.

The workspace contains three applications:

1. **Backend API** — ASP.NET Core / .NET 8
2. **Admin dashboard** — Angular 20
3. **Public homepage** — Angular 21

## Recommended setup order

Run the applications in this order:

1. Configure and start the backend.
2. Confirm the API and Swagger are available.
3. Start the Angular admin dashboard.
4. Start the public homepage on a separate port.

Do not start both Angular applications on port `4200` at the same time.

---

## 1. Required software

Install the following:

- Git
- .NET 8 SDK
- Node.js
- npm
- Angular CLI

### macOS with Homebrew

```bash
brew install git dotnet node
npm install -g @angular/cli
```

If Homebrew does not provide your preferred Node.js version, use NVM:

```bash
curl -o- https://raw.githubusercontent.com/nvm-sh/nvm/v0.40.3/install.sh | bash
source ~/.zshrc
nvm install 22
nvm use 22
nvm alias default 22
```

Verify installations:

```bash
dotnet --version
node --version
npm --version
ng version
```

The backend requires **.NET 8**. The Angular projects use a local Angular CLI from `node_modules`, so global Angular CLI installation is optional.

---

## 2. Open the project

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors
ls
```

You should see:

- `marketplace-nepal-backend/`
- `FrontEnd/`
- `nepal-distributors-homepage/`

---

## 3. Security configuration

Before starting the project, never commit real database, SMTP, JWT, Firebase, Google, or Facebook credentials.

The current backend configuration may contain sensitive values. For local development:

1. Replace secrets in `appsettings.json` with environment variables or a local `appsettings.Development.json` file.
2. Do not commit `appsettings.Development.json`.
3. If production credentials are already committed, rotate them immediately.

For example, create:

`marketplace-nepal-backend/src/Marketplace.Api/appsettings.Development.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "YOUR_LOCAL_OR_DEVELOPMENT_SQL_CONNECTION_STRING"
  },
  "Jwt": {
    "Key": "A-SECURE-RANDOM-KEY-AT-LEAST-32-BYTES-LONG",
    "Issuer": "nepaldist.local",
    "Audience": "nepaldist.clients",
    "TokenLifetimeMinutes": 120
  },
  "Google": {
    "ClientId": "YOUR_GOOGLE_CLIENT_ID"
  },
  "SmtpSettings": {
    "Host": "YOUR_SMTP_HOST",
    "Port": 587,
    "Username": "YOUR_SMTP_USERNAME",
    "Password": "YOUR_SMTP_PASSWORD",
    "FromEmail": "noreply@example.com",
    "FromName": "Nepal Distributors"
  }
}
```

For the database, you can use the existing remote SQL Server connection if access is approved. A local SQL Server-compatible database setup is a separate infrastructure task.

---

## 4. Run the backend first

Open a terminal and run:

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors/marketplace-nepal-backend
 dotnet restore src/Marketplace.Api/Marketplace.Api.csproj
 dotnet build src/Marketplace.Api/Marketplace.Api.csproj
 dotnet run --project src/Marketplace.Api/Marketplace.Api.csproj
```

The backend uses the profile in `src/Marketplace.Api/Properties/launchSettings.json`:

- HTTP: `http://localhost:49857`
- HTTPS: `https://localhost:49856`
- Swagger in Development: `http://localhost:49857/swagger`

Keep this terminal open while running the frontends.

### Backend health check

Open:

```text
http://localhost:49857/swagger
```

You should see the Swagger API documentation. Test a public/simple endpoint before starting the Angular applications.

If Swagger does not open:

```bash
dotnet run --project src/Marketplace.Api/Marketplace.Api.csproj --urls "http://localhost:49857"
```

Then open:

```text
http://localhost:49857/swagger
```

### If the database cannot connect

Check:

- The SQL Server connection string is valid.
- Your network can reach the database server.
- VPN or firewall rules allow the connection.
- SQL Server authentication credentials are valid.
- The database name and login exist.

Do not change repository code merely to bypass database or environment configuration problems.

---

## 5. Run the Angular admin dashboard

Open a second terminal:

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors/FrontEnd
npm ci
npm start
```

The default development URL is:

```text
http://localhost:4200
```

The admin dashboard can also be started with an explicit port:

```bash
npm start -- --port 4200
```

### Connect the admin dashboard to the local backend

The development environment file is:

`FrontEnd/src/environments/environment.ts`

For local API testing, change:

```ts
apiBaseUrl: 'https://nddapi.nepaldistributors.com'
```

to:

```ts
apiBaseUrl: 'http://localhost:49857'
```

Restart `npm start` after changing the environment file.

Do not commit local environment changes if they are only for your machine.

---

## 6. Run the public homepage

Open a third terminal:

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors/nepal-distributors-homepage
npm ci
npm start -- --port 4300
```

Open:

```text
http://localhost:4300
```

The homepage is given port `4300` so it does not conflict with the admin dashboard on `4200`.

### Homepage local API configuration

The homepage development file is:

`nepal-distributors-homepage/src/environments/environment.development.ts`

It already points to:

- API: `http://localhost:49857/api`
- Uploaded images: `http://localhost:49857/UploadedImages`
- Admin dashboard: `http://localhost:4200`

The development configuration is selected automatically when using:

```bash
npm start -- --port 4300
```

---

## 7. Final local URLs

| Application | URL |
|---|---|
| Backend HTTP API | `http://localhost:49857` |
| Backend Swagger | `http://localhost:49857/swagger` |
| Admin dashboard | `http://localhost:4200` |
| Public homepage | `http://localhost:4300` |

A normal local run uses three terminals:

```text
Terminal 1: backend
Terminal 2: admin dashboard
Terminal 3: public homepage
```

---

## 8. Running each application individually

### Backend only

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors/marketplace-nepal-backend
dotnet run --project src/Marketplace.Api/Marketplace.Api.csproj
```

### Admin dashboard only

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors/FrontEnd
npm start
```

### Homepage only

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors/nepal-distributors-homepage
npm start -- --port 4300
```

---

## 9. Build the applications

### Build backend

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors/marketplace-nepal-backend
dotnet build src/Marketplace.Api/Marketplace.Api.csproj
```

### Build admin dashboard

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors/FrontEnd
npm run build
```

### Build public homepage

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors/nepal-distributors-homepage
npm run build
```

---

## 10. Running backend unit tests

```bash
cd /Users/nabinkandel/Desktop/Projects/Nepal_Distributors/marketplace-nepal-backend
dotnet test tests/Marketplace.Api.Tests/Marketplace.Api.Tests.csproj --nologo --logger "console;verbosity=minimal"
```

To run only service tests:

```bash
dotnet test tests/Marketplace.Api.Tests/Marketplace.Api.Tests.csproj --filter "FullyQualifiedName~Marketplace.Api.Tests.Services" --nologo --logger "console;verbosity=minimal"
```

---

## 11. Common macOS problems

### `dotnet` is not recognized

Open a new terminal and run:

```bash
brew install dotnet
hash -r
```

### `ng` is not recognized

Use the local CLI without global installation:

```bash
npx ng serve
```

Or install Angular CLI globally:

```bash
npm install -g @angular/cli
```

### Port 4200 is already occupied

Stop the existing process or use another port:

```bash
npm start -- --port 4210
```

For the homepage, the recommended free port is `4300`.

### Homepage and admin dashboard are both using 4200

Stop one application and restart it using another port:

```bash
npm start -- --port 4300
```

### CORS or API connection errors

Confirm:

1. The backend is running first.
2. The frontend API URL matches `http://localhost:49857`.
3. The backend URL in browser requests is correct.
4. CORS is configured for `http://localhost:4200` and `http://localhost:4300`.

The browser will display CORS errors in developer tools when the backend does not allow the frontend origin.

### Database connection errors

Confirm:

- `appsettings.Development.json` overrides the production database settings.
- The database server is reachable.
- The connection credentials have not expired or been revoked.
- SQL Server TLS/network settings match the connection string.

### Install or dependency errors

Try a clean installation:

```bash
rm -rf node_modules package-lock.json
npm install
```

If a project already has a lock file, `npm ci` is preferred for reproducible installs. Only delete the lock file if dependency recovery is required.

### Angular Node.js compatibility errors

Use one Node.js version that supports both Angular applications. NVM can switch versions without changing the system installation:

```bash
nvm install 22
nvm use 22
```

Remove old dependencies if packages were installed with an incompatible Node.js version:

```bash
rm -rf node_modules
npm ci
```

---

## 12. Clean shutdown

Press `Control+C` in each terminal to stop the backend or frontend application.

Close all three terminals after the applications are no longer needed.

---

## 13. Recommended starting checklist

- [ ] .NET 8 SDK installed
- [ ] Node.js and npm installed
- [ ] Backend secrets configured locally
- [ ] Database connection verified
- [ ] Backend starts successfully on `49857`
- [ ] Swagger opens successfully
- [ ] Admin environment points to local API for local development
- [ ] Admin dependencies installed with `npm ci`
- [ ] Admin dashboard starts on `4200`
- [ ] Homepage dependencies installed with `npm ci`
- [ ] Homepage starts on `4300`
- [ ] Homepage and admin dashboard are visible in the browser

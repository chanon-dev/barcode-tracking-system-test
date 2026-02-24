# Barcode Tracking System (IT 06-1)

## Screenshot

![UI Screenshot](./docs/ui.png)

## Tech Stack & Architecture

### Backend

* **Runtime / Framework**: .NET 10.0 / ASP.NET Core Web API
* **Language**: C# 14
* **Database**: SQLite (using Entity Framework Core 10.0)
* **Architecture**: Clean Architecture (Domain, Application, Infrastructure, API)
* **Design Patterns**: CQRS (MediatR), Repository Pattern, Result Pattern, Value Objects
* **API Documentation**: OpenAPI + Scalar
* **Testing**: xUnit + Moq + FluentAssertions

### Frontend

* **Framework**: Vue 3 (Composition API)
* **Build Tool**: Vite
* **Language**: TypeScript
* **State Management**: Pinia
* **HTTP Client**: Axios
* **Barcode Library**: jsbarcode (for rendering Code 39)
* **Testing**: Vitest + Vue Test Utils

## Project Structure

```text
barcode-tracking-system-test/
├── backend/            # ASP.NET Core API Backend with Clean Architecture
│   ├── src/            # Backend Project (Domain, Application, Infrastructure, API)
│   └── tests/          # Backend Unit Tests 
├── frontend/           # Vue 3 Frontend
│   ├── src/            # Frontend Code (Components, Composables, Stores, Services)
│   └── tests/          # Frontend Unit Tests
└── docs/               # Project documentation
```

## Prerequisites

| | Docker | Manual |
|---|---|---|
| Docker + Docker Compose | ✅ required | — |
| .NET SDK 10.0 | — | ✅ required |
| Node.js `^20.19.0` or `>=22.12.0` | — | ✅ required |

## Getting Started

### Method 1: Run via Docker (Recommended)

For convenience, you can run the entire system (Backend, Frontend) with a single command using Docker Compose:

```bash
docker-compose up -d --build
```

The system will be available at:

* **Frontend (Web UI)**: `http://localhost:3000`
* **Backend (API)**: `http://localhost:5062`

To stop the containers, run:

```bash
docker-compose down
```

### Method 2: Run Manually (Development Mode)

### 1. Backend Setup (API)

Navigate to the Backend directory:

```bash
cd backend
```

Build and Run:

```bash
dotnet restore
cd src/BarcodeTracking.API
dotnet run
```

### 2. Frontend Setup (Web UI)

Navigate to the Frontend directory:

```bash
cd frontend
```

Install Dependencies:

```bash
npm install
```

Run the Development Server:

```bash
npm run dev
```

> **Note:** The `frontend/.env` file already points to `http://localhost:5062` by default. If the backend runs on a different port, update `VITE_API_TARGET` in `.env`.

## Running Tests

**Backend Tests:**

```bash
cd backend
dotnet test
```

**Frontend Tests:**

```bash
cd frontend
npm run test:unit
```

# Outlook Bridge

A .NET 8.0 backend application that integrates with Microsoft Outlook to create and manage email drafts. Includes a React frontend for easy email composition and submission.

## 📁 Project Structure

```
practikod3_outlook-main/
├── bridge-app/              # C# Backend
│   └── OutlookBridge/
│       ├── OutlookBridge.sln
│       └── OutlookBridge/   # .NET 8.0 API Server
│           ├── ApiServer.cs
│           ├── OutlookService.cs
│           ├── Program.cs
│           └── OutlookBridge.csproj
└── fronted/                # React + TypeScript Frontend
    ├── package.json
    ├── vite.config.ts
    └── src/
        ├── App.tsx
        ├── main.tsx
        └── components/
            └── EmailForm.tsx
```

## 🚀 Quick Start

### Backend Setup

```bash
cd bridge-app/OutlookBridge/OutlookBridge
dotnet build
dotnet run
```

✅ Server starts on: `http://localhost:5000`
⚠️ Keep this terminal window open

### Frontend Setup (Optional)

```bash
cd fronted
npm install
npm run dev
```

Opens on: `http://localhost:5173`

## 🛠️ Tech Stack

**Backend:**
- C# / .NET 8.0
- Microsoft Outlook Interop (COM)
- Newtonsoft.Json for serialization
- HttpListener for API server

**Frontend:**
- React 19.2
- TypeScript 5.9
- Vite (bundler & dev server)
- Axios (HTTP client)
- ESLint (code quality)

## 📋 Features

- Create Outlook email drafts programmatically (via COM)
- REST API endpoint: `POST /send-draft`
- Supports multiple recipients and attachments
- CORS enabled for browser requests
- React frontend for easy form submission

## 📦 Dependencies

### Backend
- `Microsoft.Office.Interop.Outlook` (15.0.4797)
- `Newtonsoft.Json` (13.0.4)

### Frontend
- `react`, `react-dom`
- `axios` (HTTP requests)
- Dev tools: TypeScript, ESLint, Vite

## ⚙️ API Endpoint

**POST** `http://localhost:5000/send-draft`

```json
{
  "subject": "Email Subject",
  "recipients": ["user@example.com"],
  "body": "Email content",
  "attachment": null
}
```

Response: Draft created and saved to Outlook Drafts folder

## ⚠️ Requirements

- **Windows OS** (Outlook COM interop only works on Windows)
- **Microsoft Outlook** installed and configured
- **.NET 8.0** runtime or SDK

## 📝 Notes

- Keep the backend running at all times
- Drafts are created in Outlook's Drafts folder
- CORS is enabled for all origins (localhost:5173 and beyond)
- Build warnings about Interop Outlook are normal

## 🔧 Available Commands

**Backend:**
- `dotnet build` - Compile the project
- `dotnet run` - Start the API server
- `dotnet clean` - Remove build artifacts

**Frontend:**
- `npm run dev` - Start dev server
- `npm run build` - Build for production
- `npm run lint` - Check code quality

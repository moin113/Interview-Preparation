# InterviewAI Platform - Setup Guide

## 🚀 Quick Start

This guide will help you set up and run the InterviewAI platform on your local machine.

## 📋 Prerequisites

Before you begin, ensure you have the following installed:

- **Node.js** (v18 or higher) - [Download here](https://nodejs.org/)
- **.NET 8 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Git** - [Download here](https://git-scm.com/)
- **Visual Studio Code** (recommended) - [Download here](https://code.visualstudio.com/)

## 🏗️ Project Structure

```
Interview Project/
├── InterviewPlatform.API/          # .NET 8 Web API Backend
├── InterviewPlatform.Application/  # Application Layer
├── InterviewPlatform.Domain/       # Domain Layer
├── InterviewPlatform.Infrastructure/ # Infrastructure Layer
├── interview-platform-ui/         # Angular 18 Frontend
├── setup.bat                      # Windows setup script
├── setup.ps1                     # PowerShell setup script
├── start-dev.bat                  # Windows development start script
└── start-dev.ps1                 # PowerShell development start script
```

## 🛠️ Installation & Setup

### Option 1: Automated Setup (Recommended)

#### For Windows (Command Prompt):
```bash
setup.bat
```

#### For Windows (PowerShell):
```powershell
.\setup.ps1
```

### Option 2: Manual Setup

#### 1. Clone the Repository
```bash
git clone <repository-url>
cd "Interview Project"
```

#### 2. Backend Setup (.NET API)
```bash
# Navigate to API project
cd InterviewPlatform.API

# Restore NuGet packages
dotnet restore

# Build the project
dotnet build

# Create and seed the database
dotnet ef database update
```

#### 3. Frontend Setup (Angular)
```bash
# Navigate to frontend project
cd interview-platform-ui

# Install npm dependencies
npm install

# Build the project
npm run build
```

## 🚀 Running the Application

### Option 1: Automated Start (Recommended)

#### For Windows (Command Prompt):
```bash
start-dev.bat
```

#### For Windows (PowerShell):
```powershell
.\start-dev.ps1
```

This will start both the backend API and frontend simultaneously.

### Option 2: Manual Start

#### 1. Start the Backend API
```bash
cd InterviewPlatform.API
dotnet run
```
The API will be available at: `http://localhost:7000`

#### 2. Start the Frontend (in a new terminal)
```bash
cd interview-platform-ui
npm start
```
The frontend will be available at: `http://localhost:4200`

## 🌐 Application URLs

- **Frontend**: http://localhost:4200
- **Backend API**: http://localhost:7000
- **Swagger Documentation**: http://localhost:7000/swagger

## 🔧 Configuration

### Backend Configuration
The backend uses `appsettings.json` and `appsettings.Development.json` for configuration:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=InterviewAI.db"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-here",
    "Issuer": "InterviewAI",
    "Audience": "InterviewAI-Users",
    "ExpiryHours": 24
  }
}
```

### Frontend Configuration
The frontend API URL is configured in `src/app/services/auth.service.ts`:
```typescript
private apiUrl = 'http://localhost:7000/api';
```

## 📊 Database

The application uses SQLite database (`InterviewAI.db`) which is automatically created when you first run the API.

### Database Schema
- **Users**: User accounts and authentication
- **Resumes**: Uploaded resume files and extracted data
- **InterviewSessions**: Mock interview sessions and results
- **Questions**: Generated interview questions

## 🔐 Authentication

The application uses JWT (JSON Web Tokens) for authentication:
- Tokens expire after 24 hours
- Refresh tokens are not implemented (users need to re-login)
- Passwords are hashed using BCrypt

## 🎯 Features

### ✅ Implemented Features
- User registration and authentication
- Resume upload and parsing (PDF/DOCX)
- AI-powered question generation
- Real-time mock interviews via SignalR
- Practice questions with navigation
- Dashboard with usage statistics
- Subscription management (Free/Pro tiers)

### 🚧 Planned Features
- Interview feedback and scoring
- Progress tracking and analytics
- Video interview recording
- Advanced AI evaluation
- Team collaboration features

## 🐛 Troubleshooting

### Common Issues

#### 1. Port Already in Use
If you get port conflicts:
- Backend: Change port in `Properties/launchSettings.json`
- Frontend: Use `ng serve --port 4201`

#### 2. Database Issues
```bash
cd InterviewPlatform.API
dotnet ef database drop
dotnet ef database update
```

#### 3. Node Modules Issues
```bash
cd interview-platform-ui
rm -rf node_modules package-lock.json
npm install
```

#### 4. CORS Issues
Ensure the frontend URL is added to CORS policy in `Program.cs`:
```csharp
policy.WithOrigins("http://localhost:4200", "http://localhost:4201")
```

## 📝 Development Notes

### Code Structure
- **Clean Architecture**: Domain, Application, Infrastructure layers
- **CQRS Pattern**: Command Query Responsibility Segregation
- **Repository Pattern**: Data access abstraction
- **Dependency Injection**: Built-in .NET DI container

### Frontend Architecture
- **Angular 18**: Latest Angular with standalone components
- **Angular Material**: UI component library
- **RxJS**: Reactive programming
- **TypeScript**: Type-safe JavaScript

### Real-time Communication
- **SignalR**: For real-time mock interviews
- **WebSocket**: Persistent connection for interview sessions

## 🔄 Updates and Maintenance

### Updating Dependencies

#### Backend:
```bash
dotnet list package --outdated
dotnet add package <PackageName>
```

#### Frontend:
```bash
npm outdated
npm update
```

### Database Migrations
```bash
cd InterviewPlatform.API
dotnet ef migrations add <MigrationName>
dotnet ef database update
```

## 📞 Support

If you encounter any issues:
1. Check the troubleshooting section above
2. Review the console logs for error messages
3. Ensure all prerequisites are installed correctly
4. Verify that both backend and frontend are running

## 🎉 Success!

If everything is set up correctly, you should be able to:
1. Navigate to http://localhost:4200
2. Register a new account
3. Upload a resume
4. Generate practice questions
5. Start a mock interview

Happy coding! 🚀

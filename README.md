# AI-Powered Interview Preparation Platform

A comprehensive web platform that helps users prepare for job interviews using AI-powered question generation, real-time mock interviews, and detailed feedback reports.

## 🚀 Features

- **Resume Upload & Parsing**: Upload PDF/DOCX resumes with AI-powered skill extraction
- **AI Question Generation**: Generate HR and technical questions using OpenAI API
- **Real-Time Mock Interviews**: Conduct live interviews using SignalR chat
- **AI Evaluation & Reports**: Get detailed feedback and scoring on interview performance
- **Progress Tracking**: Monitor improvement over time with comprehensive analytics
- **Subscription Management**: Free tier (10 mocks/month) with Pro upgrade option

## 🏗️ Architecture

- **Backend**: ASP.NET Core Web API with Clean Architecture
- **Frontend**: Angular with Material UI
- **Database**: SQLite with Entity Framework Core
- **Real-Time**: SignalR for live chat functionality
- **AI Integration**: OpenAI API for question generation and evaluation

## 📋 Prerequisites

- .NET 9.0 SDK
- Node.js (v18 or higher)
- Angular CLI
- SQLite (included with .NET)
- OpenAI API Key

## 🛠️ Setup Instructions

### 1. Clone and Setup Backend

```bash
# Navigate to project directory
cd "c:\Users\Ankit\Interview Project"

# Restore NuGet packages
dotnet restore

# Build the solution
dotnet build
```

### 2. Database Configuration

**SQLite Database (Default Configuration)**
```json
// In InterviewPlatform.API/appsettings.json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=InterviewAI.db"
}
```

The SQLite database file (`InterviewAI.db`) will be created automatically in the project root directory when the application starts for the first time.

### 3. Configure OpenAI API

Update `appsettings.json` with your OpenAI API key:
```json
"OpenAI": {
  "ApiKey": "your-openai-api-key-here",
  "Model": "gpt-3.5-turbo",
  "MaxTokens": 1000
}
```

### 4. Database Setup

**SQLite Database (Automatic Setup)**
The SQLite database will be created automatically when you first run the application. No manual database creation is required.

**Optional: Manual Database Migration (if needed)**
```bash
# Install EF Core tools (if not already installed)
dotnet tool install --global dotnet-ef

# Create database migration (only if you modify entities)
dotnet ef migrations add InitialCreate --project InterviewPlatform.Infrastructure --startup-project InterviewPlatform.API

# Update database (only if you have new migrations)
dotnet ef database update --project InterviewPlatform.Infrastructure --startup-project InterviewPlatform.API
```

### 5. Run Backend API

```bash
# Run the API
dotnet run --project InterviewPlatform.API

# API will be available at:
# - HTTPS: https://localhost:7000
# - HTTP: http://localhost:5000
# - Swagger UI: https://localhost:7000/swagger
```

### 6. Setup Frontend

```bash
# Navigate to Angular project
cd interview-platform-ui

# Install dependencies
npm install

# Run Angular development server
npm start

# Frontend will be available at: http://localhost:4200
```

## 📁 Project Structure

```
Interview Project/
├── InterviewPlatform.API/          # Web API Controllers & Configuration
├── InterviewPlatform.Application/  # Business Logic & DTOs
├── InterviewPlatform.Domain/       # Entities & Interfaces
├── InterviewPlatform.Infrastructure/ # Data Access & External Services
├── interview-platform-ui/         # Angular Frontend
└── README.md                       # This file
```

## 🔧 API Endpoints

### Authentication
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login

### Resume Management
- `POST /api/resume/upload` - Upload resume (PDF/DOCX)
- `GET /api/resume` - Get user's latest resume
- `GET /api/resume/all` - Get all user resumes
- `DELETE /api/resume/{id}` - Delete resume

### Question Generation
- `POST /api/questions/generate` - Generate interview questions
- `GET /api/questions/hr` - Get HR questions
- `POST /api/questions/technical` - Get technical questions

### Reports & Analytics
- `GET /api/reports/{sessionId}` - Get interview report
- `GET /api/reports/history` - Get interview history
- `GET /api/reports/dashboard` - Get user dashboard

### Real-Time Chat
- **SignalR Hub**: `/interviewHub` - Real-time interview chat

## 🎯 Usage Flow

1. **Register/Login** → Create account or sign in
2. **Upload Resume** → Upload PDF/DOCX for skill extraction
3. **Generate Questions** → AI creates personalized interview questions
4. **Start Mock Interview** → Real-time chat with AI interviewer
5. **Get Feedback** → Receive detailed evaluation and scoring
6. **Track Progress** → Monitor improvement over time

## 🔒 Subscription Limits

- **Free Tier**: 10 mock interviews per month
- **Pro Tier**: Unlimited interviews (placeholder for future implementation)

## 🐛 Troubleshooting

### Database Issues
- SQLite database file (`InterviewAI.db`) will be created automatically in the project root
- If database issues occur, delete the `InterviewAI.db` file and restart the application
- Check that the application has write permissions in the project directory

### OpenAI API Issues
- Verify API key is correct and has credits
- Check network connectivity
- Review API usage limits

### CORS Issues
- Ensure Angular runs on `http://localhost:4200`
- Check CORS configuration in `Program.cs`

## 📝 Development Notes

- The project uses Clean Architecture principles
- JWT authentication with 24-hour token expiry
- File uploads are stored in `uploads/resumes/` directory
- Logs are written to `logs/` directory
- Database is created automatically on first run

## 🚀 Next Steps

1. Implement payment gateway for Pro subscriptions
2. Add audio recording for interview answers
3. Enhance AI evaluation with more sophisticated scoring
4. Add interview scheduling and calendar integration
5. Implement team/organization features

## 📞 Support

For issues or questions, please check the logs in the `logs/` directory or review the Swagger documentation at `https://localhost:7000/swagger`.

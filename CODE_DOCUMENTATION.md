# InterviewAI Platform - Code Documentation

## 🏗️ Architecture Overview

This project follows **Clean Architecture** principles with a clear separation of concerns:

```
┌─────────────────────────────────────────────────────────────┐
│                    Presentation Layer                       │
│  ┌─────────────────────┐  ┌─────────────────────────────┐   │
│  │   Angular Frontend  │  │     .NET Web API            │   │
│  │   (UI Components)   │  │   (Controllers & Hubs)      │   │
│  └─────────────────────┘  └─────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│                   Application Layer                         │
│              (Business Logic & Services)                    │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│                     Domain Layer                            │
│              (Entities & Interfaces)                        │
└─────────────────────────────────────────────────────────────┘
┌─────────────────────────────────────────────────────────────┐
│                 Infrastructure Layer                        │
│           (Data Access & External Services)                 │
└─────────────────────────────────────────────────────────────┘
```

## 🎯 Backend (.NET 8 Web API)

### 📁 InterviewPlatform.API
**Purpose**: Web API layer handling HTTP requests and SignalR connections

#### Key Files:
- **`Program.cs`**: Application entry point, dependency injection, middleware configuration
- **`Controllers/AuthController.cs`**: Authentication endpoints (login/register)
- **`Controllers/ResumeController.cs`**: Resume upload and management
- **`Controllers/QuestionController.cs`**: Question generation endpoints
- **`Hubs/InterviewHub.cs`**: SignalR hub for real-time mock interviews

#### Configuration:
- **`appsettings.json`**: Production configuration
- **`appsettings.Development.json`**: Development-specific settings
- **JWT Authentication**: Token-based security
- **CORS Policy**: Cross-origin resource sharing for Angular frontend
- **SignalR**: Real-time communication for interviews

### 📁 InterviewPlatform.Application
**Purpose**: Business logic and application services

#### Key Components:
- **`DTOs/`**: Data Transfer Objects for API communication
  - `UserDtos.cs`: User registration, login, and profile DTOs
  - `ResumeDtos.cs`: Resume upload and data extraction DTOs
  - `QuestionDtos.cs`: Interview question generation DTOs

- **`Interfaces/`**: Service contracts
  - `IAuthService.cs`: Authentication service interface
  - `IResumeService.cs`: Resume processing interface
  - `IQuestionGenerationService.cs`: AI question generation interface

#### Design Patterns:
- **Repository Pattern**: Data access abstraction
- **Service Layer Pattern**: Business logic encapsulation
- **DTO Pattern**: Data transfer between layers

### 📁 InterviewPlatform.Domain
**Purpose**: Core business entities and domain logic

#### Key Entities:
- **`User.cs`**: User account information
  ```csharp
  public class User
  {
      public int Id { get; set; }
      public string Name { get; set; }
      public string Email { get; set; }
      public string PasswordHash { get; set; }
      public SubscriptionLevel SubscriptionLevel { get; set; }
      public int MockCount { get; set; }
      public DateTime CreatedAt { get; set; }
  }
  ```

- **`Resume.cs`**: Resume file and extracted data
- **`InterviewSession.cs`**: Mock interview session data
- **`Question.cs`**: Generated interview questions

#### Domain Interfaces:
- Repository interfaces for data access
- Domain service interfaces

### 📁 InterviewPlatform.Infrastructure
**Purpose**: External concerns and data persistence

#### Key Components:
- **`Data/ApplicationDbContext.cs`**: Entity Framework database context
- **`Repositories/`**: Concrete repository implementations
- **`Services/`**: External service implementations
  - `AuthService.cs`: JWT token generation and validation
  - `FileParsingService.cs`: PDF/DOCX resume parsing
  - `QuestionGenerationService.cs`: AI-powered question generation

#### Database:
- **SQLite**: Lightweight database for development
- **Entity Framework Core**: ORM for data access
- **Code-First Migrations**: Database schema management

## 🎨 Frontend (Angular 18)

### 📁 interview-platform-ui/src/app

#### Core Structure:
```
src/app/
├── components/          # UI Components
├── services/           # Business Services
├── guards/             # Route Guards
├── interceptors/       # HTTP Interceptors
├── models/             # TypeScript Interfaces
└── app.config.ts       # Application Configuration
```

### 🧩 Components

#### **Authentication Components**
- **`login/`**: User login and registration
  - `login.ts`: Component logic with form validation
  - `login.html`: Template with Material Design forms
  - `login.scss`: Styling with modern UI design

#### **Dashboard Components**
- **`dashboard/`**: Main user dashboard
  - Shows usage statistics and recent interviews
  - Quick access to main features
  - Subscription status and limits

#### **Resume Components**
- **`resume/`**: Resume upload and management
  - File upload with drag-and-drop
  - Resume preview and skill extraction
  - Multiple resume support

#### **Interview Components**
- **`interview/`**: Real-time mock interview interface
  - SignalR integration for real-time communication
  - Question display and answer submission
  - Progress tracking and navigation

- **`practice-questions/`**: Practice question browser
  - Tabbed interface (HR vs Technical questions)
  - Question navigation with separate indices
  - Answer reveal functionality

#### **Job Description Components**
- **`job-description/`**: Job-specific question generation
  - Form for job details input
  - Industry and experience level selection
  - Integration with question generation API

### 🔧 Services

#### **AuthService** (`auth.service.ts`)
```typescript
@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = 'http://localhost:7000/api';
  private currentUserSubject = new BehaviorSubject<User | null>(null);
  
  login(request: LoginRequest): Observable<AuthResponse>
  register(request: RegisterRequest): Observable<AuthResponse>
  logout(): void
  isLoggedIn(): boolean
}
```

#### **SignalRService** (`signalr.service.ts`)
```typescript
@Injectable({ providedIn: 'root' })
export class SignalRService {
  private hubConnection: HubConnection | null = null;
  
  startConnection(): Promise<void>
  startInterview(resumeId: number): Promise<void>
  submitAnswer(answer: string): Promise<void>
}
```

#### **ResumeService** (`resume.service.ts`)
- File upload handling
- Resume data management
- Skill extraction display

### 🛡️ Security & Guards

#### **AuthGuard** (`auth.guard.ts`)
```typescript
export const AuthGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  
  if (authService.isLoggedIn()) {
    return true;
  }
  
  router.navigate(['/login']);
  return false;
};
```

#### **AuthInterceptor** (`auth.interceptor.ts`)
- Automatically adds JWT tokens to HTTP requests
- Handles token expiration and redirects

### 🎨 Styling & UI

#### **Material Design**
- Angular Material components throughout
- Consistent color scheme with bluish theme
- Responsive design for mobile and desktop

#### **Custom Styling**
- SCSS for component-specific styles
- CSS Grid and Flexbox for layouts
- Smooth animations and transitions

## 🔄 Data Flow

### Authentication Flow:
1. User submits login form
2. Angular sends request to `/api/auth/login`
3. Backend validates credentials
4. JWT token returned and stored in localStorage
5. Token included in subsequent API requests

### Interview Flow:
1. User starts interview from dashboard
2. SignalR connection established
3. Backend generates questions based on resume
4. Questions sent via SignalR in real-time
5. User answers submitted back through SignalR
6. Interview completion triggers navigation

### Question Generation Flow:
1. User uploads resume or enters job description
2. File parsed and skills extracted
3. AI service generates personalized questions
4. Questions categorized (HR vs Technical)
5. Questions displayed in practice interface

## 🗄️ Database Schema

### Tables:
- **Users**: Authentication and profile data
- **Resumes**: File storage and extracted content
- **InterviewSessions**: Mock interview records
- **Questions**: Generated question bank

### Relationships:
- User → Resumes (One-to-Many)
- User → InterviewSessions (One-to-Many)
- Resume → Questions (One-to-Many)

## 🔧 Configuration & Environment

### Backend Configuration:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=InterviewAI.db"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key",
    "Issuer": "InterviewAI",
    "Audience": "InterviewAI-Users",
    "ExpiryHours": 24
  }
}
```

### Frontend Environment:
```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:7000/api',
  signalRUrl: 'http://localhost:7000/interviewHub'
};
```

## 🚀 Deployment Considerations

### Backend Deployment:
- Publish as self-contained executable
- Configure production database connection
- Set up HTTPS certificates
- Configure CORS for production domain

### Frontend Deployment:
- Build with `ng build --prod`
- Serve static files from web server
- Configure API URLs for production
- Set up CDN for static assets

## 🧪 Testing Strategy

### Backend Testing:
- Unit tests for services and repositories
- Integration tests for API endpoints
- Mock external dependencies

### Frontend Testing:
- Component unit tests with Jasmine/Karma
- Service testing with HTTP mocking
- E2E tests with Protractor/Cypress

## 📈 Performance Optimizations

### Backend:
- Entity Framework query optimization
- Caching for frequently accessed data
- Async/await for I/O operations
- Connection pooling for database

### Frontend:
- Lazy loading for route modules
- OnPush change detection strategy
- Image optimization and compression
- Service worker for caching

This documentation provides a comprehensive understanding of the codebase architecture, making it easier for developers to contribute and maintain the project.

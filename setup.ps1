# InterviewAI Platform Setup Script
# This script sets up and runs the AI-Powered Interview Preparation Platform

Write-Host "🚀 InterviewAI Platform Setup" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Cyan

# Check prerequisites
Write-Host "`n📋 Checking Prerequisites..." -ForegroundColor Yellow

# Check .NET
try {
    $dotnetVersion = dotnet --version
    Write-Host "✅ .NET SDK: $dotnetVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ .NET SDK not found. Please install .NET 9.0 SDK" -ForegroundColor Red
    exit 1
}

# Check Node.js
try {
    $nodeVersion = node --version
    Write-Host "✅ Node.js: $nodeVersion" -ForegroundColor Green
} catch {
    Write-Host "❌ Node.js not found. Please install Node.js 18+" -ForegroundColor Red
    exit 1
}

# Check Angular CLI
try {
    $ngVersion = ng version --skip-confirmation 2>$null | Select-String "Angular CLI"
    Write-Host "✅ Angular CLI installed" -ForegroundColor Green
} catch {
    Write-Host "⚠️  Angular CLI not found. Installing..." -ForegroundColor Yellow
    npm install -g @angular/cli
}

Write-Host "`n🔧 Setting up Backend..." -ForegroundColor Yellow

# Restore NuGet packages
Write-Host "📦 Restoring NuGet packages..."
dotnet restore

# Build the solution
Write-Host "🔨 Building solution..."
dotnet build

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed. Please check the errors above." -ForegroundColor Red
    exit 1
}

Write-Host "`n🎨 Setting up Frontend..." -ForegroundColor Yellow

# Navigate to Angular project and install dependencies
Set-Location "interview-platform-ui"
Write-Host "📦 Installing npm packages..."
npm install

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ npm install failed. Please check the errors above." -ForegroundColor Red
    exit 1
}

# Go back to root
Set-Location ".."

Write-Host "`n✅ Setup Complete!" -ForegroundColor Green
Write-Host "`n🚀 Starting Services..." -ForegroundColor Cyan

# Ask user if they want to start the services
$startServices = Read-Host "`nDo you want to start the API and Frontend now? (y/n)"

if ($startServices -eq "y" -or $startServices -eq "Y") {
    Write-Host "`n🔥 Starting API Server..." -ForegroundColor Yellow
    
    # Start API in background
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD'; dotnet run --project InterviewPlatform.API"
    
    Start-Sleep -Seconds 3
    
    Write-Host "🎨 Starting Angular Development Server..." -ForegroundColor Yellow
    
    # Start Angular in background
    Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd '$PWD\interview-platform-ui'; npm start"
    
    Write-Host "`n🎉 Services Starting!" -ForegroundColor Green
    Write-Host "📱 Frontend: http://localhost:4200" -ForegroundColor Cyan
    Write-Host "🔧 API: https://localhost:7000" -ForegroundColor Cyan
    Write-Host "📚 Swagger: https://localhost:7000/swagger" -ForegroundColor Cyan
    
    Write-Host "`n⚠️  Important Setup Notes:" -ForegroundColor Yellow
    Write-Host "1. Add your OpenAI API key to InterviewPlatform.API/appsettings.json" -ForegroundColor White
    Write-Host "2. Update database connection string if needed" -ForegroundColor White
    Write-Host "3. The database will be created automatically on first API run" -ForegroundColor White
    
    # Wait a bit and try to open browser
    Start-Sleep -Seconds 10
    Write-Host "`n🌐 Opening browser..." -ForegroundColor Green
    Start-Process "http://localhost:4200"
    
} else {
    Write-Host "`n📝 Manual Start Instructions:" -ForegroundColor Yellow
    Write-Host "Backend API:" -ForegroundColor Cyan
    Write-Host "  dotnet run --project InterviewPlatform.API" -ForegroundColor White
    Write-Host "`nFrontend:" -ForegroundColor Cyan
    Write-Host "  cd interview-platform-ui" -ForegroundColor White
    Write-Host "  npm start" -ForegroundColor White
}

Write-Host "`n🎯 Next Steps:" -ForegroundColor Yellow
Write-Host "1. Configure OpenAI API key in appsettings.json" -ForegroundColor White
Write-Host "2. Test user registration and login" -ForegroundColor White
Write-Host "3. Upload a resume and generate questions" -ForegroundColor White
Write-Host "4. Start a mock interview session" -ForegroundColor White
Write-Host "5. Review the generated reports" -ForegroundColor White

Write-Host "`n📖 Documentation: README.md" -ForegroundColor Cyan
Write-Host "🐛 Issues? Check logs/ directory" -ForegroundColor Cyan

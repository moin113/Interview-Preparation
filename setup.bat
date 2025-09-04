@echo off
echo.
echo 🚀 InterviewAI Platform Setup
echo ================================
echo.

echo 📋 Checking Prerequisites...
echo.

REM Check .NET
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ .NET SDK not found. Please install .NET 9.0 SDK
    pause
    exit /b 1
) else (
    for /f "tokens=*" %%i in ('dotnet --version') do set dotnetver=%%i
    echo ✅ .NET SDK: %dotnetver%
)

REM Check Node.js
node --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Node.js not found. Please install Node.js 18+
    pause
    exit /b 1
) else (
    for /f "tokens=*" %%i in ('node --version') do set nodever=%%i
    echo ✅ Node.js: %nodever%
)

echo.
echo 🔧 Setting up Backend...
echo.

echo 📦 Restoring NuGet packages...
dotnet restore
if %errorlevel% neq 0 (
    echo ❌ NuGet restore failed
    pause
    exit /b 1
)

echo 🔨 Building solution...
dotnet build
if %errorlevel% neq 0 (
    echo ❌ Build failed. Please check the errors above.
    pause
    exit /b 1
)

echo.
echo 🎨 Setting up Frontend...
echo.

cd interview-platform-ui
echo 📦 Installing npm packages...
npm install
if %errorlevel% neq 0 (
    echo ❌ npm install failed
    pause
    exit /b 1
)

cd ..

echo.
echo ✅ Setup Complete!
echo.
echo 🚀 Starting Services...
echo.

echo � Stopping any existing processes...
taskkill /f /im dotnet.exe >nul 2>&1
taskkill /f /im node.exe >nul 2>&1
timeout /t 2 /nobreak >nul

echo �🔥 Starting API Server...
start "InterviewAI API" cmd /k "cd InterviewPlatform.API && dotnet run --no-build --urls http://localhost:7000"

echo ⏳ Waiting for API to start...
timeout /t 8 /nobreak >nul

echo 🎨 Starting Angular Development Server...
start "InterviewAI Frontend" cmd /k "cd interview-platform-ui && npm start"

echo.
echo 🎉 Services Starting!
echo 📱 Frontend: http://localhost:4200
echo 🔧 API: http://localhost:7000
echo 📚 Swagger: http://localhost:7000/swagger
echo.
echo ⚠️  Important Setup Notes:
echo 1. Add your OpenAI API key to InterviewPlatform.API/appsettings.json
echo 2. Update database connection string if needed
echo 3. The database will be created automatically on first API run
echo.

timeout /t 10 /nobreak >nul
echo 🌐 Opening browser...
start http://localhost:4200

echo.
echo 🎯 Next Steps:
echo 1. Configure OpenAI API key in appsettings.json
echo 2. Test user registration and login
echo 3. Upload a resume and generate questions
echo 4. Start a mock interview session
echo 5. Review the generated reports
echo.
echo 📖 Documentation: README.md
echo 🐛 Issues? Check logs/ directory
echo.
pause

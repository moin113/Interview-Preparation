@echo off
echo.
echo ⚡ InterviewAI Fast Development Startup
echo =====================================
echo.

REM Quick cleanup
echo 🧹 Cleaning up existing processes...
taskkill /f /im dotnet.exe >nul 2>&1
taskkill /f /im node.exe >nul 2>&1
timeout /t 1 /nobreak >nul

echo.
echo 🚀 Starting services in parallel...
echo.

REM Start API in background
echo 🔥 Starting API Server (https://localhost:7000)...
start /min "InterviewAI API" cmd /c "dotnet run --project InterviewPlatform.API --launch-profile https"

REM Start Frontend in background  
echo 🎨 Starting Angular Dev Server (http://localhost:4200)...
start /min "InterviewAI Frontend" cmd /c "cd interview-platform-ui && npm start"

echo.
echo ⏳ Services are starting in the background...
echo.
echo 📋 Service URLs:
echo   📱 Frontend: http://localhost:4200
echo   🔧 API: https://localhost:7000  
echo   📚 Swagger: https://localhost:7000/swagger
echo.
echo 💡 Tips for faster startup:
echo   - API typically takes 10-15 seconds to start
echo   - Frontend takes 20-30 seconds for first build
echo   - Check the minimized windows for startup progress
echo   - Both services will auto-reload on file changes
echo.

timeout /t 3 /nobreak >nul
echo 🌐 Opening browser in 15 seconds...
timeout /t 15 /nobreak >nul
start http://localhost:4200

echo.
echo ✅ Development environment is ready!
echo.
echo 🔧 Troubleshooting:
echo   - If API fails: Check logs in InterviewPlatform.API/logs/
echo   - If Frontend fails: Check the Angular Dev Server window
echo   - Run cleanup.bat if you encounter port conflicts
echo.
pause

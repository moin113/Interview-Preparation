#!/usr/bin/env pwsh

Write-Host ""
Write-Host "⚡ InterviewAI Fast Development Startup" -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Quick cleanup
Write-Host "🧹 Cleaning up existing processes..." -ForegroundColor Yellow
try {
    Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Stop-Process -Force
    Write-Host "✅ Stopped .NET processes" -ForegroundColor Green
} catch {
    Write-Host "ℹ️  No .NET processes running" -ForegroundColor Gray
}

try {
    Get-Process -Name "node" -ErrorAction SilentlyContinue | Stop-Process -Force
    Write-Host "✅ Stopped Node.js processes" -ForegroundColor Green
} catch {
    Write-Host "ℹ️  No Node.js processes running" -ForegroundColor Gray
}

Start-Sleep -Seconds 2

Write-Host ""
Write-Host "🚀 Starting services..." -ForegroundColor Cyan
Write-Host ""

# Start API
Write-Host "🔥 Starting API Server (https://localhost:7000)..." -ForegroundColor Yellow
$apiJob = Start-Job -ScriptBlock {
    Set-Location $using:PWD
    dotnet run --project InterviewPlatform.API --launch-profile https
}

# Wait a bit for API to start
Start-Sleep -Seconds 3

# Start Frontend
Write-Host "🎨 Starting Angular Dev Server (http://localhost:4200)..." -ForegroundColor Yellow
$frontendJob = Start-Job -ScriptBlock {
    Set-Location "$using:PWD/interview-platform-ui"
    npm start
}

Write-Host ""
Write-Host "⏳ Services are starting..." -ForegroundColor Yellow
Write-Host ""
Write-Host "📋 Service URLs:" -ForegroundColor Cyan
Write-Host "   📱 Frontend: http://localhost:4200" -ForegroundColor White
Write-Host "   🔧 API: https://localhost:7000" -ForegroundColor White  
Write-Host "   📚 Swagger: https://localhost:7000/swagger" -ForegroundColor White
Write-Host ""
Write-Host "💡 Tips:" -ForegroundColor Green
Write-Host "   - API typically takes 10-15 seconds to start" -ForegroundColor Gray
Write-Host "   - Frontend takes 20-30 seconds for first build" -ForegroundColor Gray
Write-Host "   - Both services will auto-reload on file changes" -ForegroundColor Gray
Write-Host ""

# Wait for services to start
Write-Host "⏳ Waiting for services to initialize..." -ForegroundColor Yellow
Start-Sleep -Seconds 15

# Open browser
Write-Host "🌐 Opening browser..." -ForegroundColor Green
Start-Process "http://localhost:4200"

Write-Host ""
Write-Host "✅ Development environment is ready!" -ForegroundColor Green
Write-Host ""
Write-Host "🔧 To stop services, press Ctrl+C and run:" -ForegroundColor Yellow
Write-Host "   Get-Job | Stop-Job; Get-Job | Remove-Job" -ForegroundColor Gray
Write-Host ""

# Keep script running to monitor jobs
try {
    while ($true) {
        Start-Sleep -Seconds 5
        $apiState = $apiJob.State
        $frontendState = $frontendJob.State
        
        if ($apiState -eq "Failed" -or $frontendState -eq "Failed") {
            Write-Host "❌ One or more services failed. Check the logs." -ForegroundColor Red
            break
        }
    }
} catch {
    Write-Host "🛑 Stopping services..." -ForegroundColor Yellow
    $apiJob | Stop-Job
    $frontendJob | Stop-Job
    $apiJob | Remove-Job
    $frontendJob | Remove-Job
}

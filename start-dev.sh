#!/bin/bash

echo ""
echo "⚡ InterviewAI Fast Development Startup"
echo "====================================="
echo ""

# Quick cleanup
echo "🧹 Cleaning up existing processes..."
pkill -f dotnet 2>/dev/null && echo "✅ Stopped .NET processes" || echo "ℹ️  No .NET processes running"
pkill -f node 2>/dev/null && echo "✅ Stopped Node.js processes" || echo "ℹ️  No Node.js processes running"
sleep 2

echo ""
echo "🚀 Starting services..."
echo ""

# Start API in background
echo "🔥 Starting API Server (http://localhost:7000)..."
cd "InterviewPlatform.API"
dotnet run --no-build --urls "http://localhost:7000" &
API_PID=$!
cd ..

# Wait a bit for API to start
sleep 3

# Start Frontend in background
echo "🎨 Starting Angular Dev Server (http://localhost:4200)..."
cd "interview-platform-ui"
npm start &
FRONTEND_PID=$!
cd ..

echo ""
echo "⏳ Services are starting..."
echo ""
echo "📋 Service URLs:"
echo "   📱 Frontend: http://localhost:4200"
echo "   🔧 API: http://localhost:7000"
echo "   📚 Swagger: http://localhost:7000/swagger"
echo ""
echo "💡 Tips:"
echo "   - API typically takes 10-15 seconds to start"
echo "   - Frontend takes 20-30 seconds for first build"
echo "   - Both services will auto-reload on file changes"
echo ""

# Wait for services to start
echo "⏳ Waiting for services to initialize..."
sleep 15

# Open browser (if available)
echo "🌐 Opening browser..."
if command -v start &> /dev/null; then
    start http://localhost:4200
elif command -v open &> /dev/null; then
    open http://localhost:4200
elif command -v xdg-open &> /dev/null; then
    xdg-open http://localhost:4200
else
    echo "Please open http://localhost:4200 in your browser"
fi

echo ""
echo "✅ Development environment is ready!"
echo ""
echo "🔧 To stop services:"
echo "   kill $API_PID $FRONTEND_PID"
echo ""

# Function to cleanup on exit
cleanup() {
    echo ""
    echo "🛑 Stopping services..."
    kill $API_PID $FRONTEND_PID 2>/dev/null
    exit 0
}

# Set trap to cleanup on script exit
trap cleanup SIGINT SIGTERM

# Keep script running
echo "Press Ctrl+C to stop all services..."
wait

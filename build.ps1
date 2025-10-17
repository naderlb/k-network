# K-Network Build Script
# Builds the K-Network project for Windows

Write-Host "Building K-Network..." -ForegroundColor Green

# Check if .NET Framework 4.8 is available
Write-Host "Checking .NET Framework 4.8..." -ForegroundColor Yellow
$dotnetVersion = Get-ItemProperty "HKLM:SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full\" -Name Release -ErrorAction SilentlyContinue
if ($dotnetVersion -and $dotnetVersion.Release -ge 528040) {
    Write-Host ".NET Framework 4.8 is installed" -ForegroundColor Green
} else {
    Write-Host ".NET Framework 4.8 is not installed. Please install it first." -ForegroundColor Red
    Write-Host "Download from: https://dotnet.microsoft.com/download/dotnet-framework/net48" -ForegroundColor Yellow
    exit 1
}

# Clean previous builds
Write-Host "Cleaning previous builds..." -ForegroundColor Yellow
if (Test-Path "KNetwork\bin") {
    Remove-Item -Recurse -Force "KNetwork\bin"
}
if (Test-Path "KNetwork\obj") {
    Remove-Item -Recurse -Force "KNetwork\obj"
}

# Build the solution
Write-Host "Building K-Network solution..." -ForegroundColor Yellow
try {
    dotnet build KNetwork.sln --configuration Release --verbosity minimal
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Build successful!" -ForegroundColor Green
        
        # Check if executable was created
        $exePath = "KNetwork\bin\Release\KNetwork.exe"
        if (Test-Path $exePath) {
            $fileInfo = Get-Item $exePath
            Write-Host "Executable created: $($fileInfo.FullName)" -ForegroundColor Green
            Write-Host "Size: $([math]::Round($fileInfo.Length / 1KB, 2)) KB" -ForegroundColor Green
        } else {
            Write-Host "Warning: Executable not found at expected location" -ForegroundColor Yellow
        }
    } else {
        Write-Host "Build failed!" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "Build error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host "Build completed successfully!" -ForegroundColor Green
Write-Host "Run KNetwork.exe from the bin\Release folder" -ForegroundColor Cyan

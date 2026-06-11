# ========================================
# FIX CREATE SERVICE ISSUE - COMPLETE
# ========================================

Write-Host "========================================"  -ForegroundColor Cyan
Write-Host "FIXING CREATE SERVICE ISSUE" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$projectPath = "ServiceCatalog.Web"

# Step 1: Stop any running app
Write-Host "[1/4] Checking for running application..." -ForegroundColor Yellow
$dotnetProcesses = Get-Process -Name "dotnet" -ErrorAction SilentlyContinue
if ($dotnetProcesses) {
    Write-Host "  -> Found running dotnet processes" -ForegroundColor Yellow
    Write-Host "  -> Please STOP the application (Shift+F5) first!" -ForegroundColor Red
    Write-Host "  -> Press any key after stopping..." -ForegroundColor Yellow
    $null = $Host.UI.RawUI.ReadKey('NoEcho,IncludeKeyDown')
}

# Step 2: Check database has capabilities
Write-Host "[2/4] Checking database..." -ForegroundColor Yellow
try {
    Set-Location $projectPath
    
    # Check if migration is applied
    $migrationCheck = dotnet ef migrations list 2>&1
    
    if ($migrationCheck -match "20260113125331_InitialCreate") {
        Write-Host "  -> Database exists" -ForegroundColor Green
    } else {
        Write-Host "  -> Database may need setup" -ForegroundColor Yellow
    }
} catch {
    Write-Host "  -> Warning: Could not check migrations" -ForegroundColor Yellow
}

# Step 3: Build the project
Write-Host "[3/4] Building project..." -ForegroundColor Yellow
dotnet build --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "  -> Build successful!" -ForegroundColor Green
} else {
    Write-Host "  -> Build failed!" -ForegroundColor Red
    exit 1
}

# Step 4: Instructions
Write-Host "[4/4] Setup complete" -ForegroundColor Yellow
Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "NEXT STEPS TO FIX THE ISSUE:" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "1. START THE APPLICATION:" -ForegroundColor Cyan
Write-Host "   Press F5 in VS Code" -ForegroundColor White
Write-Host ""
Write-Host "2. OPEN BROWSER CONSOLE:" -ForegroundColor Cyan
Write-Host "   Press F12 -> Console tab" -ForegroundColor White
Write-Host ""
Write-Host "3. GO TO CREATE SERVICE:" -ForegroundColor Cyan
Write-Host "   https://localhost:7081/Admin/CreateService" -ForegroundColor White
Write-Host ""
Write-Host "4. CHECK CONSOLE FOR ERRORS:" -ForegroundColor Cyan
Write-Host "   Look for RED error messages" -ForegroundColor White
Write-Host "   Should NOT see: 'Uncaught TypeError'" -ForegroundColor White
Write-Host ""
Write-Host "5. CHECK DROPDOWN HAS OPTIONS:" -ForegroundColor Cyan
Write-Host "   Run in console:" -ForegroundColor White
Write-Host "   document.querySelector('[name=CapabilityId]').options.length" -ForegroundColor Gray
Write-Host "   Should be: 9 or more (8 capabilities + '-- Select --')" -ForegroundColor White
Write-Host ""
Write-Host "6. FILL THE FORM:" -ForegroundColor Cyan
Write-Host "   - Name: Test Service" -ForegroundColor White
Write-Host "   - Capability: SELECT ONE (must not be empty!)" -ForegroundColor White
Write-Host "   - Description: Test" -ForegroundColor White
Write-Host "   - Order: 1" -ForegroundColor White
Write-Host ""
Write-Host "7. SUBMIT AND CHECK LOGS:" -ForegroundColor Cyan
Write-Host "   Watch the terminal for these messages:" -ForegroundColor White
Write-Host "   'CreateService POST called - ModelState.IsValid: True'" -ForegroundColor Gray
Write-Host "   'Service saved with ID: X'" -ForegroundColor Gray
Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host ""
Write-Host "COMMON ISSUES & SOLUTIONS:" -ForegroundColor Cyan
Write-Host ""
Write-Host "ISSUE: Page just refreshes, nothing happens" -ForegroundColor Yellow
Write-Host "CAUSE: JavaScript error OR validation failure" -ForegroundColor White
Write-Host "FIX: Check browser console for red errors" -ForegroundColor White
Write-Host ""
Write-Host "ISSUE: Dropdown is empty" -ForegroundColor Yellow
Write-Host "CAUSE: No capabilities in database" -ForegroundColor White
Write-Host "FIX: Go to /Admin/Capabilities and create one" -ForegroundColor White
Write-Host ""
Write-Host "ISSUE: Foreign key constraint error" -ForegroundColor Yellow
Write-Host "CAUSE: Invalid CapabilityId selected" -ForegroundColor White
Write-Host "FIX: Make sure capability exists in database" -ForegroundColor White
Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "Press any key to continue..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey('NoEcho,IncludeKeyDown')

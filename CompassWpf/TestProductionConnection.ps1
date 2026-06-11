# =============================================
# Test Connection to Production Server
# =============================================

Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host "Testing Connection to Production Server" -ForegroundColor Cyan
Write-Host "==============================================================" -ForegroundColor Cyan
Write-Host ""

$ServerName = "WPEC5009SDSQL01"
$Username = "SA-CHIPCSSRp.WPSQL01"
$Password = "KYM@fDm6BxAUWnWC"

Write-Host "Server: $ServerName" -ForegroundColor Yellow
Write-Host "User: $Username" -ForegroundColor Yellow
Write-Host ""

Write-Host "Testing connection..." -ForegroundColor Yellow

try {
    # Test connection to master database
    $connectionString = "Server=$ServerName;Database=master;User Id=$Username;Password=$Password;TrustServerCertificate=True;Encrypt=False;Connect Timeout=10;"
    
    $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
    $connection.Open()
    
    Write-Host "[SUCCESS] Connection successful!" -ForegroundColor Green
    Write-Host ""
    
    # Get SQL Server version
    $command = $connection.CreateCommand()
    $command.CommandText = "SELECT @@VERSION AS Version"
    $reader = $command.ExecuteReader()
    
    if ($reader.Read()) {
        Write-Host "SQL Server Version:" -ForegroundColor Cyan
        Write-Host $reader["Version"] -ForegroundColor White
    }
    $reader.Close()
    
    # Check if database exists
    $command.CommandText = "SELECT name FROM sys.databases WHERE name = 'DBCompassWpf'"
    $reader = $command.ExecuteReader()
    
    Write-Host ""
    if ($reader.Read()) {
        Write-Host "[INFO] Database 'DBCompassWpf' exists" -ForegroundColor Green
        
        $reader.Close()
        $connection.Close()
        
        # Connect to the database and get table info
        $connectionString = "Server=$ServerName;Database=DBCompassWpf;User Id=$Username;Password=$Password;TrustServerCertificate=True;Encrypt=False;"
        $connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
        $connection.Open()
        
        $command = $connection.CreateCommand()
        $command.CommandText = @"
SELECT 
    t.TABLE_NAME,
    (SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS c WHERE c.TABLE_NAME = t.TABLE_NAME) AS ColumnCount,
    CASE 
        WHEN t.TABLE_NAME = 'LSW_Supervisor' THEN (SELECT COUNT(*) FROM LSW_Supervisor)
        WHEN t.TABLE_NAME = 'LSW_TaskTemplates' THEN (SELECT COUNT(*) FROM LSW_TaskTemplates)
        WHEN t.TABLE_NAME = 'LSW_Checklist' THEN (SELECT COUNT(*) FROM LSW_Checklist)
        WHEN t.TABLE_NAME = 'LSW_Volume' THEN (SELECT COUNT(*) FROM LSW_Volume)
        ELSE 0
    END AS RowCount
FROM INFORMATION_SCHEMA.TABLES t
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME
"@
        
        $reader = $command.ExecuteReader()
        
        Write-Host ""
        Write-Host "Database Tables:" -ForegroundColor Cyan
        Write-Host ("{0,-25} {1,-15} {2,-15}" -f "Table Name", "Columns", "Rows") -ForegroundColor Yellow
        Write-Host ("{0,-25} {1,-15} {2,-15}" -f "---------", "-------", "----") -ForegroundColor Yellow
        
        while ($reader.Read()) {
            Write-Host ("{0,-25} {1,-15} {2,-15}" -f $reader["TABLE_NAME"], $reader["ColumnCount"], $reader["RowCount"]) -ForegroundColor White
        }
        
        $reader.Close()
    }
    else {
        Write-Host "[INFO] Database 'DBCompassWpf' does not exist yet" -ForegroundColor Yellow
        Write-Host "Run SetupProductionDatabase.ps1 to create it" -ForegroundColor Yellow
        $reader.Close()
    }
    
    $connection.Close()
    
    Write-Host ""
    Write-Host "==============================================================" -ForegroundColor Cyan
    Write-Host "Connection Test Successful!" -ForegroundColor Green
    Write-Host "==============================================================" -ForegroundColor Cyan
}
catch {
    Write-Host ""
    Write-Host "[ERROR] Connection failed!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Error Details:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "Please check:" -ForegroundColor Yellow
    Write-Host "1. Server name is correct: $ServerName" -ForegroundColor White
    Write-Host "2. Username is correct: $Username" -ForegroundColor White
    Write-Host "3. Password is correct" -ForegroundColor White
    Write-Host "4. You have network access to the server" -ForegroundColor White
    Write-Host "5. SQL Server is running on the server" -ForegroundColor White
    Write-Host "==============================================================" -ForegroundColor Cyan
}

Write-Host ""
Write-Host "Press any key to exit..."
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")

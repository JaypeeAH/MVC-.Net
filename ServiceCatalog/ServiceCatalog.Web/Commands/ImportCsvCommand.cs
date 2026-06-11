using Microsoft.EntityFrameworkCore;
using ServiceCatalog.Web.Data;
using ServiceCatalog.Web.Models;
using System.Globalization;

namespace ServiceCatalog.Web.Commands
{
    public class ImportCsvCommand
    {
     public static async Task RunAsync(string[] args)
        {
            Console.WriteLine("????????????????????????????????????????????????????");
    Console.WriteLine("?   CSV IMPORT UTILITY FOR SERVICE CATALOG         ?");
   Console.WriteLine("????????????????????????????????????????????????????");
         Console.WriteLine();

   try
       {
      // Build configuration
       var builder = new ConfigurationBuilder()
           .SetBasePath(Directory.GetCurrentDirectory())
  .AddJsonFile("appsettings.json", optional: false);

         var configuration = builder.Build();
       var connectionString = configuration.GetConnectionString("DefaultConnection");

  // Setup DbContext
      var optionsBuilder = new DbContextOptionsBuilder<ServiceCatalogDbContext>();
       optionsBuilder.UseSqlServer(connectionString);

    using var context = new ServiceCatalogDbContext(optionsBuilder.Options);

     // Check database connection
    Console.WriteLine("? Checking database connection...");
    await context.Database.EnsureCreatedAsync();
 Console.WriteLine("? Connected to database successfully!");
      Console.WriteLine();

       // Get CSV folder path
   string csvFolder = args.Length > 1 && !string.IsNullOrEmpty(args[1])
      ? args[1]
  : Path.Combine(Directory.GetCurrentDirectory(), "CSV_Templates");

          if (!Directory.Exists(csvFolder))
  {
   Console.WriteLine($"? ERROR: CSV folder not found: {csvFolder}");
    Console.WriteLine("Usage: dotnet run import-csv [csv_folder_path]");
         return;
    }

        Console.WriteLine($"?? Using CSV folder: {csvFolder}");
Console.WriteLine();

      // Import in order (respecting foreign key dependencies)
            await ImportServices(context, csvFolder);
   await ImportServiceProcesses(context, csvFolder);
   await ImportServiceApplicabilities(context, csvFolder);
await ImportLocations(context, csvFolder);

    Console.WriteLine();
   Console.WriteLine("????????????????????????????????????????????????????");
     Console.WriteLine("?    IMPORT COMPLETED SUCCESSFULLY!   ?");
   Console.WriteLine("????????????????????????????????????????????????????");
          Console.WriteLine();
           Console.WriteLine("Next steps:");
     Console.WriteLine("1. Run the application: dotnet run");
    Console.WriteLine("2. Navigate to: https://localhost:5051");
          Console.WriteLine("3. Check Admin panel: https://localhost:5051/Admin");
     Console.WriteLine();
  }
 catch (Exception ex)
       {
       Console.WriteLine();
  Console.WriteLine("? ERROR OCCURRED:");
         Console.WriteLine(ex.Message);
       Console.WriteLine();
      
  // Show inner exception if available
     if (ex.InnerException != null)
         {
       Console.WriteLine("Inner Exception:");
       Console.WriteLine(ex.InnerException.Message);
      Console.WriteLine();
          }
          
      Console.WriteLine("Stack Trace:");
            Console.WriteLine(ex.StackTrace);
         }
        }

        private static async Task ImportServices(ServiceCatalogDbContext context, string csvFolder)
        {
  Console.WriteLine("???????????????????????????????????????????????????");
            Console.WriteLine("STEP 1: Importing Services");
  Console.WriteLine("???????????????????????????????????????????????????");

var filePath = Path.Combine(csvFolder, "Services.csv");
    if (!File.Exists(filePath))
    {
   Console.WriteLine($"??  WARNING: Services.csv not found at {filePath}");
    return;
 }

        var lines = await File.ReadAllLinesAsync(filePath);
       var importCount = 0;
        var skipCount = 0;

            // Skip header row
    for (int i = 1; i < lines.Length; i++)
   {
            var line = lines[i];
  if (string.IsNullOrWhiteSpace(line)) continue;

var parts = ParseCsvLine(line);
  if (parts.Length < 6) continue;

 try
  {
        var id = int.Parse(parts[0]);
      
    // Check if already exists
 if (await context.Services.AnyAsync(s => s.Id == id))
 {
    skipCount++;
   continue;
         }

         var service = new Service
    {
 Id = id,
      Name = parts[1],
      CapabilityId = int.Parse(parts[2]),
      Category = parts[3],
      Description = parts[4],
 Order = int.Parse(parts[5])
     };

      // Use raw SQL to insert with explicit ID
     await context.Database.ExecuteSqlRawAsync(@"
          SET IDENTITY_INSERT Services ON;
       INSERT INTO Services (Id, Name, CapabilityId, Category, Description, [Order])
 VALUES ({0}, {1}, {2}, {3}, {4}, {5});
   SET IDENTITY_INSERT Services OFF;",
   id, service.Name, service.CapabilityId, service.Category, service.Description, service.Order);
    
     importCount++;
     }
catch (Exception ex)
     {
     Console.WriteLine($"??  Error on line {i + 1}: {ex.Message}");
   }
   }

      Console.WriteLine($"? Imported: {importCount} services");
 if (skipCount > 0)
  Console.WriteLine($"  Skipped: {skipCount} (already exist)");
   Console.WriteLine();
      }

        private static async Task ImportServiceProcesses(ServiceCatalogDbContext context, string csvFolder)
  {
     Console.WriteLine("???????????????????????????????????????????????????");
  Console.WriteLine("STEP 2: Importing Service Processes");
     Console.WriteLine("???????????????????????????????????????????????????");

  var filePath = Path.Combine(csvFolder, "ServiceProcesses.csv");
  if (!File.Exists(filePath))
 {
      Console.WriteLine($"??  WARNING: ServiceProcesses.csv not found at {filePath}");
  return;
}

    var lines = await File.ReadAllLinesAsync(filePath);
  var importCount = 0;
    var skipCount = 0;

       // Skip header row
  for (int i = 1; i < lines.Length; i++)
  {
   var line = lines[i];
    if (string.IsNullOrWhiteSpace(line)) continue;

  var parts = ParseCsvLine(line);
         if (parts.Length < 6) continue;

 try
      {
   var id = int.Parse(parts[0]);
       
     // Check if already exists
     if (await context.ServiceProcesses.AnyAsync(sp => sp.Id == id))
 {
  skipCount++;
       continue;
      }

    var process = new ServiceProcess
     {
    Id = id,
          ServiceId = int.Parse(parts[1]),
     Name = parts[2],
      Description = parts[3],
     Category = parts[4],
   Order = int.Parse(parts[5])
  };

 // Use raw SQL to insert with explicit ID
   await context.Database.ExecuteSqlRawAsync(@"
   SET IDENTITY_INSERT ServiceProcesses ON;
   INSERT INTO ServiceProcesses (Id, ServiceId, Name, Description, Category, [Order])
  VALUES ({0}, {1}, {2}, {3}, {4}, {5});
SET IDENTITY_INSERT ServiceProcesses OFF;",
           id, process.ServiceId, process.Name, process.Description, process.Category, process.Order);
    
        importCount++;
         }
catch (Exception ex)
     {
        Console.WriteLine($"??  Error on line {i + 1}: {ex.Message}");
     }
     }

   Console.WriteLine($"? Imported: {importCount} processes");
     if (skipCount > 0)
       Console.WriteLine($"  Skipped: {skipCount} (already exist)");
  Console.WriteLine();
        }

        private static async Task ImportServiceApplicabilities(ServiceCatalogDbContext context, string csvFolder)
        {
            Console.WriteLine("???????????????????????????????????????????????????");
    Console.WriteLine("STEP 3: Importing Service Applicabilities");
            Console.WriteLine("???????????????????????????????????????????????????");

 var filePath = Path.Combine(csvFolder, "ServiceApplicabilities.csv");
 if (!File.Exists(filePath))
            {
      Console.WriteLine($"??  WARNING: ServiceApplicabilities.csv not found at {filePath}");
         return;
            }

            var lines = await File.ReadAllLinesAsync(filePath);
        var importCount = 0;
     var skipCount = 0;

     // Skip header row
  for (int i = 1; i < lines.Length; i++)
         {
                var line = lines[i];
     if (string.IsNullOrWhiteSpace(line)) continue;

    var parts = ParseCsvLine(line);
            if (parts.Length < 3) continue;

  try
    {
         var processId = int.Parse(parts[0]);
var division = parts[1];
                  
            // Check if already exists
           if (await context.ServiceApplicabilities.AnyAsync(sa => 
    sa.ServiceProcessId == processId && sa.Division == division))
                 {
                skipCount++;
          continue;
         }

      var applicability = new ServiceApplicability
      {
          ServiceProcessId = processId,
    Division = division,
          IsApplicable = parts[2] == "1" || parts[2].ToLower() == "true"
           };

         context.ServiceApplicabilities.Add(applicability);
           importCount++;
          }
                catch (Exception ex)
   {
          Console.WriteLine($"??  Error on line {i + 1}: {ex.Message}");
       }
   }

     await context.SaveChangesAsync();

 Console.WriteLine($"? Imported: {importCount} applicabilities");
        if (skipCount > 0)
    Console.WriteLine($"  Skipped: {skipCount} (already exist)");
Console.WriteLine();
      }

  private static async Task ImportLocations(ServiceCatalogDbContext context, string csvFolder)
    {
     Console.WriteLine("???????????????????????????????????????????????????");
      Console.WriteLine("STEP 4: Importing Locations (Optional)");
            Console.WriteLine("???????????????????????????????????????????????????");

            var filePath = Path.Combine(csvFolder, "Locations.csv");
      if (!File.Exists(filePath))
       {
                Console.WriteLine($"??  WARNING: Locations.csv not found at {filePath}");
 Console.WriteLine("   This is optional - skipping.");
         Console.WriteLine();
        return;
            }

            var lines = await File.ReadAllLinesAsync(filePath);
 var importCount = 0;
            var skipCount = 0;

    // Skip header row
            for (int i = 1; i < lines.Length; i++)
   {
           var line = lines[i];
              if (string.IsNullOrWhiteSpace(line)) continue;

var parts = ParseCsvLine(line);
        if (parts.Length < 8) continue;

    try
    {
                    var name = parts[1];
         
        // Check if already exists
             if (await context.Locations.AnyAsync(l => l.Name == name))
       {
       skipCount++;
 continue;
     }

              var location = new Location
              {
  Name = name,
     Country = parts[2],
                 Region = parts[3],
  FlagUrl = parts[4],
      EmployeeCount = int.Parse(parts[5]),
             Latitude = double.Parse(parts[6], CultureInfo.InvariantCulture),
      Longitude = double.Parse(parts[7], CultureInfo.InvariantCulture)
             };

   context.Locations.Add(location);
            importCount++;
         }
          catch (Exception ex)
 {
         Console.WriteLine($"??  Error on line {i + 1}: {ex.Message}");
           }
        }

  await context.SaveChangesAsync();

   Console.WriteLine($"? Imported: {importCount} locations");
            if (skipCount > 0)
           Console.WriteLine($"  Skipped: {skipCount} (already exist)");
    Console.WriteLine();
        }

        private static string[] ParseCsvLine(string line)
        {
      var result = new List<string>();
  var current = new System.Text.StringBuilder();
    bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

         if (c == '"')
     {
        inQuotes = !inQuotes;
       }
 else if (c == ',' && !inQuotes)
           {
              result.Add(current.ToString().Trim());
           current.Clear();
       }
       else
              {
              current.Append(c);
                }
            }

      result.Add(current.ToString().Trim());
            return result.ToArray();
      }

        private static async Task ResetIdentity(ServiceCatalogDbContext context, string tableName)
        {
            try
     {
      var sql = $@"
       DECLARE @max INT;
        SELECT @max = ISNULL(MAX(Id), 0) FROM {tableName};
          IF @max > 0
BEGIN
            DBCC CHECKIDENT ('{tableName}', RESEED, @max);
           END";
       
         await context.Database.ExecuteSqlRawAsync(sql);
    }
            catch
            {
    // Ignore errors if IDENTITY_INSERT is not allowed
         }
        }
    }
}

using CHIIProjectManagement.NET.Models;
using Microsoft.EntityFrameworkCore;

namespace CHIIProjectManagement.NET.Services
{
    /// <summary>
    /// Service for managing holidays and working day calculations
    /// </summary>
    public interface IHolidayService
    {
 /// <summary>
        /// Seed Philippine holidays for a specific year
        /// </summary>
        Task SeedPhilippineHolidays(int year);

        /// <summary>
        /// Seed US federal holidays for a specific year
        /// </summary>
      Task SeedUSHolidays(int year);

  /// <summary>
        /// Check if a date is a holiday
        /// </summary>
        Task<bool> IsHoliday(DateTime date, string? country = null);

        /// <summary>
        /// Check if a date is a weekend
        /// </summary>
        Task<bool> IsWeekend(DateTime date);

     /// <summary>
     /// Check if a date is a working day
        /// </summary>
        Task<bool> IsWorkingDay(DateTime date, string? country = null);

        /// <summary>
    /// Calculate working days between two dates
        /// </summary>
        Task<int> CalculateWorkingDays(DateTime startDate, DateTime endDate, string? country = null);

        /// <summary>
 /// Get all holidays for a specific year and country
/// </summary>
        Task<List<Holiday>> GetHolidays(int year, string? country = null);

        /// <summary>
        /// Get upcoming holidays
    /// </summary>
        Task<List<Holiday>> GetUpcomingHolidays(int count = 5);

   /// <summary>
    /// Add a custom holiday
        /// </summary>
        Task<Holiday> AddCustomHoliday(Holiday holiday);

 /// <summary>
     /// Update a holiday
        /// </summary>
   Task<Holiday?> UpdateHoliday(Holiday holiday);

 /// <summary>
        /// Delete a holiday
   /// </summary>
        Task<bool> DeleteHoliday(int id);
    }

    public class HolidayService : IHolidayService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HolidayService> _logger;

   public HolidayService(ApplicationDbContext context, ILogger<HolidayService> logger)
     {
      _context = context;
            _logger = logger;
        }

        public async Task SeedPhilippineHolidays(int year)
   {
            var existingHolidays = await _context.Holidays
   .Where(h => h.Country == "Philippines" && h.Year == year && h.HolidayType != "Company")
     .ToListAsync();

 if (existingHolidays.Any())
      {
     _logger.LogInformation($"Philippine holidays for {year} already exist.");
       return;
   }

     var holidays = new List<Holiday>
     {
    // Fixed Philippine holidays
     new Holiday { Name = "New Year's Day", Date = new DateTime(year, 1, 1), Country = "Philippines", HolidayType = "National", IsRecurring = true, Year = year },
       new Holiday { Name = "Araw ng Kagitingan", Date = new DateTime(year, 4, 9), Country = "Philippines", HolidayType = "National", IsRecurring = true, Year = year },
 new Holiday { Name = "Labor Day", Date = new DateTime(year, 5, 1), Country = "Philippines", HolidayType = "National", IsRecurring = true, Year = year },
   new Holiday { Name = "Independence Day", Date = new DateTime(year, 6, 12), Country = "Philippines", HolidayType = "National", IsRecurring = true, Year = year },
  new Holiday { Name = "Ninoy Aquino Day", Date = new DateTime(year, 8, 21), Country = "Philippines", HolidayType = "Special", IsRecurring = true, Year = year },
   new Holiday { Name = "Bonifacio Day", Date = new DateTime(year, 11, 30), Country = "Philippines", HolidayType = "National", IsRecurring = true, Year = year },
 new Holiday { Name = "Christmas Day", Date = new DateTime(year, 12, 25), Country = "Philippines", HolidayType = "National", IsRecurring = true, Year = year },
   new Holiday { Name = "Rizal Day", Date = new DateTime(year, 12, 30), Country = "Philippines", HolidayType = "National", IsRecurring = true, Year = year },
     
 // Movable holidays (approximate - these need to be calculated based on actual proclamations)
         new Holiday { Name = "National Heroes Day", Date = GetLastMonday(year, 8), Country = "Philippines", HolidayType = "National", IsRecurring = true, Year = year }
       };

  // Add Easter-based holidays (Maundy Thursday and Good Friday)
            var easterDate = CalculateEaster(year);
   holidays.Add(new Holiday { Name = "Maundy Thursday", Date = easterDate.AddDays(-3), Country = "Philippines", HolidayType = "National", IsRecurring = true, Year = year });
            holidays.Add(new Holiday { Name = "Good Friday", Date = easterDate.AddDays(-2), Country = "Philippines", HolidayType = "National", IsRecurring = true, Year = year });

     _context.Holidays.AddRange(holidays);
       await _context.SaveChangesAsync();
          _logger.LogInformation($"Seeded {holidays.Count} Philippine holidays for {year}.");
        }

     public async Task SeedUSHolidays(int year)
     {
   var existingHolidays = await _context.Holidays
    .Where(h => h.Country == "US" && h.Year == year && h.HolidayType != "Company")
      .ToListAsync();

      if (existingHolidays.Any())
          {
       _logger.LogInformation($"US holidays for {year} already exist.");
         return;
}

      var holidays = new List<Holiday>
            {
          // Fixed US federal holidays
       new Holiday { Name = "New Year's Day", Date = ObserveHoliday(new DateTime(year, 1, 1)), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year },
           new Holiday { Name = "Independence Day", Date = ObserveHoliday(new DateTime(year, 7, 4)), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year },
     new Holiday { Name = "Veterans Day", Date = ObserveHoliday(new DateTime(year, 11, 11)), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year },
         new Holiday { Name = "Christmas Day", Date = ObserveHoliday(new DateTime(year, 12, 25)), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year },
      
    // Movable US federal holidays
           new Holiday { Name = "Martin Luther King Jr. Day", Date = GetNthWeekdayOfMonth(year, 1, DayOfWeek.Monday, 3), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year },
      new Holiday { Name = "Presidents' Day", Date = GetNthWeekdayOfMonth(year, 2, DayOfWeek.Monday, 3), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year },
    new Holiday { Name = "Memorial Day", Date = GetLastWeekdayOfMonth(year, 5, DayOfWeek.Monday), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year },
      new Holiday { Name = "Labor Day", Date = GetNthWeekdayOfMonth(year, 9, DayOfWeek.Monday, 1), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year },
    new Holiday { Name = "Columbus Day", Date = GetNthWeekdayOfMonth(year, 10, DayOfWeek.Monday, 2), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year },
         new Holiday { Name = "Thanksgiving Day", Date = GetNthWeekdayOfMonth(year, 11, DayOfWeek.Thursday, 4), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year }
         };

         // Add Juneteenth (since 2021)
         if (year >= 2021)
   {
 holidays.Add(new Holiday { Name = "Juneteenth", Date = ObserveHoliday(new DateTime(year, 6, 19)), Country = "US", HolidayType = "Federal", IsRecurring = true, Year = year });
  }

       _context.Holidays.AddRange(holidays);
     await _context.SaveChangesAsync();
            _logger.LogInformation($"Seeded {holidays.Count} US holidays for {year}.");
 }

        public async Task<bool> IsHoliday(DateTime date, string? country = null)
 {
            var query = _context.Holidays.Where(h => h.Date.Date == date.Date);

         if (!string.IsNullOrEmpty(country))
  {
          query = query.Where(h => h.Country == country);
   }

      return await query.AnyAsync();
        }

        public async Task<bool> IsWeekend(DateTime date)
        {
       var config = await _context.WorkingDayConfigurations.FirstOrDefaultAsync();
       if (config == null)
            {
                // Default: Saturday and Sunday are weekends
     return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
            }

bool isSaturday = date.DayOfWeek == DayOfWeek.Saturday && !config.IsSaturdayWorkingDay;
   bool isSunday = date.DayOfWeek == DayOfWeek.Sunday && !config.IsSundayWorkingDay;

            return isSaturday || isSunday;
      }

     public async Task<bool> IsWorkingDay(DateTime date, string? country = null)
        {
    bool isWeekend = await IsWeekend(date);
         if (isWeekend) return false;

     bool isHoliday = await IsHoliday(date, country);
      return !isHoliday;
  }

     public async Task<int> CalculateWorkingDays(DateTime startDate, DateTime endDate, string? country = null)
      {
  if (startDate > endDate)
    {
       throw new ArgumentException("Start date must be before or equal to end date.");
   }

            int workingDays = 0;
    var currentDate = startDate.Date;

  while (currentDate <= endDate.Date)
         {
   if (await IsWorkingDay(currentDate, country))
 {
       workingDays++;
    }
                currentDate = currentDate.AddDays(1);
 }

    return workingDays;
 }

    public async Task<List<Holiday>> GetHolidays(int year, string? country = null)
   {
  var query = _context.Holidays.Where(h => h.Year == year);

            if (!string.IsNullOrEmpty(country))
         {
        query = query.Where(h => h.Country == country);
     }

   return await query.OrderBy(h => h.Date).ToListAsync();
        }

        public async Task<List<Holiday>> GetUpcomingHolidays(int count = 5)
        {
var today = DateTime.Today;
       return await _context.Holidays
    .Where(h => h.Date >= today)
  .OrderBy(h => h.Date)
  .Take(count)
  .ToListAsync();
   }

        public async Task<Holiday> AddCustomHoliday(Holiday holiday)
        {
   holiday.HolidayType = "Company";
            holiday.CreatedDate = DateTime.UtcNow;
  _context.Holidays.Add(holiday);
            await _context.SaveChangesAsync();
      return holiday;
        }

        public async Task<Holiday?> UpdateHoliday(Holiday holiday)
        {
        var existing = await _context.Holidays.FindAsync(holiday.Id);
            if (existing == null) return null;

            existing.Name = holiday.Name;
        existing.Date = holiday.Date;
        existing.Description = holiday.Description;
   existing.IsRecurring = holiday.IsRecurring;
         existing.ModifiedDate = DateTime.UtcNow;
      existing.ModifiedBy = holiday.ModifiedBy;

    await _context.SaveChangesAsync();
    return existing;
        }

 public async Task<bool> DeleteHoliday(int id)
        {
            var holiday = await _context.Holidays.FindAsync(id);
            if (holiday == null) return false;

       _context.Holidays.Remove(holiday);
  await _context.SaveChangesAsync();
   return true;
        }

        #region Helper Methods

        /// <summary>
        /// Calculate Easter Sunday using the Computus algorithm
   /// </summary>
        private DateTime CalculateEaster(int year)
   {
        int a = year % 19;
  int b = year / 100;
          int c = year % 100;
        int d = b / 4;
         int e = b % 4;
      int f = (b + 8) / 25;
   int g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
         int i = c / 4;
     int k = c % 4;
       int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;
 int month = (h + l - 7 * m + 114) / 31;
      int day = ((h + l - 7 * m + 114) % 31) + 1;

            return new DateTime(year, month, day);
}

        /// <summary>
 /// Get the last occurrence of a specific day of week in a month
        /// </summary>
        private DateTime GetLastMonday(int year, int month)
        {
            var lastDay = new DateTime(year, month, DateTime.DaysInMonth(year, month));
            while (lastDay.DayOfWeek != DayOfWeek.Monday)
  {
           lastDay = lastDay.AddDays(-1);
          }
     return lastDay;
        }

   /// <summary>
        /// Get the nth occurrence of a weekday in a month
        /// </summary>
        private DateTime GetNthWeekdayOfMonth(int year, int month, DayOfWeek dayOfWeek, int occurrence)
        {
  var firstDay = new DateTime(year, month, 1);
   int daysToAdd = ((int)dayOfWeek - (int)firstDay.DayOfWeek + 7) % 7;
            var firstOccurrence = firstDay.AddDays(daysToAdd);
  return firstOccurrence.AddDays(7 * (occurrence - 1));
  }

     /// <summary>
        /// Get the last occurrence of a weekday in a month
      /// </summary>
 private DateTime GetLastWeekdayOfMonth(int year, int month, DayOfWeek dayOfWeek)
        {
            var lastDay = new DateTime(year, month, DateTime.DaysInMonth(year, month));
  while (lastDay.DayOfWeek != dayOfWeek)
            {
         lastDay = lastDay.AddDays(-1);
    }
        return lastDay;
 }

    /// <summary>
    /// Observe holiday on Friday if it falls on Saturday, or Monday if it falls on Sunday
   /// </summary>
private DateTime ObserveHoliday(DateTime date)
        {
   if (date.DayOfWeek == DayOfWeek.Saturday)
 return date.AddDays(-1); // Friday
  if (date.DayOfWeek == DayOfWeek.Sunday)
         return date.AddDays(1); // Monday
 return date;
    }

        #endregion
    }
}

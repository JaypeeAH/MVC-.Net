using CHIIProjectManagement.NET.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CHIIProjectManagement.NET.Controllers
{
    [Authorize]
    public class HolidaysController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HolidaysController> _logger;

        public HolidaysController(
           ApplicationDbContext context,
           ILogger<HolidaysController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Holidays
        public async Task<IActionResult> Index(string? country, int? year)
        {
            var currentYear = year ?? DateTime.Now.Year;
            var query = _context.Holidays.AsQueryable();

            if (!string.IsNullOrEmpty(country))
            {
                query = query.Where(h => h.Country == country);
            }

            query = query.Where(h => h.Year == currentYear);

            var holidays = await query.OrderBy(h => h.Date).ToListAsync();

            ViewBag.Countries = await _context.Holidays
            .Select(h => h.Country)
               .Distinct()
             .ToListAsync();
            ViewBag.SelectedCountry = country;
            ViewBag.SelectedYear = currentYear;
            ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 1, 5).ToList();

            return View(holidays);
        }

        // GET: Holidays/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Countries = new List<string> { "Philippines", "US" };
            var model = new Holiday
            {
                Date = DateTime.Today,
                Year = DateTime.Today.Year,
                Country = "Philippines",
                HolidayType = "National",
                IsRecurring = false
            };
            return View(model);
        }

        // POST: Holidays/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Holiday model)
        {
            if (ModelState.IsValid)
            {
                // Set year from date
                model.Year = model.Date.Year;
                model.CreatedDate = DateTime.UtcNow;
                model.CreatedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

                // Check for duplicate
                var exists = await _context.Holidays
                  .AnyAsync(h => h.Date == model.Date && h.Country == model.Country);

                if (exists)
                {
                    ModelState.AddModelError("", "A holiday already exists for this date and country.");
                    ViewBag.Countries = new List<string> { "Philippines", "US" };
                    return View(model);
                }

                _context.Holidays.Add(model);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Holiday created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Countries = new List<string> { "Philippines", "US" };
            return View(model);
        }

        // GET: Holidays/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var holiday = await _context.Holidays.FindAsync(id);
            if (holiday == null)
            {
                return NotFound();
            }

            ViewBag.Countries = new List<string> { "Philippines", "US" };
            return View(holiday);
        }

        // POST: Holidays/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Holiday model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var holiday = await _context.Holidays.FindAsync(id);
                if (holiday == null)
                {
                    return NotFound();
                }

                // Set year from date
                model.Year = model.Date.Year;

                holiday.Name = model.Name;
                holiday.Date = model.Date;
                holiday.Country = model.Country;
                holiday.HolidayType = model.HolidayType;
                holiday.Year = model.Year;
                holiday.IsRecurring = model.IsRecurring;
                holiday.Description = model.Description;
                holiday.ModifiedDate = DateTime.UtcNow;
                holiday.ModifiedBy = User.FindFirstValue(ClaimTypes.NameIdentifier);

                _context.Update(holiday);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Holiday updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Countries = new List<string> { "Philippines", "US" };
            return View(model);
        }

        // POST: Holidays/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var holiday = await _context.Holidays.FindAsync(id);
            if (holiday == null)
            {
                return NotFound();
            }

            _context.Holidays.Remove(holiday);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Holiday deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Holidays/Calendar
        public async Task<IActionResult> Calendar(int? month, int? year)
        {
            var currentYear = year ?? DateTime.Now.Year;
            var currentMonth = month ?? DateTime.Now.Month;
            var holidays = await _context.Holidays
            .Where(h => h.Year == currentYear && h.Date.Month == currentMonth)
        .OrderBy(h => h.Date)
             .ToListAsync();

            ViewBag.CurrentMonth = currentMonth;
            ViewBag.CurrentYear = currentYear;
            ViewBag.Years = Enumerable.Range(DateTime.Now.Year - 1, 5).ToList();

            return View(holidays);
        }
    }
}

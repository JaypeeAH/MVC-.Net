using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sample_Application.Data;
using Sample_Application.Models;

namespace Sample_Application.Pages.Bookings
{
    public class IndexModel : PageModel
 {
        private readonly ApplicationDbContext _context;

   public IndexModel(ApplicationDbContext context)
        {
     _context = context;
        }

   public IList<Booking> Bookings { get; set; } = new List<Booking>();

      public async Task OnGetAsync()
        {
    Bookings = await _context.Bookings
      .Include(b => b.MeetingRoom)
    .OrderByDescending(b => b.StartTime)
     .ToListAsync();
        }
    }
}

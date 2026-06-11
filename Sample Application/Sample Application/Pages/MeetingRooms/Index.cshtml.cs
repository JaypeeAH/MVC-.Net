using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sample_Application.Data;
using Sample_Application.Models;

namespace Sample_Application.Pages.MeetingRooms
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
    _context = context;
        }

        public IList<MeetingRoom> MeetingRooms { get; set; } = new List<MeetingRoom>();

  public async Task OnGetAsync()
        {
 MeetingRooms = await _context.MeetingRooms
  .Where(r => r.IsActive)
       .OrderBy(r => r.Name)
    .ToListAsync();
}
    }
}

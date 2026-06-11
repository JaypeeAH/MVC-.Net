using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sample_Application.Data;
using Sample_Application.Models;

namespace Sample_Application.Pages.MeetingRooms
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

  public DetailsModel(ApplicationDbContext context)
        {
  _context = context;
        }

   public MeetingRoom? MeetingRoom { get; set; }

   public async Task<IActionResult> OnGetAsync(int? id)
        {
        if (id == null)
   {
         return NotFound();
      }

  MeetingRoom = await _context.MeetingRooms
   .FirstOrDefaultAsync(m => m.Id == id);

 if (MeetingRoom == null)
     {
    return NotFound();
            }

   return Page();
   }
    }
}

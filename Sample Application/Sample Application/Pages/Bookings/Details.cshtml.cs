using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sample_Application.Data;
using Sample_Application.Models;

namespace Sample_Application.Pages.Bookings
{
    public class DetailsModel : PageModel
    {
    private readonly ApplicationDbContext _context;

   public DetailsModel(ApplicationDbContext context)
        {
   _context = context;
        }

   public Booking? Booking { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
     if (id == null)
   {
   return NotFound();
   }

     Booking = await _context.Bookings
    .Include(b => b.MeetingRoom)
       .FirstOrDefaultAsync(m => m.Id == id);

     if (Booking == null)
            {
return NotFound();
   }

return Page();
        }

  public async Task<IActionResult> OnPostAsync(int? id)
        {
        if (id == null)
     {
         return NotFound();
    }

      var booking = await _context.Bookings.FindAsync(id);
 
   if (booking == null)
      {
    return NotFound();
   }

   // Cancel the booking
   booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();

      return RedirectToPage("./Index");
   }
    }
}

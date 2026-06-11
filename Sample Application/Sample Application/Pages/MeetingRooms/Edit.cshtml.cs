using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sample_Application.Data;
using Sample_Application.Models;

namespace Sample_Application.Pages.MeetingRooms
{
    public class EditModel : PageModel
    {
     private readonly ApplicationDbContext _context;

  public EditModel(ApplicationDbContext context)
        {
      _context = context;
        }

     [BindProperty]
        public MeetingRoom MeetingRoom { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
   {
   if (id == null)
      {
    return NotFound();
  }

      var meetingRoom = await _context.MeetingRooms.FirstOrDefaultAsync(m => m.Id == id);
 
   if (meetingRoom == null)
       {
      return NotFound();
   }
   
   MeetingRoom = meetingRoom;
  return Page();
  }

   public async Task<IActionResult> OnPostAsync()
        {
       if (!ModelState.IsValid)
      {
    return Page();
   }

    _context.Attach(MeetingRoom).State = EntityState.Modified;

      try
    {
         await _context.SaveChangesAsync();
   }
      catch (DbUpdateConcurrencyException)
  {
        if (!MeetingRoomExists(MeetingRoom.Id))
      {
      return NotFound();
        }
    else
        {
      throw;
      }
   }

 return RedirectToPage("./Index");
   }

  private bool MeetingRoomExists(int id)
        {
   return _context.MeetingRooms.Any(e => e.Id == id);
        }
    }
}

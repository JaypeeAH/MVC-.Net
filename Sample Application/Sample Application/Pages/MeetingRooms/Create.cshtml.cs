using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sample_Application.Data;
using Sample_Application.Models;

namespace Sample_Application.Pages.MeetingRooms
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
        {
 _context = context;
        }

        [BindProperty]
        public MeetingRoom MeetingRoom { get; set; } = new MeetingRoom { IsActive = true };

  public IActionResult OnGet()
        {
       return Page();
     }

  public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
        {
   return Page();
      }

     _context.MeetingRooms.Add(MeetingRoom);
    await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
  }
}

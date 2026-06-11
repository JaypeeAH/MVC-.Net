using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sample_Application.Data;
using Sample_Application.Models;

namespace Sample_Application.Pages.Bookings
{
  public class EditModel : PageModel
    {
  private readonly ApplicationDbContext _context;

   public EditModel(ApplicationDbContext context)
     {
    _context = context;
        }

    [BindProperty]
        public Booking Booking { get; set; } = default!;

    public SelectList MeetingRooms { get; set; } = default!;
public string? ErrorMessage { get; set; }

  public async Task<IActionResult> OnGetAsync(int? id)
      {
   if (id == null)
      {
    return NotFound();
 }

     var booking = await _context.Bookings.FirstOrDefaultAsync(m => m.Id == id);

   if (booking == null)
      {
   return NotFound();
 }

     Booking = booking;
     await LoadMeetingRooms();
     return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
   if (!ModelState.IsValid)
 {
     await LoadMeetingRooms();
          return Page();
            }

            // Validate booking
            var validationResult = await ValidateBooking(Booking);
  if (!validationResult.IsValid)
      {
    ErrorMessage = validationResult.ErrorMessage;
     await LoadMeetingRooms();
        return Page();
   }

      _context.Attach(Booking).State = EntityState.Modified;

    try
      {
         await _context.SaveChangesAsync();
      }
   catch (DbUpdateConcurrencyException)
          {
 if (!BookingExists(Booking.Id))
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

        private async Task LoadMeetingRooms()
        {
     var rooms = await _context.MeetingRooms
    .Where(r => r.IsActive)
 .OrderBy(r => r.Name)
  .ToListAsync();

   MeetingRooms = new SelectList(rooms, "Id", "Name");
        }

  private async Task<ValidationResult> ValidateBooking(Booking booking)
   {
      // Check if end time is after start time
    if (booking.EndTime <= booking.StartTime)
     {
          return new ValidationResult 
 { 
     IsValid = false, 
      ErrorMessage = "End time must be after start time." 
       };
   }

      // Check room capacity
   var room = await _context.MeetingRooms.FindAsync(booking.MeetingRoomId);
       if (room != null && booking.AttendeeCount > room.Capacity)
     {
    return new ValidationResult 
    { 
       IsValid = false, 
       ErrorMessage = $"Attendee count ({booking.AttendeeCount}) exceeds room capacity ({room.Capacity})." 
       };
            }

            // Check for conflicting bookings (excluding current booking)
            var hasConflict = await _context.Bookings
     .AnyAsync(b => 
       b.Id != booking.Id &&
      b.MeetingRoomId == booking.MeetingRoomId &&
    b.Status == BookingStatus.Confirmed &&
  ((booking.StartTime >= b.StartTime && booking.StartTime < b.EndTime) ||
      (booking.EndTime > b.StartTime && booking.EndTime <= b.EndTime) ||
     (booking.StartTime <= b.StartTime && booking.EndTime >= b.EndTime)));

      if (hasConflict)
          {
      return new ValidationResult 
       { 
       IsValid = false, 
          ErrorMessage = "This room is already booked for the selected time slot." 
    };
     }

       return new ValidationResult { IsValid = true };
        }

   private bool BookingExists(int id)
 {
   return _context.Bookings.Any(e => e.Id == id);
        }

 private class ValidationResult
    {
      public bool IsValid { get; set; }
  public string ErrorMessage { get; set; } = string.Empty;
   }
    }
}

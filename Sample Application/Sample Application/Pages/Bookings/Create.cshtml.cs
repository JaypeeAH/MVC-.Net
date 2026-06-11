using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sample_Application.Data;
using Sample_Application.Models;

namespace Sample_Application.Pages.Bookings
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

  public CreateModel(ApplicationDbContext context)
        {
  _context = context;
        }

    [BindProperty]
   public Booking Booking { get; set; } = new Booking();

        public SelectList MeetingRooms { get; set; } = default!;
        public MeetingRoom? SelectedRoom { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int? roomId)
        {
   await LoadMeetingRooms();

  if (roomId.HasValue)
        {
         Booking.MeetingRoomId = roomId.Value;
                SelectedRoom = await _context.MeetingRooms.FindAsync(roomId.Value);
}

         // Set default times
Booking.StartTime = DateTime.Now.AddHours(1);
            Booking.EndTime = DateTime.Now.AddHours(2);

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

      _context.Bookings.Add(Booking);
            await _context.SaveChangesAsync();

       return RedirectToPage("./Index");
        }

        private async Task LoadMeetingRooms()
        {
 var rooms = await _context.MeetingRooms
         .Where(r => r.IsActive)
     .OrderBy(r => r.Name)
                .ToListAsync();

          MeetingRooms = new SelectList(rooms, "Id", "Name");

      if (Booking.MeetingRoomId > 0)
         {
       SelectedRoom = rooms.FirstOrDefault(r => r.Id == Booking.MeetingRoomId);
            }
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

            // Check if booking is in the past
 if (booking.StartTime < DateTime.Now)
            {
          return new ValidationResult 
       { 
   IsValid = false, 
          ErrorMessage = "Cannot book a meeting in the past." 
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

 // Check for conflicting bookings
   var hasConflict = await _context.Bookings
   .AnyAsync(b => 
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

        private class ValidationResult
        {
     public bool IsValid { get; set; }
            public string ErrorMessage { get; set; } = string.Empty;
      }
    }
}

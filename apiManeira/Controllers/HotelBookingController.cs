using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using api.Data;
using api.Models;
namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelBookingController : ControllerBase
    {
        private readonly ApiContext _context;
        public HotelBookingController(ApiContext context)
        {
                       _context = context;

        }
        [HttpPost]
        public JsonResult CriaEdita(HotelBooking booking)
        {
            if(booking.Id ==0)
            {
                _context.bookings.Add(booking);
                _context.SaveChanges();
            }
            else
            {
                var bookingInDb = _context.bookings.Find(booking.Id);
                if(bookingInDb == null)
                {
                    return new JsonResult(NotFound());
                }
                _context.Entry(bookingInDb).CurrentValues.SetValues(booking);
                _context.SaveChanges();
                return JsonResult(Ok(bookingInDb));
            }
        }
    }
}

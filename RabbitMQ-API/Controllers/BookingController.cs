using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Models;
using RabbitMQ.Services;

namespace RabbitMQ.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController(IMessageProducer messageProducer) : ControllerBase
    {
        public static readonly List<Booking> bookings = new List<Booking>();
        [HttpPost]
        public IActionResult CreateBooking(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            bookings.Add(booking);
            messageProducer.SendMessage<Booking>(booking);

            return Ok(booking);
        }
    }
}

using ApartmentRental_BusinessLayer;
using ApartmentRental_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ApartmentRental_Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/RentalBookings")]
    public class RentalBookingsController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllBookings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<RentalBookingDTO>> GetAllBookings()
        {
            List<RentalBookingDTO> bookings = clsRentalBooking.GetAllBookings();
            if (bookings.Count == 0)
                return NotFound("No Bookings Found!");

            return Ok(bookings);
        }

        [HttpGet("{id}", Name = "GetBookingById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<RentalBookingDTO> GetBookingById(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            clsRentalBooking booking = clsRentalBooking.FindByID(id);
            if (booking == null)
                return NotFound($"Booking with ID {id} not found.");

            return Ok(booking.RentalBookingDTO);
        }

        [HttpPost(Name = "AddBooking")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<RentalBookingDTO> AddBooking(RentalBookingDTO newBookingDTO)
        {
            if (newBookingDTO == null || newBookingDTO.CustomerID < 1 || newBookingDTO.ApartmentID < 1)
                return BadRequest("Invalid booking data.");

            clsRentalBooking booking = new clsRentalBooking(newBookingDTO);
            booking.Mode = clsRentalBooking.enMode.AddNew;
            booking.Save();

            newBookingDTO.BookingID = booking.BookingID;

            return CreatedAtRoute("GetBookingById", new { id = newBookingDTO.BookingID }, newBookingDTO);
        }

        [HttpPut("{id}", Name = "UpdateBooking")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<RentalBookingDTO> UpdateBooking(int id, RentalBookingDTO updatedBookingDTO)
        {
            if (id < 1 || updatedBookingDTO == null)
                return BadRequest("Invalid booking data.");

            clsRentalBooking booking = clsRentalBooking.FindByID(id);
            if (booking == null)
                return NotFound($"Booking with ID {id} not found.");

            booking.UserID = updatedBookingDTO.UserID;
            booking.CustomerID = updatedBookingDTO.CustomerID;
            booking.ApartmentID = updatedBookingDTO.ApartmentID;
            booking.StartDate = updatedBookingDTO.StartDate;
            booking.EndDate = updatedBookingDTO.EndDate;
            booking.InitialTotalDueAmount = updatedBookingDTO.InitialTotalDueAmount;
            booking.InitialCheckNotes = updatedBookingDTO.InitialCheckNotes;
            booking.BookingType = updatedBookingDTO.BookingType;
            booking.PeriodFee = updatedBookingDTO.PeriodFee;
            booking.RentalPrice = updatedBookingDTO.RentalPrice;
            booking.PaymentDetails = updatedBookingDTO.PaymentDetails;


            booking.Save();

            return Ok(booking.RentalBookingDTO);
        }

        [HttpDelete("{id}", Name = "DeleteBooking")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteBooking(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            if (clsRentalBooking.DeleteBooking(id))
                return Ok($"Booking with ID {id} has been deleted.");
            else
                return NotFound($"Booking with ID {id} not found. No rows deleted!");
        }
    }
}

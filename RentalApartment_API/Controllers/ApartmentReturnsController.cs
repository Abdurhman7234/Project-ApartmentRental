using ApartmentRental_BusinessLayer;
using ApartmentRental_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ApartmentRental_Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/ApartmentReturns")]
    public class ApartmentReturnsController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllReturns")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ApartmentReturnDTO>> GetAllReturns()
        {
            List<ApartmentReturnDTO> returns = clsApartmentReturn.GetAllReturns();
            if (returns.Count == 0)
                return NotFound("No Apartment Returns Found!");

            return Ok(returns);
        }

        [HttpGet("{bookingId}", Name = "GetReturnByBookingId")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ApartmentReturnDTO> GetReturnById(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            clsApartmentReturn apartmentReturn = clsApartmentReturn.FindByID(id);
            if (apartmentReturn == null)
                return NotFound($"Apartment Return with ID {id} not found.");

            return Ok(apartmentReturn.ApartmentReturnDTO);
        }

        [HttpPost(Name = "AddReturn")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ApartmentReturnDTO> AddReturn(ApartmentReturnDTO newReturnDTO)
        {
            if (newReturnDTO == null || newReturnDTO.BookingID < 1 || newReturnDTO.UserID < 1)
                return BadRequest("Invalid return data.");

            clsApartmentReturn apartmentReturn = new clsApartmentReturn(newReturnDTO);
            apartmentReturn.Mode = clsApartmentReturn.enMode.AddNew;
            apartmentReturn.Save();

            newReturnDTO.ReturnID = apartmentReturn.ReturnID;

            return CreatedAtRoute("GetReturnById", new { id = newReturnDTO.ReturnID }, newReturnDTO);
        }

        [HttpPut("{id}", Name = "UpdateReturn")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ApartmentReturnDTO> UpdateReturn(int id, ApartmentReturnDTO updatedReturnDTO)
        {
            if (id < 1 || updatedReturnDTO == null)
                return BadRequest("Invalid return data.");

            clsApartmentReturn apartmentReturn = clsApartmentReturn.FindByID(id);
            if (apartmentReturn == null)
                return NotFound($"Apartment Return with ID {id} not found.");

            apartmentReturn.BookingID = updatedReturnDTO.BookingID;
            apartmentReturn.ActualReturnDate = updatedReturnDTO.ActualReturnDate;
            apartmentReturn.FinalCheckNotes = updatedReturnDTO.FinalCheckNotes;
            apartmentReturn.AdditionalCharges = updatedReturnDTO.AdditionalCharges;
            apartmentReturn.ActualTotalDueAmount = updatedReturnDTO.ActualTotalDueAmount;
            apartmentReturn.TotalRemaining = updatedReturnDTO.TotalRemaining;
            apartmentReturn.TotalRefundedAmount = updatedReturnDTO.TotalRefundedAmount;
            apartmentReturn.UserID = updatedReturnDTO.UserID;

            apartmentReturn.Save();

            return Ok(apartmentReturn.ApartmentReturnDTO);
        }

        [HttpDelete("{id}", Name = "DeleteReturn")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteReturn(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            if (clsApartmentReturn.DeleteReturn(id))
                return Ok($"Apartment Return with ID {id} has been deleted.");
            else
                return NotFound($"Apartment Return with ID {id} not found. No rows deleted!");
        }

        [HttpGet("IsReturnExistByBookingID", Name = "IsReturnExistByBookingID")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult IsReturnExistByBookingID(int bookingID)
        {
            if (bookingID < 1)
                return BadRequest($"Invalid Booking ID {bookingID}");

            if (clsApartmentReturn.IsReturnExistByBookingID(bookingID))
                return Ok(true);
            else
                return NotFound($"Apartment Return with Booking ID {bookingID} not found.");
        }
    }
}

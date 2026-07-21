using ApartmentRental_BusinessLayer;
using ApartmentRental_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ApartmentRental_Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/Apartments")]
    public class ApartmentsController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllApartments")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ApartmentDTO>> GetAllApartments()
        {
            List<ApartmentDTO> apartments = clsApartment.GetAllApartments();
            if (apartments.Count == 0)
                return NotFound("No Apartments Found!");

            return Ok(apartments);
        }

        [HttpGet("{id}", Name = "GetApartmentById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ApartmentDTO> GetApartmentById(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            clsApartment apartment = clsApartment.FindByID(id);
            if (apartment == null)
                return NotFound($"Apartment with ID {id} not found.");

            return Ok(apartment.ApartmentDTO);
        }

        [HttpPost(Name = "AddApartment")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ApartmentDTO> AddApartment(ApartmentDTO newApartmentDTO)
        {
            if (newApartmentDTO == null || newApartmentDTO.SizeM2 <= 0 || newApartmentDTO.RentPricePerMonth <= 0)
                return BadRequest("Invalid apartment data.");

            clsApartment apartment = new clsApartment(newApartmentDTO);
            apartment.Mode = clsApartment.enMode.AddNew;

            if (apartment.Save())
            {
                newApartmentDTO.ApartmentID = apartment.ApartmentID;

                return CreatedAtRoute("GetApartmentById", new { id = newApartmentDTO.ApartmentID }, newApartmentDTO);
            }
            else
            {
                return BadRequest($"Error Not Added");
            }

            
        }

        [HttpPut("{id}", Name = "UpdateApartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ApartmentDTO> UpdateApartment(int id, ApartmentDTO updatedApartmentDTO)
        {
            if (id < 1 || updatedApartmentDTO == null || updatedApartmentDTO.SizeM2 <= 0)
                return BadRequest("Invalid apartment data.");

            clsApartment apartment = clsApartment.FindByID(id);
            if (apartment == null)
                return NotFound($"Apartment with ID {id} not found.");

            apartment.BuildingID = updatedApartmentDTO.BuildingID;
            apartment.TypeID = updatedApartmentDTO.TypeID;
            apartment.Size_m2 = updatedApartmentDTO.SizeM2;
            apartment.RentPricePerMonth = updatedApartmentDTO.RentPricePerMonth;
            apartment.RentPricePerDay = updatedApartmentDTO.RentPricePerDay;
            apartment.IsAvailable = updatedApartmentDTO.IsAvailable;
            apartment.Bedrooms = updatedApartmentDTO.Bedrooms;
            apartment.Bathrooms = updatedApartmentDTO.Bathrooms;
            apartment.HasBalcony = updatedApartmentDTO.HasBalcony;
            apartment.Furnished = updatedApartmentDTO.Furnished;
            apartment.HasInternet = updatedApartmentDTO.HasInternet;
            apartment.Parking = updatedApartmentDTO.Parking;
            apartment.Elevator = updatedApartmentDTO.Elevator;
            apartment.Notes = updatedApartmentDTO.Notes;
            apartment.Description = updatedApartmentDTO.Description;

            if(apartment.Save())
            {
                return Ok(apartment.ApartmentDTO);
            }
            else
            {
                return BadRequest($"Error Not Updated {id}");
            }

            
        }

        [HttpDelete("{id}", Name = "DeleteApartment")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteApartment(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            if (clsApartment.DeleteApartment(id))
                return Ok($"Apartment with ID {id} has been deleted.");
            else
                return NotFound($"Apartment with ID {id} not found. No rows deleted!");
        }
    }
}

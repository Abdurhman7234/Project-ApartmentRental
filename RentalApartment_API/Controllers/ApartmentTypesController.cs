using ApartmentRental_BusinessLayer;
using ApartmentRental_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ApartmentRental_Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/ApartmentTypes")]
    public class ApartmentTypesController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllApartmentTypes")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<ApartmentTypeDTO>> GetAllApartmentTypes()
        {
            List<ApartmentTypeDTO> types = clsApartmentType.GetAllApartmentTypes();
            if (types.Count == 0)
                return NotFound("No Apartment Types Found!");

            return Ok(types);
        }

        [HttpGet("{id}", Name = "GetApartmentTypeById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ApartmentTypeDTO> GetApartmentTypeById(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            clsApartmentType type = clsApartmentType.FindByID(id);
            if (type == null)
                return NotFound($"Apartment Type with ID {id} not found.");

            return Ok(type.ApartmentTypeDTO);
        }

        [HttpPost(Name = "AddApartmentType")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<ApartmentTypeDTO> AddApartmentType(ApartmentTypeDTO newTypeDTO)
        {
            if (newTypeDTO == null || string.IsNullOrEmpty(newTypeDTO.ApartmentType))
                return BadRequest("Invalid apartment type data.");

            clsApartmentType type = new clsApartmentType(newTypeDTO);
            type.Mode = clsApartmentType.enMode.AddNew;
            type.Save();

            newTypeDTO.TypeID = type.TypeID;

            return CreatedAtRoute("GetApartmentTypeById", new { id = newTypeDTO.TypeID }, newTypeDTO);
        }

        [HttpPut("{id}", Name = "UpdateApartmentType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<ApartmentTypeDTO> UpdateApartmentType(int id, ApartmentTypeDTO updatedTypeDTO)
        {
            if (id < 1 || updatedTypeDTO == null || string.IsNullOrEmpty(updatedTypeDTO.ApartmentType))
                return BadRequest("Invalid apartment type data.");

            clsApartmentType type = clsApartmentType.FindByID(id);
            if (type == null)
                return NotFound($"Apartment Type with ID {id} not found.");

            type.ApartmentType = updatedTypeDTO.ApartmentType;

            type.Save();

            return Ok(type.ApartmentTypeDTO);
        }

        [HttpDelete("{id}", Name = "DeleteApartmentType")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteApartmentType(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            if (clsApartmentType.DeleteApartmentType(id))
                return Ok($"Apartment Type with ID {id} has been deleted.");
            else
                return NotFound($"Apartment Type with ID {id} not found. No rows deleted!");
        }
    }
}

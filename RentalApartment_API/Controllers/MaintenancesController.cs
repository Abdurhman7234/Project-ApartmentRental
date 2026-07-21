using ApartmentRental_BusinessLayer;
using ApartmentRental_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ApartmentRental_Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/Maintenances")]
    public class MaintenancesController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllMaintenances")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<MaintenanceDTO>> GetAllMaintenances()
        {
            List<MaintenanceDTO> maintenances = clsMaintenance.GetAllMaintenances();
            if (maintenances.Count == 0)
                return NotFound("No Maintenances Found!");

            return Ok(maintenances);
        }

        [HttpGet("{id}", Name = "GetMaintenanceById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<MaintenanceDTO> GetMaintenanceById(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            clsMaintenance maintenance = clsMaintenance.FindByID(id);
            if (maintenance == null)
                return NotFound($"Maintenance with ID {id} not found.");

            return Ok(maintenance.MaintenanceDTO);
        }

        [HttpPost(Name = "AddMaintenance")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<MaintenanceDTO> AddMaintenance(MaintenanceDTO newMaintenanceDTO)
        {
            if (newMaintenanceDTO == null || newMaintenanceDTO.ApartmentID < 1 || string.IsNullOrEmpty(newMaintenanceDTO.Description))
                return BadRequest("Invalid maintenance data.");

            clsMaintenance maintenance = new clsMaintenance(newMaintenanceDTO);
            maintenance.Mode = clsMaintenance.enMode.AddNew;
            maintenance.Save();

            newMaintenanceDTO.MaintenanceID = maintenance.MaintenanceID;

            return CreatedAtRoute("GetMaintenanceById", new { id = newMaintenanceDTO.MaintenanceID }, newMaintenanceDTO);
        }

        [HttpPut("{id}", Name = "UpdateMaintenance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<MaintenanceDTO> UpdateMaintenance(int id, MaintenanceDTO updatedMaintenanceDTO)
        {
            if (id < 1 || updatedMaintenanceDTO == null)
                return BadRequest("Invalid maintenance data.");

            clsMaintenance maintenance = clsMaintenance.FindByID(id);
            if (maintenance == null)
                return NotFound($"Maintenance with ID {id} not found.");

            maintenance.ApartmentID = updatedMaintenanceDTO.ApartmentID;
            maintenance.Description = updatedMaintenanceDTO.Description;
            maintenance.MaintenanceDate = updatedMaintenanceDTO.MaintenanceDate;
            maintenance.Cost = updatedMaintenanceDTO.Cost;

            maintenance.Save();

            return Ok(maintenance.MaintenanceDTO);
        }

        [HttpDelete("{id}", Name = "DeleteMaintenance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteMaintenance(int id)
        { 
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            if (clsMaintenance.DeleteMaintenance(id))
                return Ok($"Maintenance with ID {id} has been deleted.");
            else
                return NotFound($"Maintenance with ID {id} not found. No rows deleted!");
        }

        [HttpPut("End/{id}", Name = "EndMaintenance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult EndMaintenance(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            if (clsMaintenance.EndMaintenance(id))
                return Ok($"Maintenance with ID {id} has been ended.");
            else
                return NotFound($"Maintenance with ID {id} not found or already ended.");
        }
    }
}

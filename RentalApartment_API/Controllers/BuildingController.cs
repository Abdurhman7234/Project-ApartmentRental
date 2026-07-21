using ApartmentRental_BusinessLayer;
using ApartmentRental_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ApartmentRental_Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/Buildings")]
    public class BuildingsController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllBuildings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<BuildingDTO>> GetAllBuildings()
        {
            List<BuildingDTO> buildings = clsBuilding.GetAllBuildings();
            if (buildings.Count == 0)
                return NotFound("No Buildings Found!");

            return Ok(buildings);
        }

        [HttpGet("{id}", Name = "GetBuildingById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<BuildingDTO> GetBuildingById(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            clsBuilding building = clsBuilding.FindByID(id);
            if (building == null)
                return NotFound($"Building with ID {id} not found.");

            return Ok(building.BuildingDTO);
        }

        [HttpPost(Name = "AddBuilding")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<BuildingDTO> AddBuilding(BuildingDTO newBuildingDTO)
        {
            if (newBuildingDTO == null || string.IsNullOrEmpty(newBuildingDTO.Name) || newBuildingDTO.FloorsCount <= 0)
                return BadRequest("Invalid building data.");

            clsBuilding building = new clsBuilding(newBuildingDTO);
            building.Mode = clsBuilding.enMode.AddNew;
            building.Save();

            newBuildingDTO.BuildingID = building.BuildingID;

            return CreatedAtRoute("GetBuildingById", new { id = newBuildingDTO.BuildingID }, newBuildingDTO);
        }

        [HttpPut("{id}", Name = "UpdateBuilding")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<BuildingDTO> UpdateBuilding(int id, BuildingDTO updatedBuildingDTO)
        {
            if (id < 1 || updatedBuildingDTO == null || string.IsNullOrEmpty(updatedBuildingDTO.Name))
                return BadRequest("Invalid building data.");

            clsBuilding building = clsBuilding.FindByID(id);
            if (building == null)
                return NotFound($"Building with ID {id} not found.");

            building.Name = updatedBuildingDTO.Name;
            building.FloorsCount = updatedBuildingDTO.FloorsCount;
            building.ConstructionYear = updatedBuildingDTO.ConstructionYear;
            building.TotalApartments = updatedBuildingDTO.TotalApartments;
            building.Location = updatedBuildingDTO.Location;

            building.Save();

            return Ok(building.BuildingDTO);
        }

        [HttpDelete("{id}", Name = "DeleteBuilding")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteBuilding(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            if (clsBuilding.DeleteBuilding(id))
                return Ok($"Building with ID {id} has been deleted.");
            else
                return NotFound($"Building with ID {id} not found. No rows deleted!");
        }
    }
}

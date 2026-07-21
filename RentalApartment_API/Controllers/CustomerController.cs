using ApartmentRental_BusinessLayer;
using ApartmentRental_DataAccessLayer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ApartmentRental_Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/Customers")]
    public class CustomersController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllCustomers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<CustomerDTO>> GetAllCustomers()
        {
            List<CustomerDTO> customers = clsCustomer.GetAllCustomers();
            if (customers.Count == 0)
                return NotFound("No Customers Found!");

            return Ok(customers);
        }

        [HttpGet("{id}", Name = "GetCustomerById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CustomerDTO> GetCustomerById(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            clsCustomer customer = clsCustomer.FindByID(id);
            if (customer == null)
                return NotFound($"Customer with ID {id} not found.");

            return Ok(customer.CustomerDTO);
        }

        [HttpPost(Name = "AddCustomer")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<CustomerDTO> AddCustomer(CustomerDTO newCustomerDTO)
        {
            if (newCustomerDTO == null || string.IsNullOrEmpty(newCustomerDTO.Name) || string.IsNullOrEmpty(newCustomerDTO.Phone))
                return BadRequest("Invalid customer data.");

            clsCustomer customer = new clsCustomer(newCustomerDTO);
            customer.Mode = clsCustomer.enMode.AddNew;
            customer.Save();

            newCustomerDTO.CustomerID = customer.CustomerID;

            return CreatedAtRoute("GetCustomerById", new { id = newCustomerDTO.CustomerID }, newCustomerDTO);
        }

        [HttpPut("{id}", Name = "UpdateCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<CustomerDTO> UpdateCustomer(int id, CustomerDTO updatedCustomerDTO)
        {
            if (id < 1 || updatedCustomerDTO == null || string.IsNullOrEmpty(updatedCustomerDTO.Name))
                return BadRequest("Invalid customer data.");

            clsCustomer customer = clsCustomer.FindByID(id);
            if (customer == null)
                return NotFound($"Customer with ID {id} not found.");

            customer.Name = updatedCustomerDTO.Name;
            customer.Phone = updatedCustomerDTO.Phone;
            customer.NationalNum = updatedCustomerDTO.NationalNum;
            customer.NumberOfRentedApartments = updatedCustomerDTO.NumberOfRentedApartments;

            customer.Save();

            return Ok(customer.CustomerDTO);
        }

        [HttpDelete("{id}", Name = "DeleteCustomer")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult DeleteCustomer(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            if (clsCustomer.DeleteCustomer(id))
                return Ok($"Customer with ID {id} has been deleted.");
            else
                return BadRequest($"Customer was not deleted because it has data linked to it.");
        }
    }
}

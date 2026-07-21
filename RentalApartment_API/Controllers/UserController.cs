using ApartmentRental_BusinessLayer;
using ApartmentRental_DataAccessLayer;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace ApartmentRental_Api.Controllers
{
    //public class LoginRequest
    //{
    //    public int UserID { get; set; }
    //    public string Password { get; set; }
    //}



    [ApiController]
    [Route("api/Users")]
    public class UsersController : ControllerBase
    {
        [HttpGet("All", Name = "GetAllUsers")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<IEnumerable<UserDTO>> GetAllUsers()
        {
            List<UserDTO> users = clsUser.GetAllUsers();
            if (users.Count == 0)
                return NotFound("No Users Found!");

            return Ok(users);
        }

        [HttpGet("GetUserById", Name = "GetUserById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDTO> GetUserById(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            clsUser user = clsUser.FindByID(id);
            if (user == null)
                return NotFound($"User with ID {id} not found.");

            return Ok(user.UserDTO);
        }

        //[HttpPost("Login", Name = "Login")]
        //public ActionResult Login([FromBody] LoginRequest request)
        //{
        //    if (request.UserID < 1)
        //        return BadRequest("Invalid ID");

        //    if (string.IsNullOrEmpty(request.Password))
        //        return BadRequest("Invalid password");

        //    clsUser user = clsUser.FindByID(request.UserID);

        //    if (user == null)
        //        return NotFound("User not found");

        //    // 🔐 هنا المفروض تستخدم Hash (مهم جداً)
        //    if (user.Password != request.Password)
        //        return Unauthorized("Wrong password");

        //    return Ok(new
        //    {
        //        message = "Login success",
        //        userID = user.UserID,
        //        name = user.Name
        //    });
        //}

        [HttpGet("ByName/{name}", Name = "GetUserByName")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDTO> GetUserByName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return BadRequest("Invalid name.");

            clsUser user = clsUser.FindByName(name);
            if (user == null)
                return NotFound($"User with name '{name}' not found.");

            return Ok(user.UserDTO);
        }

        [HttpGet("IsUserExist", Name = "IsUserExist")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult IsUserExist(int ID)
        {
            if (ID < 1)
                return BadRequest($"Invalid ID {ID}");

            if (clsUser.IsUserExist(ID))
                return Ok(true);
            else
                return NotFound($"User with ID {ID} not found.");
        }

        [HttpPost(Name = "AddUser")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<UserDTO> AddUser(UserDTO newUserDTO)
        {
            if (newUserDTO == null || string.IsNullOrEmpty(newUserDTO.Name) || string.IsNullOrEmpty(newUserDTO.Password))
                return BadRequest("Invalid user data.");

            clsUser user = new clsUser(newUserDTO);
            user.Mode = clsUser.enMode.AddNew;
            user.Save();

            newUserDTO.UserID = user.UserID;

            return CreatedAtRoute("GetUserById", new { id = newUserDTO.UserID }, newUserDTO);
        }

        [HttpPut("{id}", Name = "UpdateUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<UserDTO> UpdateUser(int id, UserDTO updatedUserDTO)
        {
            if (id < 1 || updatedUserDTO == null || string.IsNullOrEmpty(updatedUserDTO.Name))
                return BadRequest("Invalid user data.");

            clsUser user = clsUser.FindByID(id);
            if (user == null)
                return NotFound($"User with ID {id} not found.");

            user.Name = updatedUserDTO.Name;
            user.Phone = updatedUserDTO.Phone;
            user.Password = updatedUserDTO.Password;

            user.Save();

            return Ok(user.UserDTO);
        }

        [HttpDelete("{id}", Name = "DeleteUser")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteUser(int id)
        {
            if (id < 1)
                return BadRequest($"Invalid ID {id}");

            if (clsUser.DeleteUser(id))
                return Ok($"User with ID {id} has been deleted.");
            else
                return NotFound($"User with ID {id} not found. No rows deleted!");
        }
    }
}

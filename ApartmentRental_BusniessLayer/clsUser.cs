using System;
using System.Collections.Generic;
using ApartmentRental_DataAccessLayer;

namespace ApartmentRental_BusinessLayer
{
    public class clsUser
    {
        public UserDTO UserDTO
        {
            get
            {
                return new UserDTO(
                    this.UserID,
                    this.Name,
                    this.Phone,
                    this.Password
                );
            }
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int UserID { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }

        // Empty Constructor
        public clsUser()
        {
            this.UserID = -1;
            this.Name = "";
            this.Phone = "";
            this.Password = "";

            Mode = enMode.AddNew;
        }

        // Constructor with DTO (for existing record)
        public clsUser(UserDTO user)
        {
            this.UserID = user.UserID;
            this.Name = user.Name;
            this.Phone = user.Phone;
            this.Password = user.Password;

            Mode = enMode.Update;
        }

        // Private Methods
        private bool _AddNewUser()
        {
            this.UserID = clsUserData.AddNewUser(UserDTO);
            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(UserDTO);
        }

        // Save Method
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateUser();
            }
            return false;
        }

        // Static Methods
        public static clsUser FindByID(int ID)
        {
            UserDTO userDTO = clsUserData.GetUserInfoByID(ID);

            if (userDTO != null)
            {
                return new clsUser(userDTO);
            }
            return null;
        }

        public static clsUser FindByName(string Name)
        {
            UserDTO userDTO = clsUserData.GetUserInfoByName(Name);

            if (userDTO != null)
            {
                return new clsUser(userDTO);
            }
            return null;
        }

        public static List<UserDTO> GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static bool IsUserExist(int ID)
        {
            return clsUserData.IsUserExist(ID);
        }

        public static clsUser Login(int UserID, string Password)
        {
            clsUser user = FindByID(UserID);
            if (user.Password == BCrypt.Net.BCrypt.HashPassword(Password))
            {
                return user;
            }
            else
            {
                return null;
            }
        }

    }
}

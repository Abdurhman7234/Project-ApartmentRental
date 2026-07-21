using System;
using System.Collections.Generic;
using ApartmentRental_DataAccessLayer;

namespace ApartmentRental_BusinessLayer
{
    public class clsApartmentType
    {
        public ApartmentTypeDTO ApartmentTypeDTO
        {
            get
            {
                return new ApartmentTypeDTO(
                    this.TypeID,
                    this.ApartmentType
                );
            }
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int TypeID { get; set; }
        public string ApartmentType { get; set; }

        // Empty Constructor
        public clsApartmentType()
        {
            this.TypeID = -1;
            this.ApartmentType = null;

            Mode = enMode.AddNew;
        }

        // Constructor with DTO (for existing record)
        public clsApartmentType(ApartmentTypeDTO type)
        {
            this.TypeID = type.TypeID;
            this.ApartmentType = type.ApartmentType;

            Mode = enMode.Update;
        }

        // Private Methods
        private bool _AddNewApartmentType()
        {
            this.TypeID = clsApartmentTypesData.AddNewApartmentType(ApartmentTypeDTO);
            return (this.TypeID != -1);
        }

        private bool _UpdateApartmentType()
        {
            return clsApartmentTypesData.UpdateApartmentType(ApartmentTypeDTO);
        }

        // Save Method
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApartmentType())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateApartmentType();
            }
            return false;
        }

        // Static Methods
        public static clsApartmentType FindByID(int ID)
        {
            ApartmentTypeDTO typeDTO = clsApartmentTypesData.GetApartmentTypeByID(ID);

            if (typeDTO != null)
            {
                return new clsApartmentType(typeDTO);
            }
            return null;
        }

        public static List<ApartmentTypeDTO> GetAllApartmentTypes()
        {
            return clsApartmentTypesData.GetAllApartmentTypes();
        }

        public static bool DeleteApartmentType(int TypeID)
        {
            return clsApartmentTypesData.DeleteApartmentType(TypeID);
        }

    }
}

using System;
using System.Data;
using ApartmentRental_DataAccessLayer;

namespace ApartmentRental_BusinessLayer
{
    public class clsApartment
    {

        public ApartmentDTO ApartmentDTO
        {
            get
            {
                return new ApartmentDTO(
                    this.ApartmentID,
                    this.BuildingID,
                    this.TypeID,
                    this.Size_m2,
                    this.RentPricePerMonth,
                    this.RentPricePerDay,
                    this.IsAvailable,
                    this.Bedrooms,
                    this.Bathrooms,
                    this.HasBalcony,
                    this.Furnished,
                    this.HasInternet,
                    this.Parking,
                    this.Elevator,
                    this.Notes,
                    this.Description
                );
            }
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ApartmentID { get; set; }
        public int BuildingID { get; set; }
        public int TypeID { get; set; }
        public int Size_m2 { get; set; }
        public decimal RentPricePerMonth { get; set; }
        public decimal RentPricePerDay { get; set; }
        public bool IsAvailable { get; set; }
        public short Bedrooms { get; set; }
        public short Bathrooms { get; set; }
        public bool HasBalcony { get; set; }
        public bool Furnished { get; set; }
        public bool HasInternet { get; set; }
        public bool Parking { get; set; }
        public bool Elevator { get; set; }
        public string Notes { get; set; }
        public string Description { get; set; }

        // Empty Constructor
        public clsApartment()
        {
            this.ApartmentID = -1;
            this.BuildingID = -1;
            this.TypeID = -1;
            this.Size_m2 = -1;
            this.RentPricePerMonth = -1;
            this.RentPricePerDay = -1;
            this.IsAvailable = false;
            this.Bedrooms = -1;
            this.Bathrooms = -1;
            this.HasBalcony = false;
            this.Furnished = false;
            this.HasInternet = false;
            this.Parking = false;
            this.Elevator = false;
            this.Notes = null;
            this.Description = null;

            Mode = enMode.AddNew;
        }

        // Constructor with parameters (for existing record)
        public clsApartment(ApartmentDTO apartment)
        {
            this.ApartmentID = apartment.ApartmentID;
            this.BuildingID = apartment.BuildingID;
            this.TypeID = apartment.TypeID;
            this.Size_m2 = apartment.SizeM2;
            this.RentPricePerMonth =  apartment.RentPricePerMonth;
            this.RentPricePerDay = apartment.RentPricePerDay;
            this.IsAvailable = apartment.IsAvailable;
            this.Bedrooms = apartment.Bedrooms;
            this.Bathrooms = apartment.Bathrooms;
            this.HasBalcony = apartment.HasBalcony;
            this.Furnished = apartment.Furnished;
            this.HasInternet = apartment.HasInternet;
            this.Parking = apartment.Parking;
            this.Elevator = apartment.Elevator;
            this.Notes = apartment.Notes;
            this.Description = apartment.Description;

            Mode = enMode.Update;
        }

        // Private Methods
        private bool _AddNewApartment()
        {
            this.ApartmentID = clsApartmentData.AddNewApartment(ApartmentDTO);

            return (this.ApartmentID != -1);
        }

        private bool _UpdateApartment()
        {
            return clsApartmentData.UpdateApartment(ApartmentDTO);
        }

        // Save Method
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApartment())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _UpdateApartment();
            }

            return false;
        }

        // Static Methods
        public static clsApartment FindByID(int ID)
        {
            ApartmentDTO apartmentDTO = clsApartmentData.GetApartmentInfoByID(ID);

            if(apartmentDTO != null)
            {
                return new clsApartment(apartmentDTO);
            }
            else
            {
                return null;
            }
        }

        public static List<ApartmentDTO> GetAllApartments()
        {
            return clsApartmentData.GetAllApartments();
        }

        public static bool DeleteApartment(int ApartmentID)
        {
            return clsApartmentData.DeleteApartment(ApartmentID);
        }

        public static bool IsApartmentExist(int ID)
        {
            return clsApartmentData.IsApartmentExist(ID);
        }
    }
}

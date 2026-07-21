using System;
using System.Collections.Generic;
using ApartmentRental_DataAccessLayer;

namespace ApartmentRental_BusinessLayer
{
    public class clsApartmentReturn
    {
        public ApartmentReturnDTO ApartmentReturnDTO
        {
            get
            {
                return new ApartmentReturnDTO(
                    this.ReturnID,
                    this.BookingID,
                    this.ActualReturnDate,
                    this.FinalCheckNotes,
                    this.AdditionalCharges,
                    this.ActualTotalDueAmount,
                    this.TotalRemaining,
                    this.TotalRefundedAmount,
                    this.UserID
                );
            }
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int ReturnID { get; set; }
        public int BookingID { get; set; }
        public DateTime ActualReturnDate { get; set; }
        public string FinalCheckNotes { get; set; }
        public decimal AdditionalCharges { get; set; }
        public decimal ActualTotalDueAmount { get; set; }
        public decimal TotalRemaining { get; set; }
        public decimal TotalRefundedAmount { get; set; }
        public int UserID { get; set; }

        // Empty Constructor
        public clsApartmentReturn()
        {
            this.ReturnID = -1;
            this.BookingID = -1;
            this.ActualReturnDate = DateTime.Now;
            this.FinalCheckNotes = "";
            this.AdditionalCharges = -1;
            this.TotalRefundedAmount = -1;
            this.UserID = -1;

            Mode = enMode.AddNew;
        }

        // Constructor with DTO (for existing record)
        public clsApartmentReturn(ApartmentReturnDTO apartmentReturn)
        {
            this.ReturnID = apartmentReturn.ReturnID;
            this.BookingID = apartmentReturn.BookingID;
            this.ActualReturnDate = apartmentReturn.ActualReturnDate;
            this.FinalCheckNotes = apartmentReturn.FinalCheckNotes;
            this.AdditionalCharges = apartmentReturn.AdditionalCharges;
            this.ActualTotalDueAmount = apartmentReturn.ActualTotalDueAmount;
            this.TotalRemaining = apartmentReturn.TotalRemaining;
            this.TotalRefundedAmount = apartmentReturn.TotalRefundedAmount;
            this.UserID = apartmentReturn.UserID;

            Mode = enMode.Update;
        }

        // Private Methods
        private bool _AddNewReturn()
        {
            this.ReturnID = clsApartmentReturnData.AddNewReturn(ApartmentReturnDTO);
            return (this.ReturnID != -1);
        }

        private bool _UpdateReturn()
        {
            return clsApartmentReturnData.UpdateReturn(ApartmentReturnDTO);
        }

        // Save Method
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewReturn())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateReturn();
            }
            return false;
        }

        // Static Methods
        public static clsApartmentReturn FindByID(int ID)
        {
            ApartmentReturnDTO apartmentReturnDTO = clsApartmentReturnData.GetReturnInfoByID(ID);

            if (apartmentReturnDTO != null)
            {
                return new clsApartmentReturn(apartmentReturnDTO);
            }
            return null;
        }

        public static List<ApartmentReturnDTO> GetAllReturns()
        {
            return clsApartmentReturnData.GetAllReturns();
        }

        public static bool DeleteReturn(int ReturnID)
        {
            return clsApartmentReturnData.DeleteReturn(ReturnID);
        }

        public static bool IsReturnExistByBookingID(int bookingID)
        {
            return clsApartmentReturnData.IsReturnExistByBookingID(bookingID);
        }
    }
}

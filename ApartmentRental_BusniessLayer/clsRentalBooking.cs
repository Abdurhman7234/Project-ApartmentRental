using System;
using System.Collections.Generic;
using ApartmentRental_DataAccessLayer;

namespace ApartmentRental_BusinessLayer
{
    public class clsRentalBooking
    {
        public RentalBookingDTO RentalBookingDTO
        {
            get
            {
                return new RentalBookingDTO(
                    this.BookingID,
                    this.UserID,
                    this.CustomerID,
                    this.ApartmentID,
                    this.StartDate,
                    this.EndDate,
                    this.InitialTotalDueAmount,
                    this.InitialCheckNotes,
                    this.BookingType,
                    this.PeriodFee,
                    this.RentalPrice,
                    this.PaymentDetails,
                    this.IsActive
                );
            }
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int BookingID { get; set; }
        public int UserID { get; set; }
        public int CustomerID { get; set; }
        public int ApartmentID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal InitialTotalDueAmount { get; set; }
        public string InitialCheckNotes { get; set; }
        public short BookingType { get; set; }
        public decimal PeriodFee { get; set; }
        public decimal RentalPrice { get; set; }
        public string PaymentDetails { get; set; }
        public bool IsActive { get; set; }
        // Empty Constructor
        public clsRentalBooking()
        {
            this.BookingID = -1;
            this.UserID = -1;
            this.CustomerID = -1;
            this.ApartmentID = -1;
            this.StartDate = DateTime.MinValue;
            this.EndDate = DateTime.MinValue;
            this.InitialTotalDueAmount = 0;
            this.InitialCheckNotes = null;
            this.BookingType = 0;
            this.PeriodFee = 0;
            this.RentalPrice = 0;
            this.PaymentDetails = null;
            this.IsActive = false;

            Mode = enMode.AddNew;
        }

        // Constructor with DTO (for existing record)
        public clsRentalBooking(RentalBookingDTO booking)
        {
            this.BookingID = booking.BookingID;
            this.UserID = booking.UserID;
            this.CustomerID = booking.CustomerID;
            this.ApartmentID = booking.ApartmentID;
            this.StartDate = booking.StartDate;
            this.EndDate = booking.EndDate;
            this.InitialTotalDueAmount = booking.InitialTotalDueAmount;
            this.InitialCheckNotes = booking.InitialCheckNotes;
            this.BookingType = booking.BookingType;
            this.PeriodFee = booking.PeriodFee;
            this.RentalPrice = booking.RentalPrice;
            this.PaymentDetails = booking.PaymentDetails;
            this.IsActive = booking.IsActive;

            Mode = enMode.Update;
        }

        // Private Methods
        private bool _AddNewBooking()
        {
            this.BookingID = clsRentalBookingData.AddNewBooking(RentalBookingDTO);
            return (this.BookingID != -1);
        }

        private bool _UpdateBooking()
        {
            return clsRentalBookingData.UpdateBooking(RentalBookingDTO);
        }

        // Save Method
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewBooking())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateBooking();
            }
            return false;
        }

        // Static Methods
        public static clsRentalBooking FindByID(int ID)
        {
            RentalBookingDTO bookingDTO = clsRentalBookingData.GetBookingInfoByID(ID);

            if (bookingDTO != null)
            {
                return new clsRentalBooking(bookingDTO);
            }
            return null;
        }

        public static List<RentalBookingDTO> GetAllBookings()
        {
            return clsRentalBookingData.GetAllBookings();
        }

        public static bool DeleteBooking(int BookingID)
        {
            return clsRentalBookingData.DeleteBooking(BookingID);
        }

        public static bool IsBookingExist(int ID)
        {
            return clsRentalBookingData.IsBookingExist(ID);
        }
    }
}

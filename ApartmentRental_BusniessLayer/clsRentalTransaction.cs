using System;
using System.Data;
using ApartmentRental_DataAccessLayer;

namespace ApartmentRental_BusinessLayer
{
    public class clsRentalTransaction
    {
        // Properties
        public int TransactionID { get; set; }
        public int BookingID { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal PaidAmount { get; set; }
        public string PaymentDetails { get; set; }
        public int CreatedByUserID { get; set; }

        // Empty Constructor
        public clsRentalTransaction()
        {
            this.TransactionID = -1;
        }

        // Constructor with ID (Load data from DAL)
        public clsRentalTransaction(int ID)
        {
            int bookingID = 0;
            DateTime transactionDate = DateTime.MinValue;
            decimal paidAmount = 0;
            string paymentDetails = null;
            int createdByUserID = 0;

            bool isFound = clsRentalTransactionData.GetTransactionInfoByID(ID, ref bookingID, ref transactionDate,
                ref paidAmount, ref paymentDetails, ref createdByUserID);

            if (isFound)
            {
                this.TransactionID = ID;
                this.BookingID = bookingID;
                this.TransactionDate = transactionDate;
                this.PaidAmount = paidAmount;
                this.PaymentDetails = paymentDetails;
                this.CreatedByUserID = createdByUserID;
            }
            else
            {
                this.TransactionID = -1;
            }
        }

        // Save Method
        public bool Save()
        {
            if (this.TransactionID == -1)
            {
                this.TransactionID = clsRentalTransactionData.AddNewTransaction(
                    this.BookingID,
                    this.TransactionDate,
                    this.PaidAmount,
                    this.PaymentDetails,
                    this.CreatedByUserID
                );

                return this.TransactionID != -1;
            }
            else
            {
                return clsRentalTransactionData.UpdateTransaction(
                    this.TransactionID,
                    this.BookingID,
                    this.TransactionDate,
                    this.PaidAmount,
                    this.PaymentDetails,
                    this.CreatedByUserID
                );
            }
        }

        // Static Methods
        public static clsRentalTransaction FindByID(int ID)
        {
            int bookingID = 0;
            DateTime transactionDate = DateTime.MinValue;
            decimal paidAmount = 0;
            string paymentDetails = null;
            int createdByUserID = 0;

            bool isFound = clsRentalTransactionData.GetTransactionInfoByID(ID, ref bookingID, ref transactionDate,
                ref paidAmount, ref paymentDetails, ref createdByUserID);

            if (isFound)
            {
                return new clsRentalTransaction
                {
                    TransactionID = ID,
                    BookingID = bookingID,
                    TransactionDate = transactionDate,
                    PaidAmount = paidAmount,
                    PaymentDetails = paymentDetails,
                    CreatedByUserID = createdByUserID
                };
            }
            return null;
        }

        public static int AddNewTransaction(int BookingID, DateTime TransactionDate,
            decimal PaidAmount, string PaymentDetails, int CreatedByUserID)
        {
            return clsRentalTransactionData.AddNewTransaction(BookingID, TransactionDate, PaidAmount, PaymentDetails, CreatedByUserID);
        }

        public static bool UpdateTransaction(int TransactionID, int BookingID, DateTime TransactionDate,
            decimal PaidAmount, string PaymentDetails, int CreatedByUserID)
        {
            return clsRentalTransactionData.UpdateTransaction(TransactionID, BookingID, TransactionDate, PaidAmount, PaymentDetails, CreatedByUserID);
        }

        public static bool DeleteTransaction(int TransactionID)
        {
            return clsRentalTransactionData.DeleteTransaction(TransactionID);
        }

        public static DataTable GetAllTransactions()
        {
            return clsRentalTransactionData.GetAllTransactions();
        }

        public static bool IsTransactionExist(int ID)
        {
            return clsRentalTransactionData.IsTransactionExist(ID);
        }
    }
}

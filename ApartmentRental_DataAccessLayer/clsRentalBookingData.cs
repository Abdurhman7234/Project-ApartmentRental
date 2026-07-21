using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ApartmentRental_DataAccessLayer
{
    public class RentalBookingDTO
    {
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

        public RentalBookingDTO(int bookingID, int userID, int customerID, int apartmentID,
            DateTime startDate, DateTime endDate, decimal initialTotalDueAmount,
            string initialCheckNotes, short bookingType, decimal periodFee,decimal rentalPrice, string paymentDetails, bool isActive)
        {
            BookingID = bookingID;
            UserID = userID;
            CustomerID = customerID;
            ApartmentID = apartmentID;
            StartDate = startDate;
            EndDate = endDate;
            InitialTotalDueAmount = initialTotalDueAmount;
            InitialCheckNotes = initialCheckNotes;
            BookingType = bookingType;
            PeriodFee = periodFee;
            RentalPrice = rentalPrice;
            PaymentDetails = paymentDetails;
            IsActive = isActive;
        }
    }

    public class clsRentalBookingData
    {
        public static RentalBookingDTO GetBookingInfoByID(int ID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * , PaymentDetails = (SELECT PaymentDetails from RentalTransaction WHERE BookingID=@BookingID) FROM RentalBooking WHERE BookingID = @BookingID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BookingID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new RentalBookingDTO(
                        reader.GetInt32(reader.GetOrdinal("BookingID")),
                        reader.GetInt32(reader.GetOrdinal("UserID")),
                        reader.GetInt32(reader.GetOrdinal("CustomerID")),
                        reader.GetInt32(reader.GetOrdinal("ApartmentID")),
                        reader.GetDateTime(reader.GetOrdinal("StartDate")),
                        reader.GetDateTime(reader.GetOrdinal("EndDate")),
                        reader.GetDecimal(reader.GetOrdinal("InitialTotalDueAmount")),
                        reader["InitialCheckNotes"] != DBNull.Value ? reader.GetString(reader.GetOrdinal("InitialCheckNotes")) : null,
                        reader.GetInt16(reader.GetOrdinal("BookingType")),
                        reader.GetDecimal(reader.GetOrdinal("PeriodFee")),
                        reader.GetDecimal(reader.GetOrdinal("RentalPrice")),
                        reader.GetString(reader.GetOrdinal("PaymentDetails")),
                        reader.GetBoolean(reader.GetOrdinal("IsActive"))

                    );
                }
                reader.Close();
            }
            catch (Exception) { return null; }
            finally { connection.Close(); }

            return null;
        }

        public static int AddNewBooking(RentalBookingDTO booking)
        {
            int BookingID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);


            string query = @"DECLARE @RentalBookingID INT;

                                 EXEC SP_AddNewRentalBooking
                                    @UserID = @UserID
                                   ,@CustomerID = @CustomerID
                                   ,@ApartmentID=@ApartmentID
                                   ,@StartDate = @StartDate
                                   ,@EndDate=@EndDate
                                   ,@InitialTotalDueAmount=@InitialTotalDueAmount
                                   ,@InitialCheckNotes=@InitialCheckNotes
                                   ,@BookingType = @BookingType
                                   ,@PeriodFee=@PeriodFee
                                   ,@RentalPrice=@RentalPrice
                                   ,@PaymentDetails=@PaymentDetails
                                   ,@NewBookingID = @RentalBookingID OUTPUT;
                                 
                                   SELECT @RentalBookingID as NewBookingID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", booking.UserID);
            command.Parameters.AddWithValue("@CustomerID", booking.CustomerID);
            command.Parameters.AddWithValue("@ApartmentID", booking.ApartmentID);
            command.Parameters.AddWithValue("@StartDate", booking.StartDate);
            command.Parameters.AddWithValue("@EndDate", booking.EndDate);
            command.Parameters.AddWithValue("@InitialTotalDueAmount", booking.InitialTotalDueAmount);
            command.Parameters.AddWithValue("@InitialCheckNotes", booking.InitialCheckNotes ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@BookingType", booking.BookingType);
            command.Parameters.AddWithValue("@PeriodFee", booking.PeriodFee);
            command.Parameters.AddWithValue("@RentalPrice", booking.RentalPrice);
            command.Parameters.AddWithValue("@PaymentDetails", booking.PaymentDetails);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    BookingID = insertedID;
                }
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return BookingID;
        }

        public static bool UpdateBooking(RentalBookingDTO booking)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"EXEC SP_UpdateRentalBooking 
                            @UserID,
                            @CustomerID,
                            @ApartmentID,
                            @StartDate,
                            @EndDate,
                            @InitialTotalDueAmount,
                            @InitialCheckNotes,
                            @BookingType,
                            @PeriodFee,
                            @RentalPrice,
                            @PaymentDetails,
                            @BookingID";



            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BookingID", booking.BookingID);
            command.Parameters.AddWithValue("@UserID", booking.UserID);
            command.Parameters.AddWithValue("@CustomerID", booking.CustomerID);
            command.Parameters.AddWithValue("@ApartmentID", booking.ApartmentID);
            command.Parameters.AddWithValue("@StartDate", booking.StartDate);
            command.Parameters.AddWithValue("@EndDate", booking.EndDate);
            command.Parameters.AddWithValue("@InitialTotalDueAmount", booking.InitialTotalDueAmount);
            command.Parameters.AddWithValue("@InitialCheckNotes", booking.InitialCheckNotes ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@BookingType", booking.BookingType);
            command.Parameters.AddWithValue("@PeriodFee", booking.PeriodFee);
            command.Parameters.AddWithValue("@RentalPrice", booking.RentalPrice);
            command.Parameters.AddWithValue("@PaymentDetails", booking.PaymentDetails);


            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { return false; }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static List<RentalBookingDTO> GetAllBookings()
        {
            List<RentalBookingDTO> bookings = new List<RentalBookingDTO>();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * , PaymentDetails = (SELECT PaymentDetails from RentalTransaction WHERE BookingID=RentalBooking.BookingID) FROM RentalBooking";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    bookings.Add(new RentalBookingDTO(
                        reader.GetInt32(reader.GetOrdinal("BookingID")),
                        reader.GetInt32(reader.GetOrdinal("UserID")),
                        reader.GetInt32(reader.GetOrdinal("CustomerID")),
                        reader.GetInt32(reader.GetOrdinal("ApartmentID")),
                        reader.GetDateTime(reader.GetOrdinal("StartDate")),
                        reader.GetDateTime(reader.GetOrdinal("EndDate")),
                        reader.GetDecimal(reader.GetOrdinal("InitialTotalDueAmount")),
                        reader["InitialCheckNotes"] != DBNull.Value ? reader.GetString(reader.GetOrdinal("InitialCheckNotes")) : null,
                        reader.GetInt16(reader.GetOrdinal("BookingType")),
                        reader.GetDecimal(reader.GetOrdinal("PeriodFee")),
                        reader.GetDecimal(reader.GetOrdinal("RentalPrice")),
                        reader.GetString(reader.GetOrdinal("PaymentDetails")),
                        reader.GetBoolean(reader.GetOrdinal("IsActive"))

                    ));
                }
                reader.Close();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return bookings;
        }

        public static bool DeleteBooking(int BookingID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "EXEC SP_DeleteRentalBooking @BookingID = @BookingID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BookingID", BookingID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static bool IsBookingExist(int ID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT Found=1 FROM RentalBooking WHERE BookingID = @BookingID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BookingID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isFound = reader.HasRows;
                reader.Close();
            }
            catch (Exception) { isFound = false; }
            finally { connection.Close(); }

            return isFound;
        }
    }
}
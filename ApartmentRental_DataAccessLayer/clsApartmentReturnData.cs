using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Reflection.PortableExecutable;

namespace ApartmentRental_DataAccessLayer
{
    public class ApartmentReturnDTO
    {
        public int ReturnID { get; set; }
        public int BookingID { get; set; }
        public DateTime ActualReturnDate { get; set; }
        public string FinalCheckNotes { get; set; }
        public decimal AdditionalCharges { get; set; }
        public decimal ActualTotalDueAmount { get; set; }
        public decimal TotalRemaining { get; set; }
        public decimal TotalRefundedAmount { get; set; }

        public int UserID { get; set; }

        public ApartmentReturnDTO(int returnID, int bookingID, DateTime actualReturnDate,
            string finalCheckNotes, decimal additionalCharges , decimal actualTotalDueAmount, decimal totalRemaining
            ,decimal totalRefundedAmount,int userID)
        {
            ReturnID = returnID;
            BookingID = bookingID;
            ActualReturnDate = actualReturnDate;
            FinalCheckNotes = finalCheckNotes;
            AdditionalCharges = additionalCharges;
            ActualTotalDueAmount = actualTotalDueAmount;
            TotalRefundedAmount = totalRefundedAmount;
            TotalRemaining = totalRemaining;

            UserID = userID;
        }
    }

    public class clsApartmentReturnData
    {
        public static ApartmentReturnDTO GetReturnInfoByID(int ID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM ApartmentReturn_View WHERE ReturnID = @ReturnID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ReturnID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new ApartmentReturnDTO(
                        reader.GetInt32(reader.GetOrdinal("ReturnID")),
                        reader.GetInt32(reader.GetOrdinal("BookingID")),
                        reader.GetDateTime(reader.GetOrdinal("ActualReturnDate")),
                        reader["FinalCheckNotes"] != DBNull.Value ? reader.GetString(reader.GetOrdinal("FinalCheckNotes")) : null,
                        reader.GetDecimal(reader.GetOrdinal("AdditionalCharges")),
                        reader.GetDecimal(reader.GetOrdinal("ActualTotalDueAmount")),
                        reader.GetDecimal(reader.GetOrdinal("TotalRemaining")),
                        reader.GetDecimal(reader.GetOrdinal("TotalRefundedAmount")),
                        reader.GetInt32(reader.GetOrdinal("UserID"))
                    );
                }
                reader.Close();
            }
            catch (Exception) { return null; }
            finally { connection.Close(); }

            return null;
        }

        public static int AddNewReturn(ApartmentReturnDTO returnData)
        {
            int ReturnID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"DECLARE @NewReturnID INT;

                  EXEC SP_AddApartmentReturn
                      @UserID = @UserID,
                      @ActualReturnDate = @ActualReturnDate,
                      @FinalCheckNotes = @FinalCheckNotes,
                      @AdditionalCharges = @AdditionalCharges,
                      @ActualTotalDueAmount = @ActualTotalDueAmount,
                      @TotalRemaining = @TotalRemaining,
                      @TotalRefundedAmount = @TotalRefundedAmount,
                      @BookingID = @BookingID,
                      @NewReturnID = @NewReturnID OUTPUT;
                  
                  SELECT @NewReturnID AS NewReturnID;";


            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BookingID", returnData.BookingID);
            command.Parameters.AddWithValue("@ActualReturnDate", returnData.ActualReturnDate);
            command.Parameters.AddWithValue("@FinalCheckNotes", returnData.FinalCheckNotes ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@AdditionalCharges", returnData.AdditionalCharges);
            command.Parameters.AddWithValue("@ActualTotalDueAmount", returnData.ActualTotalDueAmount);
            command.Parameters.AddWithValue("@TotalRemaining", returnData.TotalRemaining);
            command.Parameters.AddWithValue("@TotalRefundedAmount", returnData.TotalRefundedAmount);
            command.Parameters.AddWithValue("@UserID", returnData.UserID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ReturnID = insertedID;
                }
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return ReturnID;
        }

        public static bool UpdateReturn(ApartmentReturnDTO returnData)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE ApartmentReturn
                         SET BookingID=@BookingID,
                             ActualReturnDate=@ActualReturnDate,
                             FinalCheckNotes=@FinalCheckNotes,
                             AdditionalCharges=@AdditionalCharges,
                             RefundAmount=@RefundAmount,
                             UserID=@UserID
                         WHERE ReturnID=@ReturnID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ReturnID", returnData.ReturnID);
            command.Parameters.AddWithValue("@BookingID", returnData.BookingID);
            command.Parameters.AddWithValue("@ActualReturnDate", returnData.ActualReturnDate);
            command.Parameters.AddWithValue("@FinalCheckNotes", returnData.FinalCheckNotes ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@AdditionalCharges",   returnData.AdditionalCharges);
            command.Parameters.AddWithValue("@ActualTotalDueAmount", returnData.ActualTotalDueAmount);
            command.Parameters.AddWithValue("@TotalRemaining", returnData.TotalRemaining);
            command.Parameters.AddWithValue("@TotalRefundedAmount", returnData.TotalRefundedAmount);
            command.Parameters.AddWithValue("@UserID", returnData.UserID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { return false; }
            finally { connection.Close(); }

            return rowsAffected > 0;
        }

        public static List<ApartmentReturnDTO> GetAllReturns()
        {
            List<ApartmentReturnDTO> returns = new List<ApartmentReturnDTO>();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM ApartmentReturn_View";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    returns.Add(new ApartmentReturnDTO(
                        reader.GetInt32(reader.GetOrdinal("ReturnID")),
                        reader.GetInt32(reader.GetOrdinal("BookingID")),
                        reader.GetDateTime(reader.GetOrdinal("ActualReturnDate")),
                        reader["FinalCheckNotes"] != DBNull.Value ? reader.GetString(reader.GetOrdinal("FinalCheckNotes")) : null,
                        reader.GetDecimal(reader.GetOrdinal("AdditionalCharges")),
                        reader.GetDecimal(reader.GetOrdinal("ActualTotalDueAmount")),
                        reader.GetDecimal(reader.GetOrdinal("TotalRemaining")),
                        reader.GetDecimal(reader.GetOrdinal("TotalRefundedAmount")),
                        reader.GetInt32(reader.GetOrdinal("UserID"))
                    ));
                }
                reader.Close();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return returns;
        }

        public static bool DeleteReturn(int ReturnID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"DELETE FROM ApartmentReturn WHERE ReturnID=@ReturnID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ReturnID", ReturnID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return rowsAffected > 0;
        }

        public static bool IsReturnExistByBookingID(int bookingID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT Found = 1 FROM RentalTransaction WHERE BookingID=@BookingID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BookingID", bookingID);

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

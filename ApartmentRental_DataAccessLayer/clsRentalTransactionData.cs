using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ApartmentRental_DataAccessLayer
{
    public class clsRentalTransactionData
    {
        public static bool GetTransactionInfoByID(int ID, ref int BookingID, ref DateTime TransactionDate,
            ref decimal PaidAmount, ref string PaymentDetails, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM RentalTransaction WHERE TransactionID = @TransactionID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TransactionID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                    // The record was found
                    isFound = true;

                    BookingID = (int)reader["BookingID"];
                    TransactionDate = (DateTime)reader["TransactionDate"];
                    PaidAmount = (decimal)reader["PaidAmount"];

                    PaymentDetails = reader["PaymentDetails"] != DBNull.Value ? (string)reader["PaymentDetails"] : null;

                    CreatedByUserID = (int)reader["CreatedByUserID"];

                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }


        public static int AddNewTransaction(int BookingID, DateTime TransactionDate,
            decimal PaidAmount, string PaymentDetails, int CreatedByUserID)
        {
            int TransactionID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO RentalTransaction(BookingID,TransactionDate,PaidAmount,PaymentDetails,CreatedByUserID)
                             VALUES(@BookingID,@TransactionDate,@PaidAmount,@PaymentDetails,@CreatedByUserID);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@BookingID", BookingID);
            command.Parameters.AddWithValue("@TransactionDate", TransactionDate);
            command.Parameters.AddWithValue("@PaidAmount", PaidAmount);

            if (PaymentDetails != null)
                command.Parameters.AddWithValue("@PaymentDetails", PaymentDetails);
            else
                command.Parameters.AddWithValue("@PaymentDetails", System.DBNull.Value);

            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    TransactionID = insertedID;
                }
            }
            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return TransactionID;
        }

        public static bool UpdateTransaction(int TransactionID, int BookingID, DateTime TransactionDate,
            decimal PaidAmount, string PaymentDetails, int CreatedByUserID)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Update  RentalTransaction  
                            set BookingID=@BookingID,
                                TransactionDate=@TransactionDate,
                                PaidAmount=@PaidAmount,
                                PaymentDetails=@PaymentDetails,
                                CreatedByUserID=@CreatedByUserID
                                where TransactionID = @TransactionID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TransactionID", TransactionID);
            command.Parameters.AddWithValue("@BookingID", BookingID);
            command.Parameters.AddWithValue("@TransactionDate", TransactionDate);
            command.Parameters.AddWithValue("@PaidAmount", PaidAmount);

            if (PaymentDetails != null)
                command.Parameters.AddWithValue("@PaymentDetails", PaymentDetails);
            else
                command.Parameters.AddWithValue("@PaymentDetails", System.DBNull.Value);

            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static DataTable GetAllTransactions()
        {

            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM RentalTransaction";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)

                {
                    dt.Load(reader);
                }

                reader.Close();


            }

            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }

            return dt;

        }

        public static bool DeleteTransaction(int TransactionID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Delete RentalTransaction 
                                where TransactionID = @TransactionID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TransactionID", TransactionID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
            }
            finally
            {

                connection.Close();

            }

            return (rowsAffected > 0);

        }

        public static bool IsTransactionExist(int ID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT Found=1 FROM RentalTransaction WHERE TransactionID = @TransactionID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TransactionID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

    }
}
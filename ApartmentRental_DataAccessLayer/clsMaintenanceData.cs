using ApartmentRental_DataAccessLayer;
using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ApartmentRental_DataAccessLayer
{
    public class MaintenanceDTO
    {
        public int MaintenanceID { get; set; }
        public int ApartmentID { get; set; }
        public string Description { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public decimal Cost { get; set; }

        public MaintenanceDTO(int maintenanceID, int apartmentID, string description, DateTime maintenanceDate, decimal cost)
        {
            MaintenanceID = maintenanceID;
            ApartmentID = apartmentID;
            Description = description;
            MaintenanceDate = maintenanceDate;
            Cost = cost;
        }
    }

    public class clsMaintenanceData
    {
        public static MaintenanceDTO GetMaintenanceInfoByID(int ID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Maintenance WHERE MaintenanceID = @MaintenanceID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MaintenanceID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new MaintenanceDTO(
                        reader.GetInt32(reader.GetOrdinal("MaintenanceID")),
                        reader.GetInt32(reader.GetOrdinal("ApartmentID")),
                        reader["Description"] != DBNull.Value ? reader.GetString(reader.GetOrdinal("Description")) : null,
                        reader.GetDateTime(reader.GetOrdinal("MaintenanceDate")),
                        reader.GetDecimal(reader.GetOrdinal("Cost"))
                    );
                }
                reader.Close();
            }
            catch (Exception) { return null; }
            finally { connection.Close(); }

            return null;
        }

        public static int AddNewMaintenance(MaintenanceDTO maintenance)
        {
            int MaintenanceID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Declare @MaintenanceID INT;

                            EXEC SP_AddNewMaintenance
                            
                            	@ApartmentID = @ApartmentID,
                            	@Description = @Description,
                            	@MaintenanceDate = @MaintenanceDate,
                            	@Cost = @Cost,
                            	@NewMaintenanceID = @MaintenanceID OUTPUT;
                            
                            	SELECT @MaintenanceID as NewMaintenanceID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApartmentID", maintenance.ApartmentID);
            command.Parameters.AddWithValue("@Description", maintenance.Description ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@MaintenanceDate", maintenance.MaintenanceDate);
            command.Parameters.AddWithValue("@Cost", maintenance.Cost);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    MaintenanceID = insertedID;
                }
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return MaintenanceID;
        }

        public static bool UpdateMaintenance(MaintenanceDTO maintenance)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"EXEC SP_UpdateMaintenance
                                @MaintenanceID = @MaintenanceID 
                                @ApartmentID = @ApartmentID,
                                @Description = @Description,
                                @MaintenanceDate = @MaintenanceDate,
                                @Cost = @Cost";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MaintenanceID", maintenance.MaintenanceID);
            command.Parameters.AddWithValue("@ApartmentID", maintenance.ApartmentID);
            command.Parameters.AddWithValue("@Description", maintenance.Description ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@MaintenanceDate", maintenance.MaintenanceDate);
            command.Parameters.AddWithValue("@Cost", maintenance.Cost);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { return false; }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static bool EndMaintenance(int MaintenanceID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"EXEC SP_EndMaintenance
                             @MaintenanceID = @MaintenanceID;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MaintenanceID", MaintenanceID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

        public static List<MaintenanceDTO> GetAllMaintenances()
        {
            List<MaintenanceDTO> maintenances = new List<MaintenanceDTO>();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Maintenance ORDER BY MaintenanceDate";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    maintenances.Add(new MaintenanceDTO(
                        reader.GetInt32(reader.GetOrdinal("MaintenanceID")),
                        reader.GetInt32(reader.GetOrdinal("ApartmentID")),
                        reader["Description"] != DBNull.Value ? reader.GetString(reader.GetOrdinal("Description")) : null,
                        reader.GetDateTime(reader.GetOrdinal("MaintenanceDate")),
                        reader.GetDecimal(reader.GetOrdinal("Cost"))
                    ));
                }
                reader.Close();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return maintenances;
        }

        public static bool DeleteMaintenance(int MaintenanceID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"EXEC SP_DeleteMaintenance
	                            @MaintenanceID = @MaintenanceID;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MaintenanceID", MaintenanceID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static bool IsMaintenanceExist(int ID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT Found=1 FROM Maintenance WHERE MaintenanceID = @MaintenanceID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@MaintenanceID", ID);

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
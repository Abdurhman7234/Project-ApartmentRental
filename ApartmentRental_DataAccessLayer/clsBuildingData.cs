using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ApartmentRental_DataAccessLayer
{
    public class BuildingDTO
    {
        public BuildingDTO(int buildingId, string name, short floorsCount, short constructionYear,
            short totalApartments, string location)
        {
            this.BuildingID = buildingId;
            this.Name = name;
            this.FloorsCount = floorsCount;
            this.ConstructionYear = constructionYear;
            this.TotalApartments = totalApartments;
            this.Location = location;
        }

        public int BuildingID { get; set; }
        public string Name { get; set; }
        public short FloorsCount { get; set; }
        public short ConstructionYear { get; set; }
        public short TotalApartments { get; set; }
        public string Location { get; set; }
    }

    public class clsBuildingData
    {
        public static BuildingDTO GetBuildingInfoByID(int ID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Building WHERE BuildingID = @BuildingID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BuildingID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new BuildingDTO(
                        reader.GetInt32(reader.GetOrdinal("BuildingID")),
                        reader.GetString(reader.GetOrdinal("Name")),
                        (short)reader.GetInt16(reader.GetOrdinal("FloorsCount")),
                        (short)reader.GetInt16(reader.GetOrdinal("ConstructionYear")),
                        (short)reader.GetInt16(reader.GetOrdinal("TotalApartments")),
                        reader.GetString(reader.GetOrdinal("Location"))
                    );
                }
                reader.Close();
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                connection.Close();
            }

            return null;
        }

        public static int AddNewBuilding(BuildingDTO building)
        {
            int BuildingID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Building (Name,FloorsCount,ConstructionYear,TotalApartments,Location)
                         VALUES (@Name,@FloorsCount,@ConstructionYear,@TotalApartments,@Location);
                         SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", building.Name);
            command.Parameters.AddWithValue("@FloorsCount", building.FloorsCount );
            command.Parameters.AddWithValue("@ConstructionYear", building.ConstructionYear);
            command.Parameters.AddWithValue("@TotalApartments", building.TotalApartments);
            command.Parameters.AddWithValue("@Location", building.Location);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    BuildingID = insertedID;
                }
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return BuildingID;
        }

        public static bool UpdateBuilding(BuildingDTO building)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Building  
                        SET Name=@Name,
                            FloorsCount=@FloorsCount,
                            ConstructionYear=@ConstructionYear,
                            TotalApartments=@TotalApartments,
                            Location=@Location
                        WHERE BuildingID = @BuildingID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BuildingID", building.BuildingID);
            command.Parameters.AddWithValue("@Name", building.Name ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@FloorsCount", building.FloorsCount);
            command.Parameters.AddWithValue("@ConstructionYear", building.ConstructionYear);
            command.Parameters.AddWithValue("@TotalApartments", building.TotalApartments);
            command.Parameters.AddWithValue("@Location", building.Location);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { return false; }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static List<BuildingDTO> GetAllBuildings()
        {
            List<BuildingDTO> buildings = new List<BuildingDTO>();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Building ORDER BY Name";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    buildings.Add(new BuildingDTO(
                        reader.GetInt32(reader.GetOrdinal("BuildingID")),
                        reader.GetString(reader.GetOrdinal("Name")),
                        (short)reader.GetInt16(reader.GetOrdinal("FloorsCount")),
                        (short)reader.GetInt16(reader.GetOrdinal("ConstructionYear")),
                        (short)reader.GetInt16(reader.GetOrdinal("TotalApartments")),
                         reader.GetString(reader.GetOrdinal("Location"))
                    ));
                }
                reader.Close();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return buildings;
        }

        public static bool DeleteBuilding(int BuildingID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"DELETE FROM Building WHERE BuildingID = @BuildingID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BuildingID", BuildingID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static bool IsBuildingExist(int ID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT Found=1 FROM Building WHERE BuildingID = @BuildingID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@BuildingID", ID);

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

        public static bool IsBuildingExist(string Name)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT Found=1 FROM Building WHERE Name = @Name";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", Name);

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
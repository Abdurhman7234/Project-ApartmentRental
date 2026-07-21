using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ApartmentRental_DataAccessLayer
{
    public class ApartmentTypeDTO
    {
        public int TypeID { get; set; }
        public string ApartmentType { get; set; }

        public ApartmentTypeDTO(int typeID, string apartmentType)
        {
            TypeID = typeID;
            ApartmentType = apartmentType;
        }
    }


    public class clsApartmentTypesData
    {
        public static ApartmentTypeDTO GetApartmentTypeByID(int ID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM ApartmentTypes WHERE TypeID = @TypeID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TypeID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new ApartmentTypeDTO(
                        reader.GetInt32(reader.GetOrdinal("TypeID")),
                        reader.GetString(reader.GetOrdinal("ApartmentType"))
                    );
                }
                reader.Close();
            }
            catch (Exception) { return null; }
            finally { connection.Close(); }

            return null;
        }

        public static int AddNewApartmentType(ApartmentTypeDTO type)
        {
            int TypeID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO ApartmentTypes(ApartmentType)
                         VALUES(@ApartmentType);
                         SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApartmentType", type.ApartmentType ?? (object)DBNull.Value);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    TypeID = insertedID;
                }
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return TypeID;
        }

        public static bool UpdateApartmentType(ApartmentTypeDTO type)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE ApartmentTypes  
                         SET ApartmentType=@ApartmentType
                         WHERE TypeID=@TypeID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TypeID", type.TypeID);
            command.Parameters.AddWithValue("@ApartmentType", type.ApartmentType ?? (object)DBNull.Value);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { return false; }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static List<ApartmentTypeDTO> GetAllApartmentTypes()
        {
            List<ApartmentTypeDTO> types = new List<ApartmentTypeDTO>();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM ApartmentTypes ORDER BY ApartmentType";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    types.Add(new ApartmentTypeDTO(
                        reader.GetInt32(reader.GetOrdinal("TypeID")),
                        reader.GetString(reader.GetOrdinal("ApartmentType"))
                    ));
                }
                reader.Close();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return types;
        }

        public static bool DeleteApartmentType(int TypeID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"DELETE FROM ApartmentTypes WHERE TypeID=@TypeID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TypeID", TypeID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

    }

}
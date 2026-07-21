using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ApartmentRental_DataAccessLayer
{
    public class ApartmentDTO
    {
        public ApartmentDTO(int apartmentId, int buildingId, int typeId, int sizeM2,
            decimal rentPricePerMonth, decimal rentPricePerDay, bool isAvailable,
            short bedrooms, short bathrooms, bool hasBalcony, bool furnished,
            bool hasInternet, bool parking, bool elevator, string notes, string description)
        {
            this.ApartmentID = apartmentId;
            this.BuildingID = buildingId;
            this.TypeID = typeId;
            this.SizeM2 = sizeM2;
            this.RentPricePerMonth = rentPricePerMonth;
            this.RentPricePerDay = rentPricePerDay;
            this.IsAvailable = isAvailable;
            this.Bedrooms = bedrooms;
            this.Bathrooms = bathrooms;
            this.HasBalcony = hasBalcony;
            this.Furnished = furnished;
            this.HasInternet = hasInternet;
            this.Parking = parking;
            this.Elevator = elevator;
            this.Notes = notes;
            this.Description = description;
        }

        public int ApartmentID { get; set; }     
        public int BuildingID { get; set; }      
        public int TypeID { get; set; }          
        public int SizeM2 { get; set; }         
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
    }

    public class clsApartmentData
    {
        public static ApartmentDTO GetApartmentInfoByID(int ID)
        {

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Apartment WHERE ApartmentID = @ApartmentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApartmentID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                   
                    return new ApartmentDTO
                        (
                         reader.GetInt32(reader.GetOrdinal("ApartmentID")),
                         reader.GetInt32(reader.GetOrdinal("BuildingID")),
                         reader.GetInt32(reader.GetOrdinal("TypeID")),
                         reader.GetInt32(reader.GetOrdinal("SizeM2")),
                         reader.GetDecimal(reader.GetOrdinal("RentPricePerMonth")),
                         reader.GetDecimal(reader.GetOrdinal("RentPricePerDay")),
                         reader.GetBoolean(reader.GetOrdinal("IsAvailable")),
                         reader.GetInt16(reader.GetOrdinal("Bedrooms")),
                         reader.GetInt16(reader.GetOrdinal("Bathrooms")),
                         reader.GetBoolean(reader.GetOrdinal("HasBalcony")),
                         reader.GetBoolean(reader.GetOrdinal("Furnished")),
                         reader.GetBoolean(reader.GetOrdinal("HasInternet")),
                         reader.GetBoolean(reader.GetOrdinal("Parking")),
                         reader.GetBoolean(reader.GetOrdinal("Elevator")),
                          reader.IsDBNull(reader.GetOrdinal("Notes")) ?
                         "" : reader.GetString(reader.GetOrdinal("Notes")),
                         reader.IsDBNull(reader.GetOrdinal("Description")) ?
                         "" : reader.GetString(reader.GetOrdinal("Description"))
                     );

                }
                

                reader.Close();


            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                connection.Close();
            }

            return null;
        }


        public static int AddNewApartment(ApartmentDTO apartment)
        {
            int ApartmentID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Apartment (BuildingID,TypeID,SizeM2,RentPricePerMonth,RentPricePerDay,IsAvailable,
                                             Bedrooms,Bathrooms,HasBalcony,Furnished,HasInternet,Parking,Elevator,Notes,Description)
                      VALUES (@BuildingID,@TypeID,@SizeM2,@RentPricePerMonth,@RentPricePerDay,@IsAvailable,
                              @Bedrooms,@Bathrooms,@HasBalcony,@Furnished,@HasInternet,@Parking,@Elevator,@Notes,@Description);
                      SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@BuildingID", apartment.BuildingID);
            command.Parameters.AddWithValue("@TypeID", apartment.TypeID);
            command.Parameters.AddWithValue("@SizeM2", apartment.SizeM2);
            command.Parameters.AddWithValue("@RentPricePerMonth", apartment.RentPricePerMonth);
            command.Parameters.AddWithValue("@RentPricePerDay", apartment.RentPricePerDay);
            command.Parameters.AddWithValue("@IsAvailable", apartment.IsAvailable);
            command.Parameters.AddWithValue("@Bedrooms", apartment.Bedrooms);
            command.Parameters.AddWithValue("@Bathrooms", apartment.Bathrooms);
            command.Parameters.AddWithValue("@HasBalcony", apartment.HasBalcony);
            command.Parameters.AddWithValue("@Furnished", apartment.Furnished);
            command.Parameters.AddWithValue("@HasInternet", apartment.HasInternet);
            command.Parameters.AddWithValue("@Parking", apartment.Parking);
            command.Parameters.AddWithValue("@Elevator", apartment.Elevator);
            command.Parameters.AddWithValue("@Notes", apartment.Notes);
            command.Parameters.AddWithValue("@Description", apartment.Description);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    ApartmentID = insertedID;
                }
            }
            catch (Exception ex)
            {
                return -1;
            }
            finally
            {
                connection.Close();
            }

            return ApartmentID;
        }


        public static bool UpdateApartment(ApartmentDTO apartment)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Apartment  
                     SET BuildingID=@BuildingID,
                         TypeID=@TypeID,
                         SizeM2=@SizeM2,
                         RentPricePerMonth=@RentPricePerMonth,
                         RentPricePerDay=@RentPricePerDay,
                         IsAvailable=@IsAvailable,
                         Bedrooms=@Bedrooms,
                         Bathrooms=@Bathrooms,
                         HasBalcony=@HasBalcony,
                         Furnished=@Furnished,
                         HasInternet=@HasInternet,
                         Parking=@Parking,
                         Elevator=@Elevator,
                         Notes=@Notes,
                         Description=@Description
                     WHERE ApartmentID = @ApartmentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApartmentID", apartment.ApartmentID);
            command.Parameters.AddWithValue("@BuildingID", apartment.BuildingID);
            command.Parameters.AddWithValue("@TypeID", apartment.TypeID);
            command.Parameters.AddWithValue("@SizeM2", apartment.SizeM2);
            command.Parameters.AddWithValue("@RentPricePerMonth", apartment.RentPricePerMonth);
            command.Parameters.AddWithValue("@RentPricePerDay", apartment.RentPricePerDay);
            command.Parameters.AddWithValue("@IsAvailable", apartment.IsAvailable);
            command.Parameters.AddWithValue("@Bedrooms", apartment.Bedrooms);
            command.Parameters.AddWithValue("@Bathrooms", apartment.Bathrooms);
            command.Parameters.AddWithValue("@HasBalcony", apartment.HasBalcony);
            command.Parameters.AddWithValue("@Furnished", apartment.Furnished);
            command.Parameters.AddWithValue("@HasInternet", apartment.HasInternet);
            command.Parameters.AddWithValue("@Parking", apartment.Parking);
            command.Parameters.AddWithValue("@Elevator", apartment.Elevator);
            command.Parameters.AddWithValue("@Notes", apartment.Notes);
            command.Parameters.AddWithValue("@Description", apartment.Description);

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


        public static List<ApartmentDTO> GetAllApartments()
        {
            List<ApartmentDTO> apartments = new List<ApartmentDTO>();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT * FROM Apartment";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    apartments.Add(new ApartmentDTO
                    (
                        reader.GetInt32(reader.GetOrdinal("ApartmentID")),
                        reader.GetInt32(reader.GetOrdinal("BuildingID")),
                        reader.GetInt32(reader.GetOrdinal("TypeID")),
                        reader.GetInt32(reader.GetOrdinal("SizeM2")),
                        reader.GetDecimal(reader.GetOrdinal("RentPricePerMonth")),
                        reader.GetDecimal(reader.GetOrdinal("RentPricePerDay")),
                        reader.GetBoolean(reader.GetOrdinal("IsAvailable")),
                        reader.GetInt16(reader.GetOrdinal("Bedrooms")),
                        reader.GetInt16(reader.GetOrdinal("Bathrooms")),
                        reader.GetBoolean(reader.GetOrdinal("HasBalcony")),
                        reader.GetBoolean(reader.GetOrdinal("Furnished")),
                        reader.GetBoolean(reader.GetOrdinal("HasInternet")),
                        reader.GetBoolean(reader.GetOrdinal("Parking")),
                        reader.GetBoolean(reader.GetOrdinal("Elevator")),
                         reader.IsDBNull(reader.GetOrdinal("Notes"))?
                         "":reader.GetString(reader.GetOrdinal("Notes")),
                         reader.IsDBNull(reader.GetOrdinal("Description"))?
                         "": reader.GetString(reader.GetOrdinal("Description"))
                    ));
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                connection.Close();
            }

            return apartments;
        }

        public static bool DeleteApartment(int ApartmentID)
        {

            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"Delete Apartment 
                                where ApartmentID = @ApartmentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApartmentID", ApartmentID);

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

        public static bool IsApartmentExist(int ID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = "SELECT Found=1 FROM Apartment WHERE ApartmentID = @ApartmentID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApartmentID", ID);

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
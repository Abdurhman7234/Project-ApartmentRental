using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ApartmentRental_DataAccessLayer
{
    public class CustomerDTO
    {
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string NationalNum { get; set; }
        public short NumberOfRentedApartments { get; set; }

        public CustomerDTO(int customerID, string name, string phone, string nationalNum, short numberOfRentedApartments)
        {
            CustomerID = customerID;
            Name = name;
            Phone = phone;
            NationalNum = nationalNum;
            NumberOfRentedApartments = numberOfRentedApartments;
        }
    }

    public class clsCustomerData
    {
        public static CustomerDTO GetCustomerInfoByID(int ID)
        {
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Customer WHERE CustomerID = @CustomerID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CustomerID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new CustomerDTO(
                        reader.GetInt32(reader.GetOrdinal("CustomerID")),
                        reader.GetString(reader.GetOrdinal("Name")),
                        reader.GetString(reader.GetOrdinal("Phone")),
                        reader.GetString(reader.GetOrdinal("NationalNum")),
                        reader.GetInt16(reader.GetOrdinal("NumberOfRentedApartments"))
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

        public static int AddNewCustomer(CustomerDTO customer)
        {
            int CustomerID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Customer (Name,Phone,NationalNum,NumberOfRentedApartments)
                         VALUES (@Name,@Phone,@NationalNum,@NumberOfRentedApartments);
                         SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", customer.Name);
            command.Parameters.AddWithValue("@Phone", customer.Phone);
            command.Parameters.AddWithValue("@NationalNum", customer.NationalNum);
            command.Parameters.AddWithValue("@NumberOfRentedApartments", customer.NumberOfRentedApartments);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    CustomerID = insertedID;
                }
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return CustomerID;
        }

        public static bool UpdateCustomer(CustomerDTO customer)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string query = @"UPDATE Customer  
                        SET Name=@Name,
                            Phone=@Phone,
                            NationalNum=@NationalNum,
                            NumberOfRentedApartments=@NumberOfRentedApartments
                        WHERE CustomerID = @CustomerID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
            command.Parameters.AddWithValue("@Name", customer.Name);
            command.Parameters.AddWithValue("@Phone", customer.Phone );
            command.Parameters.AddWithValue("@NationalNum", customer.NationalNum);
            command.Parameters.AddWithValue("@NumberOfRentedApartments", customer.NumberOfRentedApartments);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) { return false; }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static List<CustomerDTO> GetAllCustomers()
        {
            List<CustomerDTO> customers = new List<CustomerDTO>();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT * FROM Customer ORDER BY Name";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    customers.Add(new CustomerDTO(
                        reader.GetInt32(reader.GetOrdinal("CustomerID")),
                        reader.GetString(reader.GetOrdinal("Name")),
                        reader.GetString(reader.GetOrdinal("Phone")),
                        reader.GetString(reader.GetOrdinal("NationalNum")) ,
                        reader.GetInt16(reader.GetOrdinal("NumberOfRentedApartments")) 
                    ));
                }
                reader.Close();
            }
            catch (Exception) { }
            finally { connection.Close(); }

            return customers;
        }

        public static bool DeleteCustomer(int CustomerID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = @"DELETE FROM Customer WHERE CustomerID = @CustomerID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CustomerID", CustomerID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception) 
            {
            
            }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static bool IsCustomerExist(int ID)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT Found=1 FROM Customer WHERE CustomerID = @CustomerID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CustomerID", ID);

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

        public static bool IsCustomerExist(string Name)
        {
            bool isFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string query = "SELECT Found=1 FROM Customer WHERE Name = @Name";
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
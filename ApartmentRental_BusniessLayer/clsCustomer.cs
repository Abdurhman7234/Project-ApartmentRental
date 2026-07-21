using System;
using System.Collections.Generic;
using ApartmentRental_DataAccessLayer;

namespace ApartmentRental_BusinessLayer
{
    public class clsCustomer
    {
        public CustomerDTO CustomerDTO
        {
            get
            {
                return new CustomerDTO(
                    this.CustomerID,
                    this.Name,
                    this.Phone,
                    this.NationalNum,
                    this.NumberOfRentedApartments
                );
            }
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string NationalNum { get; set; }
        public short NumberOfRentedApartments { get; set; }

        // Empty Constructor
        public clsCustomer()
        {
            this.CustomerID = -1;
            this.Name = "";
            this.Phone = "";
            this.NationalNum = "";
            this.NumberOfRentedApartments = -1;

            Mode = enMode.AddNew;
        }

        // Constructor with DTO (for existing record)
        public clsCustomer(CustomerDTO customer)
        {
            this.CustomerID = customer.CustomerID;
            this.Name = customer.Name;
            this.Phone = customer.Phone;
            this.NationalNum = customer.NationalNum;
            this.NumberOfRentedApartments = customer.NumberOfRentedApartments;

            Mode = enMode.Update;
        }

        // Private Methods
        private bool _AddNewCustomer()
        {
            this.CustomerID = clsCustomerData.AddNewCustomer(CustomerDTO);
            return (this.CustomerID != -1);
        }

        private bool _UpdateCustomer()
        {
            return clsCustomerData.UpdateCustomer(CustomerDTO);
        }

        // Save Method
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCustomer())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateCustomer();
            }
            return false;
        }

        // Static Methods
        public static clsCustomer FindByID(int ID)
        {
            CustomerDTO customerDTO = clsCustomerData.GetCustomerInfoByID(ID);

            if (customerDTO != null)
            {
                return new clsCustomer(customerDTO);
            }
            return null;
        }

        public static List<CustomerDTO> GetAllCustomers()
        {
            return clsCustomerData.GetAllCustomers();
        }

        public static bool DeleteCustomer(int ID)
        {
            return clsCustomerData.DeleteCustomer(ID);
        }

        public static bool IsCustomerExist(int ID)
        {
            return clsCustomerData.IsCustomerExist(ID);
        }

        public static bool IsCustomerExist(string Name)
        {
            return clsCustomerData.IsCustomerExist(Name);
        }
    }
}

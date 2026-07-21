using System;
using System.Collections.Generic;
using ApartmentRental_DataAccessLayer;

namespace ApartmentRental_BusinessLayer
{
    public class clsMaintenance
    {
        public MaintenanceDTO MaintenanceDTO
        {
            get
            {
                return new MaintenanceDTO(
                    this.MaintenanceID,
                    this.ApartmentID,
                    this.Description,
                    this.MaintenanceDate,
                    this.Cost
                );
            }
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int MaintenanceID { get; set; }
        public int ApartmentID { get; set; }
        public string Description { get; set; }
        public DateTime MaintenanceDate { get; set; }
        public decimal Cost { get; set; }

        // Empty Constructor
        public clsMaintenance()
        {
            this.MaintenanceID = -1;
            this.ApartmentID = -1;
            this.Description = null;
            this.MaintenanceDate = DateTime.MinValue;
            this.Cost = 0;

            Mode = enMode.AddNew;
        }

        // Constructor with DTO (for existing record)
        public clsMaintenance(MaintenanceDTO maintenance)
        {
            this.MaintenanceID = maintenance.MaintenanceID;
            this.ApartmentID = maintenance.ApartmentID;
            this.Description = maintenance.Description;
            this.MaintenanceDate = maintenance.MaintenanceDate;
            this.Cost = maintenance.Cost;

            Mode = enMode.Update;
        }

        // Private Methods
        private bool _AddNewMaintenance()
        {
            this.MaintenanceID = clsMaintenanceData.AddNewMaintenance(MaintenanceDTO);
            return (this.MaintenanceID != -1);
        }

        private bool _UpdateMaintenance()
        {
            return clsMaintenanceData.UpdateMaintenance(MaintenanceDTO);
        }

        // Save Method
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewMaintenance())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateMaintenance();
            }
            return false;
        }

        public static bool EndMaintenance(int MaintenanceID)
        {
            return clsMaintenance.EndMaintenance(MaintenanceID);
        }

        // Static Methods
        public static clsMaintenance FindByID(int ID)
        {
            MaintenanceDTO maintenanceDTO = clsMaintenanceData.GetMaintenanceInfoByID(ID);

            if (maintenanceDTO != null)
            {
                return new clsMaintenance(maintenanceDTO);
            }
            return null;
        }

        public static List<MaintenanceDTO> GetAllMaintenances()
        {
            return clsMaintenanceData.GetAllMaintenances();
        }

        public static bool DeleteMaintenance(int MaintenanceID)
        {
            return clsMaintenanceData.DeleteMaintenance(MaintenanceID);
        }

        public static bool IsMaintenanceExist(int ID)
        {
            return clsMaintenanceData.IsMaintenanceExist(ID);
        }
    }
}

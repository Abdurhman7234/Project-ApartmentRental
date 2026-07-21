using System;
using System.Collections.Generic;
using ApartmentRental_DataAccessLayer;

namespace ApartmentRental_BusinessLayer
{
    public class clsBuilding
    {
        public BuildingDTO BuildingDTO
        {
            get
            {
                return new BuildingDTO(
                    this.BuildingID,
                    this.Name,
                    this.FloorsCount,
                    this.ConstructionYear,
                    this.TotalApartments,
                    this.Location
                );
            }
        }

        public enum enMode { AddNew = 0, Update = 1 };
        public enMode Mode = enMode.AddNew;

        public int BuildingID { get; set; }
        public string Name { get; set; }
        public short FloorsCount { get; set; }
        public short ConstructionYear { get; set; }
        public short TotalApartments { get; set; }
        public string Location { get; set; }

        // Empty Constructor
        public clsBuilding()
        {
            this.BuildingID = -1;
            this.Name = "";
            this.FloorsCount = -1;
            this.ConstructionYear = -1;
            this.TotalApartments = -1;
            this.Location = "";

            Mode = enMode.AddNew;
        }

        // Constructor with DTO 
        public clsBuilding(BuildingDTO building)
        {
            this.BuildingID = building.BuildingID;
            this.Name = building.Name;
            this.FloorsCount = building.FloorsCount;
            this.ConstructionYear = building.ConstructionYear;
            this.TotalApartments = building.TotalApartments;
            this.Location = building.Location;

            Mode = enMode.Update;
        }

        // Private Methods
        private bool _AddNewBuilding()
        {
            this.BuildingID = clsBuildingData.AddNewBuilding(BuildingDTO);
            return (this.BuildingID != -1);
        }

        private bool _UpdateBuilding()
        {
            return clsBuildingData.UpdateBuilding(BuildingDTO);
        }

        // Save Method
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewBuilding())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    return false;

                case enMode.Update:
                    return _UpdateBuilding();
            }
            return false;
        }

        // Static Methods
        public static clsBuilding FindByID(int ID)
        {
            BuildingDTO buildingDTO = clsBuildingData.GetBuildingInfoByID(ID);

            if (buildingDTO != null)
            {
                return new clsBuilding(buildingDTO);
            }
            return null;
        }

        public static List<BuildingDTO> GetAllBuildings()
        {
            return clsBuildingData.GetAllBuildings();
        }

        public static bool DeleteBuilding(int BuildingID)
        {
            return clsBuildingData.DeleteBuilding(BuildingID);
        }

        public static bool IsBuildingExist(int ID)
        {
            return clsBuildingData.IsBuildingExist(ID);
        }

        public static bool IsBuildingExist(string Name)
        {
            return clsBuildingData.IsBuildingExist(Name);
        }
    }
}

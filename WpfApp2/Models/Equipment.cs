using System;

namespace WpfApp2.Models
{
    public class Equipment
    {
        public int EquipmentID { get; set; }
        public string InventoryNumber { get; set; }
        public string EquipmentName { get; set; }
        public int EquipmentTypeID { get; set; }
        public string TypeName { get; set; }
        public int ManufacturerID { get; set; }
        public string ManufacturerName { get; set; }
        public string Model { get; set; }
        public string SerialNumber { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? WarrantyEndDate { get; set; }
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }
}

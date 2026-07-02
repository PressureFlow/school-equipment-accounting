namespace WpfApp2.Models
{
    public class ServiceRequestView
    {
        public int ServiceRequestID { get; set; }
        public string EquipmentName { get; set; }
        public string ProblemDescription { get; set; }
        public string Status { get; set; }
        public string CreatedBy { get; set; }
        public string TechnicianName { get; set; }
        public System.DateTime? CreatedAt { get; set; }
        public System.DateTime? TakenAt { get; set; }
        public System.DateTime? ClosedAt { get; set; }
        public string TechnicianComment { get; set; }
    }

    public class ServiceRequestHistoryView
    {
        public System.DateTime ActionDate { get; set; }
        public string UserName { get; set; }
        public string ActionName { get; set; }
        public string Comment { get; set; }
    }
}

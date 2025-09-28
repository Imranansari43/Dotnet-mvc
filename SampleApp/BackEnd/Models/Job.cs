using System;
using System.ComponentModel.DataAnnotations;

namespace BackEnd.Models
{
    public class Job
    {
        [Key]
        public int JobID { get; set; }
        public string ComplaintID { get; set; }
        public string CustomerName { get; set; }
        public string Mobile { get; set; }
        public string Address { get; set; }
        public string District { get; set; }
        public int? AssignedEngineerID { get; set; }
        public string Status { get; set; } // Pending, Assigned, In Progress, Completed, Rejected
        public DateTime CreatedAt { get; set; }
    }
}

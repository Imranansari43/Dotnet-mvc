using System;
using System.ComponentModel.DataAnnotations;

namespace BackEnd.Models
{
    public class Report
    {
        [Key]
        public int ReportID { get; set; }
        public int JobID { get; set; }
        public int EngineerID { get; set; }
        public DateTime ReportDate { get; set; }
        public string BatteryStatus { get; set; } // OK, Rejected
        public string Remarks { get; set; }
        public string Images { get; set; } // Comma-separated image URLs/paths
        public string ReplacementDetails { get; set; } // JSON or string
    }
}

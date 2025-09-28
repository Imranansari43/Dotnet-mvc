using System;
using System.ComponentModel.DataAnnotations;

namespace BackEnd.Models
{
    public class Log
    {
        [Key]
        public int LogID { get; set; }
        public int UserID { get; set; }
        public string Action { get; set; }
        public DateTime Timestamp { get; set; }
    }
}

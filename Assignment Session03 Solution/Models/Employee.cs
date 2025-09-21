using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_Solution.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Address { get; set; }

        [Required]
        public string Gender { get; set; } = "Male";

        [MaxLength(50)]
        public string Position { get; set; } = string.Empty;

        public int BD_Year { get; set; }
        public int BD_Month { get; set; }
        public int BD_Day { get; set; }

        [MaxLength(200)]
        public string? Qualifications { get; set; }

        // FK
        public int AirlineId { get; set; }
        [ForeignKey(nameof(AirlineId))]
        public Airline? Airline { get; set; }
    }
}

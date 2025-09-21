using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_Solution.Models
{
    public class AirlinePhone
    {
        [Key]

        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        // FK
        public int AirlineId { get; set; }
        [ForeignKey(nameof(AirlineId))]
        public Airline? Airline { get; set; }
    }
}

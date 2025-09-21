using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_Solution.Models
{
    public class Route
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Origin { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Destination { get; set; } = string.Empty;

        public double Distance { get; set; }

        [MaxLength(50)]
        public string Classification { get; set; } = string.Empty;

        public int NumOfPassengers { get; set; }
        public decimal Price { get; set; }
        public DateTime Departure { get; set; }
        public DateTime Arrival { get; set; }
        public double Duration { get; set; }

        // FK → AirCraft
        public int AirCraftId { get; set; }
        [ForeignKey(nameof(AirCraftId))]
        public AirCraft? AirCraft { get; set; }
    }
}

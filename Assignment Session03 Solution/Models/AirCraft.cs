using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_Solution.Models
{
    public class AirCraft
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Model { get; set; } = string.Empty;

        public int Capacity { get; set; }

        // FK → Airline
        public int AirlineId { get; set; }
        [ForeignKey(nameof(AirlineId))]
        public Airline? Airline { get; set; }

        // Navigation → Routes
        public ICollection<Route> Routes { get; set; } = new HashSet<Route>();

        // Navigation → Crew
        public ICollection<Crew> Crews { get; set; } = new HashSet<Crew>();
    }
}

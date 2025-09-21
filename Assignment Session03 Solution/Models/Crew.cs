using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_Solution.Models
{
    public class Crew
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string MajPilot { get; set; } = string.Empty;

        [MaxLength(100)]
        public string AssisPilot { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Host1 { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Host2 { get; set; } = string.Empty;

        // FK → AirCraft
        public int AirCraftId { get; set; }
        [ForeignKey(nameof(AirCraftId))]
        public AirCraft? AirCraft { get; set; }
    }
}

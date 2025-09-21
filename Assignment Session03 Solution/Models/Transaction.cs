using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session03_Solution.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        // FK
        public int AirlineId { get; set; }
        [ForeignKey(nameof(AirlineId))]
        public Airline? Airline { get; set; }
    }
}

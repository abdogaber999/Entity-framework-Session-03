using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Assignment_Session03_Solution.Models
{
    public class Airline
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? ContactPerson { get; set; }

        // Navigation Properties
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
        public ICollection<AirCraft> Aircrafts { get; set; } = new List<AirCraft>();
        public ICollection<AirlinePhone> Phones { get; set; } = new List<AirlinePhone>();
        public List<AirlinePhone> AirlinePhones { get; internal set; }
    }
}

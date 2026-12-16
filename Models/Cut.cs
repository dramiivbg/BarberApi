using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BarberApi.Models
{
    public class Cut
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal Price { get; set; }

        public int BranchId { get; set; }

        public string? ImageUrl { get; set; }

        public Branches Branch { get; set; } = null!;

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();


        
    }
}
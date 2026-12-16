using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BarberApi.Models
{
    public class Barber
    {
        public int Id { get; set; }

        public int BranchId { get; set; }

        public string userId { get; set; } = null!;

        public Branches Branch { get; set; } = null!;

        public User User { get; set; } = null!;

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
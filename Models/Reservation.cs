using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BarberApi.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int BarberId { get; set; }   

        public int CutId { get; set; }

        public int BranchId { get; set; }

        public string UserId { get; set; } = null!;

        public bool IsConfirmed { get; set; }

        public bool IsCompleted { get; set; }

        public bool IsCancelled { get; set; }

        public DateTime ReservationDate { get; set; }

        public Barber Barber { get; set; } = null!;

        public User User { get; set; } = null!;

        public Branches Branch { get; set; } = null!;

        public Cut Cut { get; set; } = null!;

    }
}
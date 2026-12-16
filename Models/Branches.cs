using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BarberApi.Models
{
    public class Branches
    {
        public int Id { get; set; }

        public int BarberShopId { get; set; }

        public string Address { get; set; } = null!;

        public string City { get; set; } = null!;

        public bool IsActive { get; set; }

        public string PhoneNumber { get; set; } = null!;

        public bool IsMainBranch { get; set; }

        public BarberShop BarberShop { get; set; } = null!;


        public ICollection<Cut> Cuts { get; set; } = new List<Cut>();

        public ICollection<WorksHour> WorksHours { get; set; } = new List<WorksHour>();


        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

        public ICollection<Barber> Barbers { get; set; } = new List<Barber>();

        public ICollection<Governments> Governments { get; set; } = new List<Governments>();

    }
}
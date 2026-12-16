using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace BarberApi.Models
{
    public class User : IdentityUser
    {
        
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Barber> Barbers { get; set; } = new List<Barber>();
        public ICollection<BarberShop> BarberShops { get; set; } = new List<BarberShop>();

        public ICollection<Governments> Governments { get; set; } = new List<Governments>();
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BarberApi.Models
{
    public class BarberShop
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string OwnerId { get; set; } = null!;

        public string? Description { get; set; }

        public string? LogoUrl { get; set; }

        public string? CoverImageUrl { get; set; }

        public User Owner { get; set; } = null!;

        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

        public ICollection<Branches> Branches { get; set; } = new List<Branches>();



    }
}
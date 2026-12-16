using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BarberApi.Models
{
    public class Subscription
    {
        public int Id { get; set; }

        public int BarberShopId { get; set; }

        public int PlanId { get; set; }

        public BarberShop BarberShop { get; set; } = null!;

        public Plan Plan { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }
    }
}
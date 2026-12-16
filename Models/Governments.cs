using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BarberApi.Models
{
    public class Governments
    {
        public int Id { get; set; }

        public string AdminId { get; set; } = null!;

        public int BranchId { get; set; }

        public User Admin { get; set; } = null!;

        public Branches Branch { get; set; } = null!;
    }
}
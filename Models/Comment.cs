using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BarberApi.Models
{
    public class Comment
    {
        public int Id { get; set; }

        public string Content { get; set; } = null!;

        public double Rating { get; set; }

        public int BranchId { get; set; }

        public Branches Branch { get; set; } = null!;

    }
}
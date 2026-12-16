using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BarberApi.Models
{
    public class WorksHour
    {
        public int Id { get; set; }

        public int BranchId { get; set; }

        public string DayOfWeek { get; set; } = null!;

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        public TimeSpan? BreakStartTime { get; set; }

        public TimeSpan? BreakEndTime { get; set; }

        public Branches Branch { get; set; } = null!;
    }
}
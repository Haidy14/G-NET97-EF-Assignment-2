using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Asssignment_EntityFramework.Model
{
    public class Badge
    {
        public int Id { get; set; }

        public string BadgeNumber { get; set; } = null!;

        public DateTime IssuedDate { get; set; }

        public BadgeTier Tier { get; set; }

        // Foreign Key
        public int AttendeeId { get; set; }

        // Navigation Property
        public Attendee Attendee { get; set; } = null!;
    }
}

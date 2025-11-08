using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingSystem.Domain.Models
{
    public class Booking
    {
        int Id { get; set; }

        int UserId { get; set; }

        int SpaceId { get; set; }

        DateTime StartDate { get; set; }

        DateTime EndDate { get; set; }

        string Status { get; set; }
    }
}

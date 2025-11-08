using BookingSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BookingSystem.Domain.Models;

namespace BookingSystem.Domain.Interfaces
{
    public interface IAuthService
    {
        User? Register(User user);
        string? Login(User user);
    }
}

using BookingSystem.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingSystem.Domain.Interfaces
{
    public interface IRoleRepository
    {
        Role GetRoleById(int id);
        Role GetRoleByName(string name);
        void AddRole(Role role);
        void UpdateRole(Role role);
        void DeleteRole(int id);
        IEnumerable<Role> GetAllRoles();
    }
}

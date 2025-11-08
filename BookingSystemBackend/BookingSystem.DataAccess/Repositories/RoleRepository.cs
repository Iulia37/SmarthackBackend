using BookingSystem.Domain.Models;
using System;
using System.Collections.Generic;
using BookingSystem.Domain.Interfaces;
using BookingSystem.Domain.Models;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookingSystem.DataAccess.Repositories
{
    public class RoleRepository: IRoleRepository
    {
        private readonly ApplicationDbContext _context;
        public RoleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Role GetRoleById(int id)
        {
            return _context.Roles.Find(id);
        }

        public Role GetRoleByName(string name)
        {
            return _context.Roles.FirstOrDefault(r => r.Name == name);
        }

        public void AddRole(Role role)
        {
            _context.Roles.Add(role);
            _context.SaveChanges();
        }

        public void UpdateRole(Role role)
        {
            _context.Roles.Update(role);
            _context.SaveChanges();
        }

        public void DeleteRole(int id)
        {
            var role = _context.Roles.Find(id);

            if (role == null)
            {
                return;
            }

            _context.Remove(role);

            _context.SaveChanges();
        }

        public IEnumerable<Role> GetAllRoles()
        {
            return _context.Roles.ToList();
        }
    }
}

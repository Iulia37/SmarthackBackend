using BookingSystem.Domain.Interfaces;
using BookingSystem.Domain.Models;
using System;

namespace BookingSystem.DataAccess.Repositories
{
    public class UserRepository: IUserRepository
    {
        private readonly ApplicationDbContext _context;
        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public User GetUserById(int id)
        {
            return _context.Users.Find(id);
        }
        public User GetUserByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username);
        }

        public void AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void UpdateUser(User newUser)
        {
            var user = _context.Users.Find(newUser.Id);

            if (user != null)
            {
                user.Username = newUser.Username;
                user.Email = newUser.Email;
                if (!string.IsNullOrEmpty(newUser.Password))
                {
                    user.Password = newUser.Password;
                }
            }

            _context.SaveChanges();
        }

        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);

            if (user != null)
            {
                _context.Remove(user);

                _context.SaveChanges();
            }
        }

        public IEnumerable<User> GetAllUsers()
        {
            return _context.Users.ToList();
        }
    }
}

using dotnetapp.Data;
using CommonLibrary.Models;

namespace dotnetapp.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public User FindByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.UserName == username);
        }

        public User FindById(long id)
        {
            return _context.Users.Find(id);
        }

        public User FindByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email);
        }

        public IEnumerable<User> FindAll()
        {
            return _context.Users.ToList();
        }

        public IEnumerable<User> FindByRole(UserRole role)
        {
            return _context.Users.Where(u => u.Role == role).ToList();
        }

        public void Save(User user)
        {
            if (user.Id == 0)
            {
                _context.Users.Add(user);
            }
            else
            {
                _context.Users.Update(user);
            }
            _context.SaveChanges();
        }

        public void Delete(User user)
        {
            _context.Users.Remove(user);
            _context.SaveChanges();
        }

        public bool Exists(long id)
        {
            return _context.Users.Any(u => u.Id == id);
        }

        public bool UsernameExists(string username)
        {
            return _context.Users.Any(u => u.UserName == username);
        }

        public bool EmailExists(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }
    }
}

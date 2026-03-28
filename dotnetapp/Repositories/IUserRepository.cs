using CommonLibrary.Models;

namespace dotnetapp.Repositories
{
    public interface IUserRepository
    {
        User FindByUsername(string username);
        User FindById(long id);
        User FindByEmail(string email);
        IEnumerable<User> FindAll();
        IEnumerable<User> FindByRole(UserRole role);
        void Save(User user);
        void Delete(User user);
        bool Exists(long id);
        bool UsernameExists(string username);
        bool EmailExists(string email);
    }
}

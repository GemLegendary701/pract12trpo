using pr12trpo.Data;
using pr12trpo.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace pr12trpo.Services
{
    public class UserService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<User> Users { get; set; } = new();

        public UserService()
        {
            LoadUsers();
        }

        public void LoadUsers()
        {
            var users = _db.Users.ToList();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        public void Add(User user)
        {
            var newUser = new User
            {
                Login = user.Login,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                CreatedAt = user.CreatedAt
            };

            _db.Users.Add(newUser);
            _db.SaveChanges();
            Users.Add(newUser);
        }

        public void Update()
        {
            _db.SaveChanges();
            LoadUsers();
        }

        public void Remove(User user)
        {
            _db.Users.Remove(user);
            _db.SaveChanges();
            Users.Remove(user);
        }

        public bool IsLoginExists(string login, int currentUserId)
        {
            foreach (var user in Users)
            {
                if (user.Login.ToLower() == login.ToLower() && user.Id != currentUserId)
                    return true;
            }
            return false;
        }

        public bool IsEmailExists(string email, int currentUserId)
        {
            foreach (var user in Users)
            {
                if (user.Email.ToLower() == email.ToLower() && user.Id != currentUserId)
                    return true;
            }
            return false;
        }
    }
}
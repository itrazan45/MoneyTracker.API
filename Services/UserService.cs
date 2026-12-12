using MoneyTracker.API.Interfaces;
using MoneyTracker.API.Models;

namespace MoneyTracker.API.Services
{
    public class UserService : IUserService
    {
        private static List<UserRequest> users = new();

        public List<UserRequest> GetAllUsers()
        {
            return users;
        }

        public void AddUser(UserRequest user)
        {
            users.Add(user);
        }
    }
}
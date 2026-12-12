using MoneyTracker.API.Models;

namespace MoneyTracker.API.Interfaces
{
    public interface IUserService
    {
        List<UserRequest> GetAllUsers();

        void AddUser(UserRequest user);
    }
}

//وظائف يجب الخدمة توفرها
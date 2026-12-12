using Microsoft.AspNetCore.Mvc;
using MoneyTracker.API.Interfaces;
using MoneyTracker.API.Models;
using MoneyTracker.API.Services;


namespace MoneyTracker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly IUserService _userService;

        public TestController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public string Get()
        {
            return "Welcome to Money Tracker!";
        }

        [HttpPost]
        public string CreateUser(UserRequest user)
        {
            _userService.AddUser(user);
            return $"Welcome {user.FullName}!";
        }

        [HttpGet("users")]
        public List<UserRequest> GetUsers()
        {
            return _userService.GetAllUsers();
        }
    }
}

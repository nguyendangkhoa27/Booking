using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NDK.ECommerce.Infrastructure.Data;
using NDK.ECommerce.Users.Models;
using Newtonsoft.Json;

namespace NDK.ECommerce.Users.Controllers
{
    [Area("Users")]
    [Authorize]
    [Controller]
    [Route("api/users")]
    public class UserApiController : Controller
    {
        private readonly IRepository<User> _userRepository;
        public UserApiController(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet]
        public IActionResult TestApi()
        {
            _userRepository.Add(new User
            {
                FullName = "Nguyễn Đăng Khoa",
                IsActive = true,
                PhoneNumber = "0963078767"
            });
            _userRepository.SaveChanges();
            var users = _userRepository.Query().Select(x=>x.FullName).ToList();
            return Ok(JsonConvert.SerializeObject(users));
        }
    }
}

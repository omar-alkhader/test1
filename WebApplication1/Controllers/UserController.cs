using Microsoft.AspNetCore.Mvc;
using WebApplication1.services;

namespace WebApplication1.Controllers
{
    public class UserController : Controller
    {
        private readonly IUsserService _usserService;
        public UserController(IUsserService u)
        {
            this._usserService = u;
        }
        public IActionResult Index()
        {
            var model  = _usserService.GetUsers();
            return View(model);
        }
    }
}

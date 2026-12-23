using Microsoft.AspNetCore.Mvc;
using CV_Projekt.Models;
using CV_Projekt.Data;

namespace CV_Projekt.Controllers
{
    public class UserController : Controller
    {
        private readonly CVProjectDbContext context;

        public UserController(CVProjectDbContext context)
        {
            this.context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        /*
        public IActionResut Login()
        {

        }
        */
    }
}

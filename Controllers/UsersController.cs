using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class UsersController : Controller
    {
        ApplicationDbContext Context=new ApplicationDbContext();
        public IActionResult Index()
        {
            var users = Context.Users.ToList();

            return View("index", users  );
        }
        public IActionResult Create()
        {
            

            return View("Create");
        }
        public string Srore(User requset)
        {
            Context.Users.Add(requset);
            Context.SaveChanges();

            return "ok";
        }
    }
}

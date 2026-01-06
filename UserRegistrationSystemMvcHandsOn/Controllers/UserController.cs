using DAL.Interfaces;
using DAL.Models;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using UserRegistrationSystemMvcHandsOn.Models;

namespace UserRegistrationSystemMvcHandsOn.Controllers
{
    public class UserController : Controller
    {
        public readonly IRepository _rep;

        public UserController(IRepository rep)
        {
            _rep = rep;
        }
        [HttpGet]
        public ActionResult Create() {
            return View();
        }
        [HttpPost]
        public ActionResult Create(User user)
        {
            if (user == null)
            {
                ViewBag.message = "Enter Data";
                return View();
            }
            if (ModelState.IsValid)
            {
                UserDetails userDetails = new UserDetails()
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    EmailId = user.EmailId,
                    Password = user.Password,
                    IsActive = user.IsActive
                };
                _rep.AddUser(userDetails);
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View(_rep.GetUsersList());
        }
        [HttpGet]
        public ActionResult Edit(int Id){
            return View(_rep.GetUser(Id));
        }
        [HttpPost]
        public ActionResult Edit(User user){
            if (ModelState.IsValid)
            {
                UserDetails userDetails = new UserDetails()
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    EmailId = user.EmailId,
                    Password = user.Password,
                    IsActive = user.IsActive
                };
                _rep.EditUser(userDetails);
                return RedirectToAction("Index");
            }
            return View();
        }

    }
}

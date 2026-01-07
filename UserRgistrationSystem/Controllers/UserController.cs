using DAL.Interface;
using DAL.Models;
using DAL.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserRgistrationSystem.Models;

namespace UserRgistrationSystem.Controllers
{

    public class UserController : Controller
    {
        public readonly IRepository _repo;

        public UserController()
        {
            _repo = new UserRepository(); // Direct DAL access
        }

        public IActionResult Index()
        {
            var users = _repo.GetAllUsers();
            return View(users);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                var entity = new UserDetail
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    EmailId = user.EmailId,
                    Password = user.Password,
                    IsActive = true
                };

                _repo.AddUser(entity);
                return RedirectToAction("Index");
            }
            return View(user);
        }

        public ActionResult Edit(int id)
        {
            var user = _repo.GetUserById(id);
            return View(user);
        }

        [HttpPost]
        public ActionResult Edit(UserDetail user)
        {
            if (ModelState.IsValid)
            {
                _repo.UpdateUser(user);
                return RedirectToAction("Index");
            }
            return View(user);
        }


    }
}

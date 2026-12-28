using Microsoft.AspNetCore.Mvc;
using ProjectITI.Models;
using ProjectITI.ViewModels;

namespace ProjectITI.Controllers
{
    public class UserController : Controller
    {
        MyDbContext Context = new MyDbContext();


        // ------------------------//
        //         Register        //
        // ------------------------//

        //-----------Get------------//
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        //-----------post-----------//
        [HttpPost]
        public IActionResult Register(RegisterViewModel Vmodel)
        {
            if (ModelState.IsValid)
            {
                User user = new User();

                user.FirstName = Vmodel.FirstName;
                user.LastName = Vmodel.LastName;
                user.Email = Vmodel.Email;
                user.Password = Vmodel.Password;

                Context.Users.Add(user);
                Context.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(Vmodel);
        }





        // ------------------------//
        //         Login           //
        // ------------------------//

        //-----------Get-----------//
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        //-----------post-----------//
        [HttpPost]
        public IActionResult Login(LoginViewModel Vmodel)
        {
            if (ModelState.IsValid)
            {
                var user = Context.Users.FirstOrDefault( u => u.Email == Vmodel.Email && u.Password == Vmodel.Password );

                if (user != null)
                {
                    return RedirectToAction( "GetAll", "Product" );
                }

                ModelState.AddModelError( "", "Invalid Email or Password" );
            }

            return View(Vmodel);
        }
    }
}
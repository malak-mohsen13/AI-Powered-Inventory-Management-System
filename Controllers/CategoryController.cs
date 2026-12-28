using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectITI.Models;
using ProjectITI.ViewModels;

namespace ProjectITI.Controllers
{
    public class CategoryController : Controller
    {
        MyDbContext Context = new MyDbContext();


        // ------------------------//
        //        GetAll           //
        // ------------------------//

        [HttpGet]
        public IActionResult GetAll()
        {
            var CategoriesViewModel = Context.Categories
                .Select(category => new GetAllCategoryViewModel
                {
                    CategoryId = category.CategoryId, 
                    Name = category.Name,
                    Description = category.Description
                }).ToList();

            return View(CategoriesViewModel);
        }


        // ------------------------//
        //        Details          //
        // ------------------------//

        [HttpGet]
        public IActionResult Details(int id)
        {
            var category = Context.Categories .FirstOrDefault(c => c.CategoryId == id);

            if (category == null)
            {
                return RedirectToAction("GetAll");
            }

            DetailsCategoryViewModel Vmodel = new DetailsCategoryViewModel();

            Vmodel.CategoryId = category.CategoryId;
            Vmodel.Name = category.Name;
            Vmodel.Description = category.Description;

            return View(Vmodel);
        }


        // ------------------------//
        //          Create         //
        // ------------------------//

        //-----------Get------------//
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //-----------post-----------//
        [HttpPost]
        public IActionResult Create(AddCategoryViewModel Vmodel)
        {
            if (ModelState.IsValid)
            {
                Category category = new Category();

                category.Name = Vmodel.Name;
                category.Description = Vmodel.Description;

                Context.Categories.Add(category);
                Context.SaveChanges();

                return RedirectToAction("GetAll");
            }

            return View(Vmodel);
        }



        // ------------------------//
        //           Edit          //
        // ------------------------//

        //------------Get------------//
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = Context.Categories.Find(id);

            if (category == null)
            {
                return RedirectToAction("GetAll");
            }

            EditCategoryViewModel Vmodel = new EditCategoryViewModel();

            Vmodel.CategoryId = category.CategoryId;
            Vmodel.Name = category.Name;
            Vmodel.Description = category.Description;

            return View(Vmodel);
        }

        //-------------post------------//
        [HttpPost]
        public IActionResult Edit(EditCategoryViewModel Vmodel)
        {
            if (ModelState.IsValid)
            {
                Category category = new Category();

                category.CategoryId = Vmodel.CategoryId;
                category.Name = Vmodel.Name;
                category.Description = Vmodel.Description;

                Context.Categories.Update(category);
                Context.SaveChanges();

                return RedirectToAction("GetAll");
            }

            return View(Vmodel);
        }



        // ------------------------//
        //           Delete        //
        // ------------------------//
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = Context.Categories.Find(id);

            if (category == null)
            {
                return RedirectToAction("GetAll");
            }

            Context.Categories.Remove(category);
            Context.SaveChanges();

            return RedirectToAction("GetAll");
        }








    }
}

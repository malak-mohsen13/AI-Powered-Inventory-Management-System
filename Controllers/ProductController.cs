using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProjectITI;
using ProjectITI.Models;
using ProjectITI.ViewModels;

namespace ProjectITI.Controllers
{
    public class ProductController : Controller
    {
        MyDbContext Context = new MyDbContext();

        // ------------------------//
        //        GetAll           //
        // ------------------------//

        [HttpGet]
        public IActionResult GetAll()
        {
            var productsViewModel = Context.Products.Include(e => e.Category)
                   .Select(prod => new GetAllprodViewModel
                   {
                       ProductId = prod.ProductId,
                       Title = prod.Title,
                       Price = prod.Price,
                       Description = prod.Description,
                       Quantity = prod.Quantity,
                       ImagePath = prod.ImagePath,
                       CategoryName = prod.Category.Name
                   }).ToList();
            return View(productsViewModel);
        }



        // ------------------------//
        //        Details          //
        // ------------------------//
        [HttpGet]
        public IActionResult Details(int id)
        {
            var product = Context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                return RedirectToAction("GetAll");
            }

            DetailsProductViewModel Vmodel = new DetailsProductViewModel();

            Vmodel.ProductId = product.ProductId;
            Vmodel.Title = product.Title;
            Vmodel.Price = product.Price;
            Vmodel.Description = product.Description;
            Vmodel.Quantity = product.Quantity;
            Vmodel.ImagePath = product.ImagePath;
            Vmodel.CategoryName = product.Category.Name;

            return View(Vmodel);
        }




        // ------------------------//
        //          Create         //
        // ------------------------//

        //-----------Get------------//
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.categories = new SelectList(Context.Categories, "CategoryId", "Name");

            return View();
        }

        //-----------post-----------//
        [HttpPost]
        public IActionResult Create(AddProductViewModel Vmodel)
        {
            if (ModelState.IsValid)
            {
                Product product = new Product();

                product.Title = Vmodel.Title;
                product.Price = Vmodel.Price;
                product.Description = Vmodel.Description;
                product.Quantity = Vmodel.Quantity;
                product.ImagePath = Vmodel.ImagePath;
                product.CategoryId = Vmodel.CategoryId;

                Context.Products.Add(product);
                Context.SaveChanges();

                return RedirectToAction("GetAll");
            }

            ViewBag.categories = new SelectList(
                Context.Categories, "CategoryId", "Name", Vmodel.CategoryId
            );

            return View(Vmodel);

        }





        // ------------------------//
        //           Edit          //
        // ------------------------//

        //------------Get------------//
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = Context.Products.Find(id);

            if (product == null)
            {
                return RedirectToAction("GetAll");
            }

            EditProductViewModel Vmodel = new EditProductViewModel();

            Vmodel.ProductId = product.ProductId;
            Vmodel.Title = product.Title;
            Vmodel.Price = product.Price;
            Vmodel.Description = product.Description;
            Vmodel.Quantity = product.Quantity;
            Vmodel.ImagePath = product.ImagePath;
            Vmodel.CategoryId = product.CategoryId;

            ViewBag.categories = new SelectList( Context.Categories, "CategoryId", "Name", product.CategoryId );

            return View(Vmodel);
        }

        //-------------post------------//
        [HttpPost]
        public IActionResult Edit(EditProductViewModel Vmodel)
        {
            if (ModelState.IsValid)
            {
                Product product = new Product();

                product.ProductId = Vmodel.ProductId;
                product.Title = Vmodel.Title;
                product.Price = Vmodel.Price;
                product.Description = Vmodel.Description;
                product.Quantity = Vmodel.Quantity;
                product.ImagePath = Vmodel.ImagePath;
                product.CategoryId = Vmodel.CategoryId;

                Context.Products.Update(product);
                Context.SaveChanges();

                return RedirectToAction("GetAll");
            }

            ViewBag.categories = new SelectList( Context.Categories, "CategoryId", "Name", Vmodel.CategoryId );
            return View(Vmodel);
        }



        // ------------------------//
        //           Delete        //
        // ------------------------//

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var product = Context.Products.Find(id);

            if (product == null)
            {
                return RedirectToAction("GetAll");
            }

            Context.Products.Remove(product);
            Context.SaveChanges();

            return RedirectToAction("GetAll");
        }


    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectITI.Models;
using ProjectITI.Services;
using ProjectITI.ViewModels;

namespace ProjectITI.Controllers
{
    public class AIController : Controller
    {
        private readonly IConfiguration _configuration;

        public AIController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        MyDbContext Context = new MyDbContext();

        [HttpGet]
        public IActionResult Chat()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Chat(AIChatViewModel Vmodel)
        {
            if (ModelState.IsValid)
            {
                var products = Context.Products .Include(p => p.Category) .ToList();

                string productsData = "";

                foreach (var product in products)
                {
                    productsData +=
                        $"Product: {product.Title}, " +
                        $"Price: {product.Price}, " +
                        $"Quantity: {product.Quantity}, " +
                        $"Description: {product.Description}, " +
                        $"Category: {product.Category.Name}\n";
                }

                AIService service = new AIService(_configuration);

                Vmodel.Answer = await service.AskAsync( productsData, Vmodel.Question );
            }

            return View(Vmodel);
        }
    }
}



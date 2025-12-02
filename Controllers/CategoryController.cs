using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Superstore.Data;
using Superstore.Models;

namespace Superstore.Controllers
{
    [Authorize(Roles =SD.Role_Admin)]
    public class CategoryController : Controller
    {
        private Repository<Category> categories;
        private Repository<Product> products;
        private Repository<ProductCategory> productsCategory;
        public CategoryController(ApplicationDbContext context)
        {
            categories = new Repository<Category>(context);
            products = new Repository<Product>(context);
            productsCategory = new Repository<ProductCategory>(context);

        }
        public async Task<IActionResult> Index(string searchString)
        {
            var category = await categories.GetAllAsync();
            if (!string.IsNullOrEmpty(searchString))
            {
                category = category.Where(s => s.CategoryName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(category);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryId,CategoryName")] Category category)
        {
            if (ModelState.IsValid)
            {
                await categories.AddAsync(category);
                TempData["success"] = "Category Successfully Created";
                return RedirectToAction("Index");
            }
            return View(category);
        }
       public async Task<IActionResult> Edit(int id)
        {
            //await categories.GetByIdAsync(id, new QueryOptions<Category>());
            return View(await categories.GetByIdAsync(id, new QueryOptions<Category>() { Includes = "productCategories.Product" }));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit( Category category)
        {
            if (ModelState.IsValid)
            {
                await categories.UpdateAsync(category);
                TempData["success"] = "Category Successfully Edited";
                return RedirectToAction("Index");
            }
            return View(categories);
        }
       

        public async Task<IActionResult> Products(int id)
        {
            return View(await categories.GetByIdAsync(id, new QueryOptions<Category>() { Includes = "productCategories.Product" }));

        }
     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        { 
        
            var prodCat=await productsCategory.GetAllAsync();
            var proCatId=prodCat.Where(p=>p.ProductId==id).ToList();
            foreach (var proId in proCatId) 
            {
                await productsCategory.DeleteAsync(proId);
            }
            var category = await categories.GetByIdAsync(id);
            if (category != null) 
            {
               
                await categories.DeleteAsync(category);
                TempData["success"] = "Category Successfully Removed";
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
            
         
           

        }

    }
}

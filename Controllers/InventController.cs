using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Superstore.Data;
using Superstore.Models;

namespace Superstore.Controllers
    
{
    [Authorize]
    public class InventController : Controller
    {
        private Repository<Invent> invents;
        private Repository<Product> products;
        private Repository<Category> categories;
        public InventController(ApplicationDbContext context)
        {
            invents = new Repository<Invent>(context);
            products = new Repository<Product>(context);
            categories = new Repository<Category>(context);

        }
        public async Task<ActionResult<IEnumerable<InventVM>>> Index(string searchString)
        {
            var invent = await invents.GetAllAsync();
            var product = await products.GetAllAsync();
            var category = await categories.GetAllAsync();
            var invenVm = invent.Select(o => new InventVM
            {
                InventId = o.InventId,
                ProductId = o.ProductId,
                ProductName = product.FirstOrDefault(p => p.ProductId == o.ProductId).ProductName,
                CategoryId = o.CategoryId,
                CategoryName = category.FirstOrDefault(s => s.CategoryId == o.CategoryId).CategoryName,
                StockMin = o.StockMin,
                StockMax = o.StockMax,
                Quantity = o.Quantity,
                Price = o.Price,
                DiscountPrice = o.DiscountPrice


            });
            if (!string.IsNullOrEmpty(searchString))
            {
                invenVm = invenVm.Where(s => s.ProductName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(invenVm.ToList());

        }
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Create()
        {
            var product = await products.GetAllAsync();
            var SelectListItems = product.Select(c => new SelectListItem
            {
                Value = c.ProductId.ToString(),
                Text = c.ProductName
            });
            var category = await categories.GetAllAsync();
            var SelectListItems1 = category.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            });
            var viewmodel = new InventCreateVM
            {
                Invent = new Invent(),
                Products = SelectListItems,
                Categories = SelectListItems1,


            };
            return View(viewmodel);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InventCreateVM inventCreateVM)
        {

            if (ModelState.IsValid)
            {
                await invents.AddAsync(inventCreateVM.Invent);
                TempData["success"] = "Inventory Added Successfully";


                return RedirectToAction("Index");

            }
            var product = await products.GetAllAsync();
            var SelectListItems = product.Select(c => new SelectListItem
            {
                Value = c.ProductId.ToString(),
                Text = c.ProductName
            });
            var category = await categories.GetAllAsync();
            var SelectListItems1 = category.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            });
            var viewmodel = new InventCreateVM
            {
                Invent = new Invent(),
                Products = SelectListItems,
                Categories = SelectListItems1,


            };
            return View(viewmodel);

        }
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Edit(int id)
        {
            var invent = await invents.GetByIdAsync(id);
            if (invent == null)
            {
                return NotFound();
            }
            var product = await products.GetAllAsync();
            var SelectListItems = product.Select(c => new SelectListItem
            {
                Value = c.ProductId.ToString(),
                Text = c.ProductName
            });
            var category = await categories.GetAllAsync();
            var SelectListItems1 = category.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            });
            var viewmodel = new InventCreateVM
            {
                Invent = invent,
                Products = SelectListItems,
                Categories = SelectListItems1,


            };
            return View(viewmodel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(InventCreateVM inventCreateVM)
        {
            if (ModelState.IsValid)
            {
                var invent = await invents.GetByIdAsync(inventCreateVM.Invent.InventId);
                if (invent != null)
                {
                    invent.ProductId = inventCreateVM.Invent.ProductId;
                    invent.CategoryId = inventCreateVM.Invent.CategoryId;
                    invent.StockMin = inventCreateVM.Invent.StockMin;
                    invent.StockMax = inventCreateVM.Invent.StockMax;
                    invent.Quantity = inventCreateVM.Invent.Quantity;
                    invent.Price = inventCreateVM.Invent.Price;
                    invent.DiscountPrice = inventCreateVM.Invent.DiscountPrice;



                    await invents.UpdateAsync(invent);
                    TempData["success"] = "Inventory Updated Successfully";
                    return RedirectToAction("Index");

                }
               

            }
            var product = await products.GetAllAsync();
            var SelectListItems = product.Select(c => new SelectListItem
            {
                Value = c.ProductId.ToString(),
                Text = c.ProductName
            });
            var category = await categories.GetAllAsync();
            var SelectListItems1 = category.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            });
            inventCreateVM.Products = SelectListItems;
            inventCreateVM.Categories = SelectListItems1;
            return View(inventCreateVM);
        }
        [Authorize(Roles = SD.Role_Admin)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var invent = await invents.GetByIdAsync(id);
            if (invent != null)
            {
                await invents.DeleteAsync(invent);
                TempData["success"] = "Inventory Removed Successfully";
            }
            return RedirectToAction("Index");

        }
    }
}

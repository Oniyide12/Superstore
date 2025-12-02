using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Superstore.Data;
using Superstore.Models;

namespace Superstore.Controllers
{
    //[Authorize(Roles = SD.Role_Admin)]
    public class ProductController : Controller
    {
        private Repository<Product> products; 
        private Repository<Category> categories;
        private Repository<ProductCategory> productsCategory;
        private Repository<ProductSupplier> productsSupplier;
        public ProductController(ApplicationDbContext context)
        {
            products= new Repository<Product>(context);
            categories= new Repository<Category>(context);
            productsCategory= new Repository<ProductCategory>(context);
            productsSupplier= new Repository<ProductSupplier>(context);

        }
        public async Task< IActionResult> Index(string searchString)
        {
            var product = await products.GetAllAsyncIncluding(p => p.Category);
            if (!string.IsNullOrEmpty(searchString))
            {
                product = product.Where(s => s.ProductName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }


            return View(product);
        }
        public async Task<IActionResult> Create()
        {
            var category = await categories.GetAllAsync();
            var SelectListItems=category.Select(c=>new SelectListItem
            {
                Value = c.CategoryId.ToString(),Text = c.CategoryName
            });
            var viewmodel = new ProductCreateVM
            {
                Product= new Product(),
                Categories= SelectListItems

            };
            return View(viewmodel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create( ProductCreateVM productCreateVM)
        {
            if (string.IsNullOrEmpty(productCreateVM.Product.ProductName)) 
            {
                ModelState.AddModelError("", "Please enter the Product name");
            }
            try
            {
                if (ModelState.IsValid)
                {

                    await products.AddAsync(productCreateVM.Product);


                    var categor = await categories.GetByIdAsync(productCreateVM.Product.CategoryId);
                    var productCategory = new ProductCategory
                    {
                        ProductId = productCreateVM.Product.ProductId,
                        CategoryId = categor.CategoryId,

                    };

                    await productsCategory.AddAsync(productCategory);
                    TempData["success"] = "Product Successfully Added";
                    return RedirectToAction("Index");

                }
            }
            catch
            {
                ModelState.AddModelError("", "Fill all Fields.");
                return RedirectToAction("Index");

            }
            var category = await categories.GetAllAsync();
            var SelectListItems = category.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            });
            var viewmodel = new ProductCreateVM
            {
                Product = new Product(),
                Categories = SelectListItems

            };
            return View(viewmodel);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var product=await products.GetByIdAsync(id);
            if (product == null) 
            {
                return NotFound();
            }
            var category = await categories.GetAllAsync();
            var SelectListItems = category.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            });
            var viewmodel = new ProductCreateVM
            {
                Product = product,
                Categories = SelectListItems

            };
            return View(viewmodel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(ProductCreateVM productCreateVM) 
        {
            if (ModelState.IsValid) 
            {
                var product= await products.GetByIdAsync(productCreateVM.Product.ProductId);
                if (product != null) 
                {
                    product.ProductName=productCreateVM.Product.ProductName;
                    product.CategoryId=productCreateVM.Product.CategoryId;
                    product.Price=productCreateVM.Product.Price;
                    await products.UpdateAsync(product);
                    TempData["success"] = "Product informations Successfully Edited";
                    return RedirectToAction("Index");

                }
                

            }
            var category = await categories.GetAllAsync();
            var SelectListItems = category.Select(c => new SelectListItem
            {
                Value = c.CategoryId.ToString(),
                Text = c.CategoryName
            });
            productCreateVM.Categories = SelectListItems;
            return View(productCreateVM);
        }
      
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var prodCat=await productsCategory.GetAllAsync();
            var proCatId=prodCat.Where(p=>p.ProductId==id).ToList();
            foreach (var proId in proCatId) 
            {
                await productsCategory.DeleteAsync(proId);
            }
            var prodSup=await productsSupplier.GetAllAsync();
            var prodSupId = prodSup.Where(p => p.ProductId == id).ToList();
            foreach(var proId in prodSupId)
            {
                await productsSupplier.DeleteAsync(proId);
            }
            var product = await products.GetByIdAsync(id);
            if (product != null)
            {
                await products.DeleteAsync(product);
                TempData["success"] = "Product Successfully Removed";
            }
          
            return RedirectToAction("Index");


        }



    }
}

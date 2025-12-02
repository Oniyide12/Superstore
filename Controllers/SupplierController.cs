using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Superstore.Data;
using Superstore.Models;

namespace Superstore.Controllers
{
   // [Authorize(Roles = SD.Role_Admin)]
    public class SupplierController : Controller
    {
        private Repository<Supplier> suppliers;
        private Repository<Product> products;
        private Repository<ProductSupplier> productsSupplier;
        public SupplierController(ApplicationDbContext context)
        {
            suppliers = new Repository<Supplier>(context);
            products = new Repository<Product>(context);
            productsSupplier = new Repository<ProductSupplier>(context);
        }
        public async Task<IActionResult> Index(string searchString)
        {
            var supplier = await suppliers.GetAllAsync();
            if (!string.IsNullOrEmpty(searchString)) 
            {
                supplier=supplier.Where(s=>s.SupplierName.Contains(searchString,StringComparison.OrdinalIgnoreCase));
            }
           return View(supplier);
           

        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SupplierId,SupplierName,Address,City,State,PhoneNumber,Email")] Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                
                    await suppliers.AddAsync(supplier);
                    TempData["success"] = "Supplier Successfully Added";
                    return RedirectToAction("Index");
               
            }
            return View(supplier);
        }
        public async Task<IActionResult> Details(int id)
        {
            return View(await suppliers.GetByIdAsync(id));

        }
        public async Task<IActionResult> Edit(int id)
        {
            return View(await suppliers.GetByIdAsync(id));

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Supplier supplier)
        {
           
            if (ModelState.IsValid)
            {
                await suppliers.UpdateAsync(supplier);
                TempData["success"] = "Supplier informations Successfully Updated";
                return RedirectToAction(nameof(Index));
                
                
            }
            return View(supplier);

        }
        public async Task<IActionResult> ProSup()
        {
            var product = await products.GetAllAsync();
            var SelectListItems = product.Select(c => new SelectListItem
            {
                Value = c.ProductId.ToString(),
                Text = c.ProductName
            });
            var supplier = await suppliers.GetAllAsync();
            var SelectListItems1 = supplier.Select(c => new SelectListItem
            {
                Value = c.SupplierId.ToString(),
                Text = c.SupplierName
            });
            var viewmodel = new ProductSupplierVm
            {
                ProductSupplier= new ProductSupplier(),
                Products= SelectListItems,
                Suppliers= SelectListItems1,
               

            };
            return View(viewmodel);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProSup(ProductSupplierVm productSupplierVm)
        {
            if (ModelState.IsValid)
            {
                var productSuppliers = new ProductSupplier
                {
                   
                    ProductId = productSupplierVm.ProductSupplier.ProductId,
                    SupplierId = productSupplierVm.ProductSupplier.SupplierId,
                };
                await productsSupplier.AddAsync(productSuppliers);
                TempData["success"] = "Product Successfully Assigned to the Supplier";
                return RedirectToAction("Index");
            }
            var product = await products.GetAllAsync();
            var SelectListItems = product.Select(c => new SelectListItem
            {
                Value = c.ProductId.ToString(),
                Text = c.ProductName
            });
            var supplier = await suppliers.GetAllAsync();
            var SelectListItems1 = supplier.Select(c => new SelectListItem
            {
                Value = c.SupplierId.ToString(),
                Text = c.SupplierName
            });
            var viewmodel = new ProductSupplierVm
            {
                ProductSupplier = new ProductSupplier(),
                Products = SelectListItems,
                Suppliers = SelectListItems1,


            };
            return View(viewmodel);
        }


        public async Task<IActionResult>Products(int id)
        {
            return View(await suppliers.GetByIdAsync(id, new QueryOptions<Supplier>() { Includes = "productSuppliers.Product" }));

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var prodSup = await productsSupplier.GetAllAsync();
            var prodSupId = prodSup.Where(p => p.ProductId == id).ToList();
            foreach (var proId in prodSupId)
            {
                await productsSupplier.DeleteAsync(proId);
            }
            var supplier = await suppliers.GetByIdAsync(id);
            if (supplier == null)
            {
                return NotFound();
            }
            await suppliers.DeleteAsync(supplier);
            TempData["success"] = "Supplier Successfully Removed";
            return RedirectToAction("Index");
        }
       

    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.Protocol.Core.Types;
using Superstore.Data;
using Superstore.Models;


namespace Superstore.Controllers
{
   // [Authorize]
    public class SaleController : Controller
    {
        private Repository<Sales> sales;
        private Repository<Product> products;
        private Repository<Customer> customers;
        private Repository<Invent> invents;
        
        public SaleController(ApplicationDbContext context)
        {
            sales = new Repository<Sales>(context);
            products = new Repository<Product>(context);
            customers = new Repository<Customer>(context);
            invents = new Repository<Invent>(context);


        }
        public async Task<ActionResult<IEnumerable<SaleVm>>> Index(string searchString)
        {
            var sale = await sales.GetAllAsync();
            var product = await products.GetAllAsync();
            var customer = await customers.GetAllAsync();
            var salevm = sale.Select(o => new SaleVm
            {
                SalesId = o.SalesId,
                ProductId = o.ProductId,
                ProductName = product.FirstOrDefault(p => p.ProductId == o.ProductId).ProductName,
                CustomerId = o.CustomerId,
                CustomerName = customer.FirstOrDefault(s => s.CustomerId == o.CustomerId).CustomerName,
                SaleDate = o.SaleDate,
                SaleQuantity = o.SaleQuantity,
                SalePrice = o.SalePrice

            });
            if (!string.IsNullOrEmpty(searchString))
            {
                salevm = salevm.Where(s => s.ProductName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(salevm.ToList());

        }
        public async Task<IActionResult> Create()
        {
            var product = await products.GetAllAsync();
            var SelectListItems = product.Select(c => new SelectListItem
            {
                Value = c.ProductId.ToString(),
                Text = c.ProductName
            });
            var customer = await customers.GetAllAsync();
            var SelectListItems1 = customer.Select(c => new SelectListItem
            {
                Value = c.CustomerId.ToString(),
                Text = c.CustomerName
            });
            var viewmodel = new SaleCreateVm
            {
                Sales = new Sales(),
                Products = SelectListItems,
                Customer = SelectListItems1,


            };
            return View(viewmodel);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleCreateVm saleCreateVm)
        {

            if (ModelState.IsValid)
            {

                var inventory= await invents.GetAsync(i=>saleCreateVm.Sales.ProductId==i.ProductId);
               // var inve = await invents.GetAllAsyncIncluding(i => saleCreateVm.Sales.ProductId == i.ProductId);
                
                
                if (inventory != null)
                {
                    if (inventory.Quantity > saleCreateVm.Sales.SaleQuantity)
                    {
                        inventory.Quantity -= saleCreateVm.Sales.SaleQuantity;
                        await invents.UpdateAsync(inventory);
                        await sales.AddAsync(saleCreateVm.Sales);
                        TempData["success"] = "Sale Successfull";
                        return RedirectToAction("Index");

                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Stock Quantity not enough");
                    }

                }
            }

                var product = await products.GetAllAsync();
                var SelectListItems = product.Select(c => new SelectListItem
                {
                    Value = c.ProductId.ToString(),
                    Text = c.ProductName
                });
                var customer = await customers.GetAllAsync();
                var SelectListItems1 = customer.Select(c => new SelectListItem
                {
                    Value = c.CustomerId.ToString(),
                    Text = c.CustomerName
                });
                var viewmodel = new SaleCreateVm
                {
                    Sales = new Sales(),
                    Products = SelectListItems,
                    Customer = SelectListItems1,


                };
                return View(viewmodel);


        }
        [Authorize(Roles = SD.Role_Admin)]
        public async Task<IActionResult> Edit(int id)
        {
            var sale = await sales.GetByIdAsync(id);
            if (sale == null)
            {
                return NotFound();
            }
            var product = await products.GetAllAsync();
            var SelectListItems = product.Select(c => new SelectListItem
            {
                Value = c.ProductId.ToString(),
                Text = c.ProductName
            });
            var customer = await customers.GetAllAsync();
            var SelectListItems1 = customer.Select(c => new SelectListItem
            {
                Value = c.CustomerId.ToString(),
                Text = c.CustomerName
            });
            var viewmodel = new SaleCreateVm
            {
                Sales = sale,
                Products = SelectListItems,
                Customer = SelectListItems1,


            };
            return View(viewmodel);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SaleCreateVm saleCreateVm)
        {
            if (ModelState.IsValid)
            {
                var sale = await sales.GetByIdAsync(saleCreateVm.Sales.SalesId);
                if (sale != null)
                {
                   sale.SaleDate = saleCreateVm.Sales.SaleDate;
                    sale.SaleQuantity=saleCreateVm.Sales.SaleQuantity;
                    sale.SalePrice=saleCreateVm.Sales.SalePrice;
                    sale.ProductId = saleCreateVm.Sales.ProductId;
                    sale.CustomerId=saleCreateVm.Sales.CustomerId;
                    await sales.UpdateAsync(sale);
                    TempData["success"] = "Sale Updated Successfully";
                    return RedirectToAction("Index");

                }

            }
            var product = await products.GetAllAsync();
            var SelectListItems = product.Select(c => new SelectListItem
            {
                Value = c.ProductId.ToString(),
                Text = c.ProductName
            });
            var customer = await customers.GetAllAsync();
            var SelectListItems1 = customer.Select(c => new SelectListItem
            {
                Value = c.CustomerId.ToString(),
                Text = c.CustomerName
            });
            saleCreateVm.Products = SelectListItems;
            saleCreateVm.Customer = SelectListItems1;
            return View(saleCreateVm);
            
        }
        [Authorize(Roles = SD.Role_Admin)]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var sale = await sales.GetByIdAsync(id);
            if (sale != null)
            {
                await sales.DeleteAsync(sale);
                TempData["success"] = "Sale Removed";
            }
            return RedirectToAction("Index");

        }
    }
}

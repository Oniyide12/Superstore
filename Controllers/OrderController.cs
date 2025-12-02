using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.Protocol.Core.Types;
using Superstore.Data;
using Superstore.Models;

namespace Superstore.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
         private  Repository<Order> orders;
         private  Repository<Product> products;
         private Repository<Supplier> suppliers;
        private Repository<Invent> invents;
        
       
       

       public OrderController(ApplicationDbContext context)
        {
            orders= new Repository<Order>(context);
            products= new Repository<Product>(context);
            suppliers= new Repository<Supplier>(context);
            invents= new Repository<Invent>(context);
               
        }
       
      
        public async Task< ActionResult<IEnumerable<OrderVM>>>Index(string searchString)
        {
            var order=await orders.GetAllAsync();
            var product= await products.GetAllAsync();
            var supplier= await suppliers.GetAllAsync();
            var ordervm = order.Select(o => new OrderVM
            {
                OrderId = o.OrderId,
                ProductId=o.ProductId,
                ProductName=product.FirstOrDefault(p=>p.ProductId==o.ProductId).ProductName,
                SupplierId=o.SupplierId,
                SupplierName=supplier.FirstOrDefault(s=>s.SupplierId==o.SupplierId).SupplierName,
                OrderDate=o.OrderDate,
                OrderQuantity=o.OrderQuantity,
                OrderStatus=o.OrderStatus
                
            });
            if (!string.IsNullOrEmpty(searchString))
            {
                ordervm = ordervm.Where(s => s.ProductName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(ordervm.ToList());
           
        }
        public async Task<IActionResult> Create()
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
            var viewmodel = new OrderCreateVm
            {
                Order = new Order(),
                Products = SelectListItems,
                Suppliers = SelectListItems1,


            };
            return View(viewmodel);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Create(OrderCreateVm orderCreateVm)
        {
           
            if (ModelState.IsValid) 
            {
                await orders.AddAsync(orderCreateVm.Order);
                TempData["success"] = "Order Successful";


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
            var viewmodel = new OrderCreateVm
            {
                Order = new Order(),
                Products = SelectListItems,
                Suppliers = SelectListItems1,


            };
            return View(viewmodel);
        }
        public async Task<IActionResult>Edit(int id)
        {
            var order = await orders.GetByIdAsync(id);
            if (order == null)
            {
                return NotFound();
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
            var viewmodel = new OrderCreateVm
            {
                Order = order,
                Products = SelectListItems,
                Suppliers = SelectListItems1,


            };
            return View(viewmodel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Edit(OrderCreateVm orderCreateVm)
        {
            if (ModelState.IsValid) 
            {
                var order=await orders.GetByIdAsync(orderCreateVm.Order.OrderId);
                
                if (order != null)
                {
                    order.OrderStatus = orderCreateVm.Order.OrderStatus;
                    if (order.OrderStatus == "Delivered")
                    {
                      
                        var inventory = await invents.GetAsync(i => order.ProductId == i.ProductId);
                        if (inventory != null)
                        {
                            inventory.Quantity += order.OrderQuantity;
                            await invents.UpdateAsync(inventory);
                        }
                    }
                    order.ProductId = orderCreateVm.Order.ProductId;
                    order.SupplierId = orderCreateVm.Order.SupplierId;
                    order.OrderDate = orderCreateVm.Order.OrderDate;
                    order.OrderQuantity=orderCreateVm.Order.OrderQuantity;
                    order.OrderStatus = orderCreateVm.Order.OrderStatus;
                    await orders.UpdateAsync(order);
                    TempData["success"] = "Order Updated Successfully";
                    return RedirectToAction("Index");

                }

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
            orderCreateVm.Products = SelectListItems;
            orderCreateVm.Suppliers = SelectListItems1;
            return View(orderCreateVm);
        }
        [Authorize(Roles = SD.Role_Admin)]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Delete(int id)
        {
            var order=await orders.GetByIdAsync(id);
            if (order != null)
            {
                await orders.DeleteAsync(order);
                TempData["success"] = "Order Removed";
            }
            return RedirectToAction("Index");
            
        }
    }
}

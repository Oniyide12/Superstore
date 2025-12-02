using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Superstore.Data;
using Superstore.Models;

namespace Superstore.Controllers
{
    [Authorize(Roles = SD.Role_Admin)]
    public class CustomerController : Controller
    {
        private Repository<Customer> customers;
        public CustomerController(ApplicationDbContext context)
        {
            customers= new Repository<Customer>(context);
        }
        public async Task< IActionResult> Index(string searchString)
        {
            var customer= await customers.GetAllAsync();
            if (!string.IsNullOrEmpty(searchString))
            {
                customer = customer.Where(s => s.CustomerName.Contains(searchString, StringComparison.OrdinalIgnoreCase));
            }
            return View(customer);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,CustomerName,Address,City,PhoneNumber,Email")] Customer customer)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    await customers.AddAsync(customer);
                    TempData["success"] = "Customer Added Successfully";
                    return RedirectToAction("Index");
                }
                return View(customer);
            }
            catch
            {
                ModelState.AddModelError("", "Fill all fields.");
                return RedirectToAction("Index");
            }
        }
        public async Task<IActionResult> Details(int id)
        {
            return View(await customers.GetByIdAsync(id));

        }
        public async Task<IActionResult> Edit(int id)
        {
            return View(await customers.GetByIdAsync(id));

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Customer customer)
        {

            if (ModelState.IsValid)
            {
                await customers.UpdateAsync(customer);
                TempData["success"] = "Customer Informations Updated Successfully";
                return RedirectToAction(nameof(Index));


            }
            return View(customer);

        }
      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var lib = await customers.GetByIdAsync(id);
            if (lib != null)
            {
                await customers.DeleteAsync(lib);
            }

            
            TempData["success"] = "Customer removed Successfully";
            return RedirectToAction(nameof(Index));

        }


    }
}

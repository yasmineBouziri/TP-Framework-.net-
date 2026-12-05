using Microsoft.AspNetCore.Mvc;
using movieProject.Models;

namespace movieProject.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult CustomerDetails(int id)
        {
            List<Customer> customers = new List<Customer>
            {
                new Customer { Id = 1, Name = "Customer 1" },
                new Customer { Id = 2, Name = "Customer 2" },
                new Customer { Id = 3, Name = "Customer 3" }
            };
            var customer = customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
            {
                return Content("Customer not found");
            }
            return Content($"Customer Name: {customer.Name}");
        }

    }
}

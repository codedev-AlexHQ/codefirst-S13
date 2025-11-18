using Microsoft.AspNetCore.Mvc;
using codefirst_S13.Models;

namespace codefirst_S13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly BillingContext _context;

        public CustomersController(BillingContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<object> GetAll()
        {
            // Solo se devuelven datos relevantes para el cliente
            return _context.Customers
                .Where(c => c.IsActive)
                .Select(c => new { c.FirstName, c.LastName, c.DocumentNumber })
                .ToList();
        }

        [HttpPost]
        public void Insert(Customer customer)
        {
            // El id y IsActive se asignan automáticamente
            customer.IsActive = true;
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }

        [HttpPut]
        public void Update(Customer customer)
        {
            var existing = _context.Customers.Find(customer.CustomerId);
            if (existing != null && existing.IsActive)
            {
                existing.FirstName = customer.FirstName;
                existing.LastName = customer.LastName;
                existing.DocumentNumber = customer.DocumentNumber;
                _context.SaveChanges();
            }
        }

        [HttpDelete]
        public void Delete(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer.IsActive)
            {
                customer.IsActive = false;
                _context.SaveChanges();
            }
        }
    }
}

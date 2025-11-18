using Microsoft.AspNetCore.Mvc;
using codefirst_S13.Models;

namespace codefirst_S13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly BillingContext _context;

        public ProductsController(BillingContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<object> GetAll()
        {
            
            return _context.Products
                .Where(p => p.IsActive)
                .Select(p => new { p.Name, p.Price })
                .ToList();
        }

        [HttpPost]
        public void Insert(Product product)
        {
            
            product.IsActive = true;
            _context.Products.Add(product);
            _context.SaveChanges();
        }

        [HttpPut]
        public void Update(Product product)
        {
            var existing = _context.Products.Find(product.ProductId);
            if (existing != null && existing.IsActive)
            {
                existing.Name = product.Name;
                existing.Price = product.Price;
                _context.SaveChanges();
            }
        }

        [HttpDelete]
        public void Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product.IsActive)
            {
                product.IsActive = false;
                _context.SaveChanges();
            }
        }
    }
}

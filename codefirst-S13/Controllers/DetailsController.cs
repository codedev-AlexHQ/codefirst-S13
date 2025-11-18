using Microsoft.AspNetCore.Mvc;
using codefirst_S13.Models;

namespace codefirst_S13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DetailsController : ControllerBase
    {
        private readonly BillingContext _context;

        public DetailsController(BillingContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<object> GetAll()
        {
            // Solo se devuelven datos relevantes para el cliente
            return _context.Details
                .Where(d => d.IsActive)
                .Select(d => new { d.Amount, d.Price, d.SubTotal })
                .ToList();
        }

        [HttpPost]
        public void Insert(Detail detail)
        {
            // El id y IsActive se asignan automáticamente
            detail.IsActive = true;
            _context.Details.Add(detail);
            _context.SaveChanges();
        }

        [HttpPut]
        public void Update(Detail detail)
        {
            var existing = _context.Details.Find(detail.DetailId);
            if (existing != null && existing.IsActive)
            {
                existing.ProductId = detail.ProductId;
                existing.InvoiceId = detail.InvoiceId;
                existing.Amount = detail.Amount;
                existing.Price = detail.Price;
                existing.SubTotal = detail.SubTotal;
                _context.SaveChanges();
            }
        }

        [HttpDelete]
        public void Delete(int id)
        {
            var detail = _context.Details.Find(id);
            if (detail != null && detail.IsActive)
            {
                detail.IsActive = false;
                _context.SaveChanges();
            }
        }
    }
}

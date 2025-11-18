using Microsoft.AspNetCore.Mvc;
using codefirst_S13.Models;

namespace codefirst_S13.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly BillingContext _context;

        public InvoicesController(BillingContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IEnumerable<object> GetAll()
        {
            
            return _context.Invoices
                .Where(i => i.IsActive)
                .Select(i => new { i.InvoiceNumber, i.Total })
                .ToList();
        }

        [HttpPost]
        public void Insert(Invoice invoice)
        {
            
            invoice.IsActive = true;
            _context.Invoices.Add(invoice);
            _context.SaveChanges();
        }

        [HttpPut]
        public void Update(Invoice invoice)
        {
            var existing = _context.Invoices.Find(invoice.InvoiceId);
            if (existing != null && existing.IsActive)
            {
                existing.CustomerId = invoice.CustomerId;
                existing.Date = invoice.Date;
                existing.InvoiceNumber = invoice.InvoiceNumber;
                existing.Total = invoice.Total;
                _context.SaveChanges();
            }
        }

        [HttpDelete]
        public void Delete(int id)
        {
            var invoice = _context.Invoices.Find(id);
            if (invoice != null && invoice.IsActive)
            {
                invoice.IsActive = false;
                _context.SaveChanges();
            }
        }
    }
}

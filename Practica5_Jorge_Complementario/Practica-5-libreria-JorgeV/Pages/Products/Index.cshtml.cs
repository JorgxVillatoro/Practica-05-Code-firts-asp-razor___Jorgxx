using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Practica_5_libreria_JorgeV.Data;
using Practica_5_libreria_JorgeV.Models;

namespace Practica_5_libreria_JorgeV.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Aquí cambiamos 'Product' por 'Products' en plural
        public IList<Product> Products { get; set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Products != null)
            {
                // Aquí también mapeamos usando la lista en plural
                Products = await _context.Products.ToListAsync();
            }
        }
    }
}
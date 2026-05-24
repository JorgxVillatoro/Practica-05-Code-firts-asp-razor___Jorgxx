using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Practica_5_libreria_JorgeV.Data;
using Practica_5_libreria_JorgeV.Models;

namespace Practica_5_libreria_JorgeV.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly Practica_5_libreria_JorgeV.Data.ApplicationDbContext _context;

        public DetailsModel(Practica_5_libreria_JorgeV.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Product Product { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);

            if (product is not null)
            {
                Product = product;

                return Page();
            }

            return NotFound();
        }
    }
}

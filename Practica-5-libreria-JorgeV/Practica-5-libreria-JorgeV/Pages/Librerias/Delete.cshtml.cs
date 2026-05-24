using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Practica_5_libreria_JorgeV.Data;
using Practica_5_libreria_JorgeV.Models;

namespace Practica_5_libreria_JorgeV.Pages.Librerias
{
    public class DeleteModel : PageModel
    {
        private readonly Practica_5_libreria_JorgeV.Data.ApplicationDbContext _context;

        public DeleteModel(Practica_5_libreria_JorgeV.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Libreria Libreria { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libreria = await _context.Librerias.FirstOrDefaultAsync(m => m.Id == id);

            if (libreria is not null)
            {
                Libreria = libreria;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var libreria = await _context.Librerias.FindAsync(id);
            if (libreria != null)
            {
                Libreria = libreria;
                _context.Librerias.Remove(Libreria);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}

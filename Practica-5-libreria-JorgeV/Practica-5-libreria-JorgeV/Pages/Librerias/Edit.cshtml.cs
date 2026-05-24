using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Practica_5_libreria_JorgeV.Data;
using Practica_5_libreria_JorgeV.Models;

namespace Practica_5_libreria_JorgeV.Pages.Librerias
{
    public class EditModel : PageModel
    {
        private readonly Practica_5_libreria_JorgeV.Data.ApplicationDbContext _context;

        public EditModel(Practica_5_libreria_JorgeV.Data.ApplicationDbContext context)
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

            var libreria =  await _context.Librerias.FirstOrDefaultAsync(m => m.Id == id);
            if (libreria == null)
            {
                return NotFound();
            }
            Libreria = libreria;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Libreria).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LibreriaExists(Libreria.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool LibreriaExists(int id)
        {
            return _context.Librerias.Any(e => e.Id == id);
        }
    }
}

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
    public class IndexModel : PageModel
    {
        private readonly Practica_5_libreria_JorgeV.Data.ApplicationDbContext _context;

        public IndexModel(Practica_5_libreria_JorgeV.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Libreria> Libreria { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Libreria = await _context.Librerias.ToListAsync();
        }
    }
}

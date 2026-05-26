using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Capitulo419798864.Data;
using Capitulo419798864.Models;
namespace Capitulo419798864.Pages
{
    public class CrearOficinasModel : PageModel
    {
        private readonly Capitulo419798864.Data.Capitulo419798864Context _context;

        public CrearOficinasModel(Capitulo419798864.Data.Capitulo419798864Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Oficina Oficina { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Oficina.Add(Oficina);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}

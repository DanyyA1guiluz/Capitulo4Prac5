using Capitulo419798864.Data;
using Capitulo419798864.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Capitulo419798864.Pages.Oficinas
{
    public class IndexModel : PageModel
    {
        private readonly Capitulo419798864Context _context;

        public IndexModel(Capitulo419798864Context context)
        {
            _context = context;
        }

        public List<Oficina> Oficinas { get; set; } = new List<Oficina>();

        public async Task OnGetAsync()
        {
            Oficinas = await _context.Oficina.ToListAsync();
        }
    }
}

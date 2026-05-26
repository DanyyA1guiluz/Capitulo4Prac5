using Capitulo419798864.Data;
using Capitulo419798864.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Capitulo419798864.Pages.Empleados
{
    public class IndexModel : PageModel
    {
        private readonly Capitulo419798864Context _context;

        public IndexModel(Capitulo419798864Context context)
        {
            _context = context;
        }

        public List<Empleado> Empleados { get; set; } = new List<Empleado>();

        public async Task OnGetAsync()
        {
            Empleados = await _context.Empleado.ToListAsync();
        }
    }
}

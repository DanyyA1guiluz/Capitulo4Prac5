using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Capitulo419798864.Models;

namespace Capitulo419798864.Data
{
    public class Capitulo419798864Context : DbContext
    {
        public Capitulo419798864Context(DbContextOptions<Capitulo419798864Context> options)
            : base(options)
        {
        }

        public DbSet<Capitulo419798864.Models.Empleado> Empleado { get; set; } = default!;
        public DbSet<Capitulo419798864.Models.Oficina> Oficina { get; set; } = default!;

    }
}

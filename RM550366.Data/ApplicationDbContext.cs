using Microsoft.EntityFrameworkCore;
using RM550366.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RM550366.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<Mecanico> Mecanicos { get; set; }
        public DbSet<OrdemServico> OrdemServico { get; set; }
    }
}

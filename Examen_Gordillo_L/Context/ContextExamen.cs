using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Gordillo_L.Context
{
    public class ContextExamen : DbContext // Heredar de DbContext para habilitar OnConfiguring
    {
        public DbSet<Models.Negocio> Negocio => Set<Models.Negocio>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=DANMA\\SQLEXPRESS;Database=Examen2doParcial;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
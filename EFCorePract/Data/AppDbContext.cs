using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFCorePract.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCorePract.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Users>Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=sql.ects;Database=Spisok_VAI;User Id=student_04;Password=student_04;TrustServerCertificate=True;");
        }
    }
}

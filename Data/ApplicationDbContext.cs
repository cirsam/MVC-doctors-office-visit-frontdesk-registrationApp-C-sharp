using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using registrationApp.Data;

namespace registrationApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
          : base(options)
        { }
        public DbSet<Registration> Registrations{ get; set; }
        public DbSet<RegistrationType> RegstrationTypes{ get; set; }
        public DbSet<VisitType> VisitTypes{ get; set; }
        public DbSet<VisitInformation> VisitInformations{ get; set; }
        
        
        

    }
}


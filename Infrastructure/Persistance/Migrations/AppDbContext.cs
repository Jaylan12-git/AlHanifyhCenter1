using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;


namespace Infrastructure.Persistance.Migrations
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<Session> Sessions { get; set; } = null!;
        public DbSet<StudentAttend> StudentAttends { get; set; } = null!;
        public DbSet<Times> Times { get; set; } = null!;
        public DbSet<Days> Days { get; set; } = null!;
    }
}

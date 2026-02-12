using FacialCDP.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace FacialCDP.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<Pessoa> Pessoas => Set<Pessoa>();
        public DbSet<Face> Faces => Set<Face>();
        public DbSet<Toten> Totens => Set<Toten>();

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}

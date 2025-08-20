using System.Collections.Generic;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Vetwebsite.Models;


namespace VetWebsite.Data
{
    public class VetDbContext : DbContext
    {
        public VetDbContext(DbContextOptions<VetDbContext> options) : base(options) { }

        public DbSet<Owner> Owners { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
    }
}


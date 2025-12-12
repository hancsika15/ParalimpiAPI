using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ParalimpiAPI.Models;

public partial class PralimpiaDbContext : DbContext
{
    public PralimpiaDbContext()
    {
    }

    public PralimpiaDbContext(DbContextOptions<PralimpiaDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Paralimpium> Paralimpia { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=paralimpiadb;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Paralimpium>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__paralimp__3213E83F68D6DDC0");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

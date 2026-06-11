using System;
using System.Collections.Generic;
using Lab9MK.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab9MK.Data;

public partial class PhoneBookDbDeys2307g1Context : DbContext
{
    public PhoneBookDbDeys2307g1Context()
    {
    }

    public PhoneBookDbDeys2307g1Context(DbContextOptions<PhoneBookDbDeys2307g1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Contact> Contacts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Deys\\SQLEXPRESS;Database=PhoneBookDB_Deys_2307g1;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Contacts__3214EC074ACBB7AD");

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

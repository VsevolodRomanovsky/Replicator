using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DefDatabase;

public partial class InformationSchemaContext : DbContext
{
    public InformationSchemaContext()
    {
    }

    public InformationSchemaContext(DbContextOptions<InformationSchemaContext> options)
        : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host = localhost; Port = 5432; Database = ams; User Id = postgres; Password = postgres");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("Russian_Russia.1251")
            .HasPostgresExtension("uuid-ossp");

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

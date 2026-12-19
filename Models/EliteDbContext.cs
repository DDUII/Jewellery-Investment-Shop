using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Assignment.Models;

public partial class EliteDbContext : DbContext
{
    public EliteDbContext()
    {
    }

    public EliteDbContext(DbContextOptions<EliteDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AllPawn> AllPawns { get; set; }

    public virtual DbSet<ArchivedRecord> ArchivedRecords { get; set; }

    public virtual DbSet<BagPawn> BagPawns { get; set; }

    public virtual DbSet<JewelleryPawn> JewelleryPawns { get; set; }

    public virtual DbSet<Repayment> Repayments { get; set; }

    public virtual DbSet<WatchPawn> WatchPawns { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Initial Catalog=Darrek;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AllPawn>(entity =>
        {
            entity.HasKey(e => e.PawnId).HasName("PK__tmp_ms_x__9865AE5313E484AE");

            entity.ToTable("AllPawn");

            entity.Property(e => e.PawnId)
                .ValueGeneratedNever()
                .HasColumnName("PawnID");
            entity.Property(e => e.LastModified).HasColumnType("datetime");
        });

        modelBuilder.Entity<ArchivedRecord>(entity =>
        {
            entity.HasKey(e => e.PawnId).HasName("PK__Archived__9865AE53CAFAE015");

            entity.Property(e => e.PawnId)
                .ValueGeneratedNever()
                .HasColumnName("PawnID");
        });

        modelBuilder.Entity<BagPawn>(entity =>
        {
            entity.HasKey(e => e.PawnId).HasName("PK__tmp_ms_x__9865AE539A63210F");

            entity.ToTable("BagPawn");

            entity.Property(e => e.PawnId)
                .ValueGeneratedNever()
                .HasColumnName("PawnID");
            entity.Property(e => e.Nric).HasColumnName("NRIC");
        });

        modelBuilder.Entity<JewelleryPawn>(entity =>
        {
            entity.HasKey(e => e.PawnId).HasName("PK__tmp_ms_x__9865AE535D0745C3");

            entity.ToTable("JewelleryPawn");

            entity.Property(e => e.PawnId)
                .ValueGeneratedNever()
                .HasColumnName("PawnID");
            entity.Property(e => e.Nric).HasColumnName("NRIC");
        });

        modelBuilder.Entity<Repayment>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__tmp_ms_x__55433A4BCDA422EE");

            entity.ToTable("Repayment");

            entity.Property(e => e.TransactionId)
                .ValueGeneratedNever()
                .HasColumnName("TransactionID");
            entity.Property(e => e.PaidDate).HasColumnType("datetime");
            entity.Property(e => e.PawnId).HasColumnName("PawnID");
        });

        modelBuilder.Entity<WatchPawn>(entity =>
        {
            entity.HasKey(e => e.PawnId).HasName("PK__tmp_ms_x__9865AE53CA73A847");

            entity.ToTable("WatchPawn");

            entity.Property(e => e.PawnId)
                .ValueGeneratedNever()
                .HasColumnName("PawnID");
            entity.Property(e => e.Nric).HasColumnName("NRIC");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

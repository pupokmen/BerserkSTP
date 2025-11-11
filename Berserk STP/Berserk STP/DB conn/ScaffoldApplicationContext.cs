using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Berserk_STP.ScaffoldModels;

public partial class ScaffoldApplicationContext : DbContext
{
    public ScaffoldApplicationContext()
    {
    }

    public ScaffoldApplicationContext(DbContextOptions<ScaffoldApplicationContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Card> Cards { get; set; }

    public virtual DbSet<Cardinstance> Cardinstances { get; set; }

    public virtual DbSet<Cardset> Cardsets { get; set; }

    public virtual DbSet<Collection> Collections { get; set; }

    public virtual DbSet<Face> Faces { get; set; }

    public virtual DbSet<Firstset> Firstsets { get; set; }

    public virtual DbSet<Rarity> Rarities { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=127.0.0.1;user=root;password=7098131EM_a;database=tcg_db", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.36-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Card>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("card");

            entity.HasIndex(e => e.ImageId, "id_image");

            entity.HasIndex(e => e.RarityId, "id_rarity");

            entity.HasIndex(e => e.SetId, "id_set");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cost)
                .HasDefaultValueSql("'1'")
                .HasColumnName("cost");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
            entity.Property(e => e.Path)
                .HasMaxLength(20)
                .HasDefaultValueSql("'/Data/Cards/10-1.jpg'")
                .HasColumnName("path");
            entity.Property(e => e.Position)
                .HasMaxLength(10)
                .HasDefaultValueSql("'0 0'")
                .HasColumnName("position");
            entity.Property(e => e.SetId).HasDefaultValueSql("'1'");

            entity.HasOne(d => d.Rarity).WithMany(p => p.Cards)
                .HasForeignKey(d => d.RarityId)
                .HasConstraintName("card_ibfk_2");

            entity.HasOne(d => d.Set).WithMany(p => p.Cards)
                .HasForeignKey(d => d.SetId)
                .HasConstraintName("card_ibfk_1");
        });

        modelBuilder.Entity<Cardinstance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("cardinstance");

            entity.HasIndex(e => e.IdCard, "id_card");

            entity.HasIndex(e => e.IdCollection, "id_collection");

            entity.HasIndex(e => e.IdFace, "id_face");

            entity.HasIndex(e => e.IdState, "id_state");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Count)
                .HasDefaultValueSql("'1'")
                .HasColumnName("cost");
            entity.Property(e => e.IdCard).HasColumnName("id_card");
            entity.Property(e => e.IdCollection).HasColumnName("id_collection");
            entity.Property(e => e.IdFace).HasColumnName("id_face");
            entity.Property(e => e.IdState).HasColumnName("id_state");

            entity.HasOne(d => d.IdCardNavigation).WithMany(p => p.Cardinstances)
                .HasForeignKey(d => d.IdCard)
                .HasConstraintName("cardinstance_ibfk_4");

            entity.HasOne(d => d.IdCollectionNavigation).WithMany(p => p.Cardinstances)
                .HasForeignKey(d => d.IdCollection)
                .HasConstraintName("cardinstance_ibfk_3");

            entity.HasOne(d => d.IdFaceNavigation).WithMany(p => p.Cardinstances)
                .HasForeignKey(d => d.IdFace)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("cardinstance_ibfk_2");

            entity.HasOne(d => d.IdStateNavigation).WithMany(p => p.Cardinstances)
                .HasForeignKey(d => d.IdState)
                .HasConstraintName("cardinstance_ibfk_1");
        });

        modelBuilder.Entity<Cardset>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("cardset");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AmountOfCards).HasColumnName("amountOfCards");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
            entity.Property(e => e.ReleaseDate).HasColumnName("releaseDate");
        });

        modelBuilder.Entity<Collection>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("collection");

            entity.HasIndex(e => e.UserId, "id_user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CollectionType)
                .HasMaxLength(20)
                .HasColumnName("collectionType");
            entity.Property(e => e.LastEdited).HasColumnName("lastEdited");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
            entity.Property(e => e.ReleaseDate).HasColumnName("releaseDate");

            entity.HasOne(d => d.User).WithMany(p => p.Collections)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("collection_ibfk_1");
        });

        modelBuilder.Entity<Face>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("face");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Modificator)
                .HasDefaultValueSql("'1'")
                .HasColumnName("modificator");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Firstset>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("firstset");

            entity.Property(e => e.Cost)
                .HasDefaultValueSql("'1'")
                .HasColumnName("cost");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
            entity.Property(e => e.Path)
                .HasMaxLength(20)
                .HasDefaultValueSql("'/Data/Cards/10-1.jpg'")
                .HasColumnName("path");
            entity.Property(e => e.Position)
                .HasMaxLength(10)
                .HasDefaultValueSql("'0 0'")
                .HasColumnName("position");
            entity.Property(e => e.SetId).HasDefaultValueSql("'1'");
        });

        modelBuilder.Entity<Rarity>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("rarity");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("state");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Modificator)
                .HasDefaultValueSql("'1'")
                .HasColumnName("modificator");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("user");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Login)
                .HasMaxLength(20)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(20)
                .HasColumnName("password");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

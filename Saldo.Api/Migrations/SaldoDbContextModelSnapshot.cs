using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Saldo.Api.Data;

#nullable disable

namespace Saldo.Api.Migrations
{
    [DbContext(typeof(SaldoDbContext))]
    partial class SaldoDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.16")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("Saldo.Api.Domain.Entities.User", entity =>
            {
                entity.Property<Guid>("Id")
                    .ValueGeneratedOnAdd()
                    .HasColumnType("uuid");

                entity.Property<DateTimeOffset>("CreatedAtUtc")
                    .HasColumnType("timestamp with time zone");

                entity.Property<string>("Email")
                    .IsRequired()
                    .HasMaxLength(320)
                    .HasColumnType("character varying(320)");

                entity.Property<string>("Name")
                    .IsRequired()
                    .HasMaxLength(150)
                    .HasColumnType("character varying(150)");

                entity.Property<string>("PasswordHash")
                    .IsRequired()
                    .HasColumnType("text");

                entity.HasKey("Id");

                entity.HasIndex("Email")
                    .IsUnique();

                entity.ToTable("Users");
            });
#pragma warning restore 612, 618
        }
    }
}

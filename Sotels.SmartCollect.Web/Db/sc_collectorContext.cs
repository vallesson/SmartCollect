using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Sotels.SmartCollect.Web.Db
{
    public partial class sc_collectorContext : DbContext
    {
        public sc_collectorContext()
        {
        }

        public sc_collectorContext(DbContextOptions<sc_collectorContext> options)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }


        public virtual DbSet<Collector> Collector { get; set; }
        public virtual DbSet<Counteraccount> Counteraccount { get; set; }
        public virtual DbSet<Country> Country { get; set; }
        public virtual DbSet<Employee> Employee { get; set; }
        public virtual DbSet<Gender> Gender { get; set; }
        public virtual DbSet<Zone> Zone { get; set; }
        public virtual DbSet<Collectorzone> Collectorzones { get; set; }
        public virtual DbSet<Currency> Currency { get; set; }
        //        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //        {
        //            if (!optionsBuilder.IsConfigured)
        //            {
        //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        //                optionsBuilder.UseNpgsql("Host=192.168.1.11;Database=sc_collector;Username=smartcollect;Password=P@ssw0rd");
        //            }
        //        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Collectorzone>(entity =>
            {
                entity.HasKey(e => new { e.Collectorid, e.Zonecode })
                    .HasName("collectorzone_pk");
                entity.ToTable("collectorzone");

                entity.Property(e => e.Collectorid).HasColumnName("collectorid");

                entity.Property(e => e.Zonecode)
                .HasColumnName("zonecode")
                .HasColumnType("character varying");

            });



            modelBuilder.Entity<Collector>(entity =>
            {
                entity.ToTable("collector");

                entity.HasIndex(e => e.Collectorcode, "collector_un")
                    .IsUnique();

                entity.Property(e => e.Collectorid)
                    .ValueGeneratedNever()
                    .HasColumnName("collectorid");

                entity.Property(e => e.Collectorcode)
                    .IsRequired()
                    .HasMaxLength(16)
                    .HasColumnName("collectorcode");

                entity.Property(e => e.Contactpersondob)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("contactpersondob");

                entity.Property(e => e.Contactpersonfirstname)
                    .IsRequired()
                    .HasMaxLength(64)
                    .HasColumnName("contactpersonfirstname");

                entity.Property(e => e.Contactpersonlastname)
                    .IsRequired()
                    .HasMaxLength(64)
                    .HasColumnName("contactpersonlastname");

                entity.Property(e => e.Createdby)
                    .IsRequired()
                    .HasMaxLength(32)
                    .HasColumnName("createdby");

                entity.Property(e => e.Creationdate)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("creationdate");

                entity.Property(e => e.Email)
                    .HasMaxLength(64)
                    .HasColumnName("email");

                entity.Property(e => e.Gendercode)
                    .IsRequired()
                    .HasMaxLength(8)
                    .HasColumnName("gendercode");

                entity.Property(e => e.Ididentity)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Isactive).HasColumnName("isactive");

                entity.Property(e => e.Login)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Maxallowedamountperday).HasColumnName("maxallowedamountperday");

                entity.Property(e => e.Mustchangepass).HasColumnName("mustchangepass");
                entity.Property(e => e.Localisation)
                .HasColumnName("localisation")
                .HasColumnType("character varying");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(64)
                    .HasColumnName("name");

                entity.Property(e => e.Nationnality)
                    .HasMaxLength(2)
                    .HasColumnName("nationnality");

                entity.Property(e => e.Password)
                    .HasColumnType("character varying");

                entity.Property(e => e.Photourl)
                    .HasColumnType("character varying")
                    .HasColumnName("photourl");

                entity.Property(e => e.Tel1)
                    .HasMaxLength(32)
                    .HasColumnName("tel1");

                entity.Property(e => e.Tel2)
                    .HasMaxLength(32)
                    .HasColumnName("tel2");

                entity.Property(e => e.Updatedate)
                    .HasColumnType("timestamp without time zone")
                    .HasColumnName("updatedate");

                entity.Property(e => e.Updatedby)
                    .IsRequired()
                    .HasMaxLength(32)
                    .HasColumnName("updatedby");

                entity.HasOne(d => d.GendercodeNavigation)
                    .WithMany(p => p.Collector)
                    .HasForeignKey(d => d.Gendercode)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("collector_fk");

                entity.HasOne(d => d.NationnalityNavigation)
                    .WithMany(p => p.Collector)
                    .HasForeignKey(d => d.Nationnality)
                    .HasConstraintName("collector_fk_nationality");
            });

            modelBuilder.Entity<Counteraccount>(entity =>
            {
                entity.HasKey(e => e.Alphabet)
                    .HasName("counteraccount_pk");

                entity.ToTable("counteraccount");

                entity.Property(e => e.Alphabet).HasMaxLength(150);

                entity.Property(e => e.Number).HasPrecision(18);
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.HasKey(e => e.Countryisocode2)
                    .HasName("country_pk");

                entity.ToTable("country");

                entity.HasIndex(e => e.Countryisocode3, "country_un")
                    .IsUnique();

                entity.HasIndex(e => e.Internetdomain, "country_un_internetdom")
                    .IsUnique();

                entity.HasIndex(e => e.Name, "country_un_name")
                    .IsUnique();

                entity.Property(e => e.Countryisocode2)
                    .HasMaxLength(2)
                    .HasColumnName("countryisocode2");

                entity.Property(e => e.Countryisocode3)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("countryisocode3");

                entity.Property(e => e.Currencycode)
                    .HasMaxLength(8)
                    .HasColumnName("currencycode");

                entity.Property(e => e.Internetdomain)
                    .HasMaxLength(16)
                    .HasColumnName("internetdomain");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .HasColumnName("name");

                entity.HasOne(d => d.CurrencyCodeNavigation)
                  .WithMany(p => p.Country)
                  .HasForeignKey(d => d.Currencycode)
                  .HasConstraintName("countryiso_fk");
            });
            modelBuilder.Entity<Currency>(entity =>
            {
                entity.HasKey(e => e.Code)
                    .HasName("currency_pk");

                entity.Property(e => e.Code).HasMaxLength(3);

                entity.Property(e => e.Name).HasMaxLength(256);

                entity.Property(e => e.Symbol).HasMaxLength(126);
            });
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Idemployee)
                    .HasName("employee_pk");

                entity.ToTable("employee");

                entity.Property(e => e.Idemployee).ValueGeneratedNever();

                entity.Property(e => e.Address)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Firstname)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Gender)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Ididentity)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Agencyid).HasColumnName("agencyid");

                entity.Property(e => e.Locationid);

                entity.Property(e => e.Zonecode).HasColumnType("character varying");

                entity.Property(e => e.Job).HasColumnType("character varying");

                entity.Property(e => e.Lastname)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Login)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Mob1)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasColumnType("character varying");
            });

            modelBuilder.Entity<Gender>(entity =>
            {
                entity.HasKey(e => e.Gendercode)
                    .HasName("gender_pk");

                entity.ToTable("gender");

                entity.Property(e => e.Gendercode)
                    .HasMaxLength(8)
                    .HasColumnName("gendercode");

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasColumnType("character varying")
                    .HasColumnName("value");
            });

            modelBuilder.Entity<Zone>(entity =>
            {
                entity.HasKey(e => e.Zonecode)
                    .HasName("zone_pk");

                entity.ToTable("zone");

                entity.HasIndex(e => e.Name, "zone_un")
                    .IsUnique();

                entity.Property(e => e.Isaffiliated)
                   .HasColumnName("isaffiliated")
                   .HasDefaultValueSql("false");

                entity.Property(e => e.Zonecode)
                    .HasMaxLength(8)
                    .HasColumnName("zonecode");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .HasColumnName("name");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

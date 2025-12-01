using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Sotels.SmartCollect.CollectorService.Db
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
        public virtual DbSet<Collectorpos> Collectorpos { get; set; }
        public virtual DbSet<Counteraccount> Counteraccount { get; set; }
        public virtual DbSet<Country> Country { get; set; }
        public virtual DbSet<Employee> Employee { get; set; }
        public virtual DbSet<Gender> Gender { get; set; }
        public virtual DbSet<Agencypos> Agencypos { get; set; }
        public virtual DbSet<Zone> Zone { get; set; }
        public virtual DbSet<Zonepos> Zonepos { get; set; }
        public virtual DbSet<Agency> Agency { get; set; }
        public virtual DbSet<Location> Location { get; set; }
        public virtual DbSet<Collectorzone> Collectorzones { get; set; }
        public virtual DbSet<Currency> Currency { get; set; }
        public virtual DbSet<Pos> Pos { get; set; }
        public virtual DbSet<Poshistory> Poshistory { get; set; }
        public virtual DbSet<StatusPos> StatusPos { get; set; }
        public virtual DbSet<Locationpos> Locationpos { get; set; }
        public virtual DbSet<Logs> Logs { get; set; }
        //        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //        {
        //            if (!optionsBuilder.IsConfigured)
        //            {
        //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        //                optionsBuilder.UseNpgsql("Host=192.168.1.11;Database=sc_collector;Username=smartcollect;Password=P@ssw0rd");
        //            }
        //        }

        [Obsolete]
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //********** Gestion TMS **********************************

            modelBuilder.Entity<Collectorpos>(entity =>
            {
                entity.HasKey(e => new { e.Posid, e.Collectorid })
                    .HasName("collectorpos_pk");

                entity.ToTable("collectorpos");

                entity.Property(e => e.Posid).HasColumnName("posid").HasColumnType("character varying");
                entity.Property(e => e.Serialnumber).HasColumnName("serialnumber").HasColumnType("character varying");

                entity.Property(e => e.Zonecode).HasColumnName("zonecode");

                entity.Property(e => e.Agencyid).HasColumnName("agencyid");

                entity.Property(e => e.Createdby)
                    .HasColumnName("createdby")
                    .HasMaxLength(32);

                entity.Property(e => e.Datecreation).HasColumnName("datecreation");

                entity.Property(e => e.Dateupdate).HasColumnName("dateupdate");

                entity.Property(e => e.Updateby)
                    .HasColumnName("updateby")
                    .HasMaxLength(32);
            });


            modelBuilder.Entity<Zonepos>(entity =>
            {
                entity.HasKey(e => new { e.Posid, e.Zonecode, e.Agencyid })
                    .HasName("zonepos_pk");

                entity.ToTable("zonepos");

                entity.Property(e => e.Posid).HasColumnName("posid").HasColumnType("character varying");
                entity.Property(e => e.Serialnumber).HasColumnName("serialnumber").HasColumnType("character varying");

                entity.Property(e => e.Zonecode).HasColumnName("zonecode");

                entity.Property(e => e.Agencyid).HasColumnName("agencyid");

                entity.Property(e => e.Createdby)
                    .HasColumnName("createdby")
                    .HasMaxLength(32);

                entity.Property(e => e.Datecreation).HasColumnName("datecreation");

                entity.Property(e => e.Dateupdate).HasColumnName("dateupdate");

                entity.Property(e => e.Updateby)
                    .HasColumnName("updateby")
                    .HasMaxLength(32);
            });


            modelBuilder.Entity<Locationpos>(entity =>
            {
                entity.HasKey(e => new { e.Posid, e.Locationid })
                    .HasName("locationpos_pk");

                entity.ToTable("locationpos");

                entity.Property(e => e.Posid)
                    .HasColumnName("posid")
                    .HasColumnType("character varying");

                entity.Property(e => e.Serialnumber)
                    .HasColumnName("serialnumber")
                    .HasColumnType("character varying");

                entity.Property(e => e.Createdby)
                    .HasColumnName("createdby")
                    .HasMaxLength(32);

                entity.Property(e => e.Datecreation).HasColumnName("datecreation");

                entity.Property(e => e.Dateupdate).HasColumnName("dateupdate");

                entity.Property(e => e.Locationid).HasColumnName("locationid");

                entity.Property(e => e.Updateby)
                    .HasColumnName("updateby")
                    .HasMaxLength(32);
            });

            modelBuilder.Entity<Agencypos>(entity =>
            {
                entity.HasKey(e => new { e.Posid, e.Locationid, e.Agencyid })
                    .HasName("agencypos_pk");

                entity.ToTable("agencypos");

                entity.Property(e => e.Posid)
                    .HasColumnName("posid")
                    .HasColumnType("character varying");

                entity.Property(e => e.Serialnumber).HasColumnName("serialnumber").HasColumnType("character varying");

                entity.Property(e => e.Locationid).HasColumnName("locationid");

                entity.Property(e => e.Agencyid).HasColumnName("agencyid");

                entity.Property(e => e.Createdby)
                    .HasColumnName("createdby")
                    .HasMaxLength(32);

                entity.Property(e => e.Datecreation).HasColumnName("datecreation");

                entity.Property(e => e.Dateupdate).HasColumnName("dateupdate");

                entity.Property(e => e.Updateby)
                    .HasColumnName("updateby")
                    .HasMaxLength(32);
            });

            modelBuilder.Entity<Poshistory>(entity =>
            {
                entity.ToTable("poshistory");

                entity.Property(e => e.Poshistoryid)
                    .HasColumnName("poshistoryid")
                    .ValueGeneratedNever();

                entity.Property(e => e.Action)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Dateaction).HasColumnName("dateaction");

                entity.Property(e => e.Description)
                    .HasColumnName("description")
                    .HasColumnType("character varying");

                entity.Property(e => e.Serialnumber)
                    .IsRequired()
                    .HasColumnName("serialnumber")
                    .HasColumnType("character varying");

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasColumnName("username")
                    .HasColumnType("character varying");
            });

            modelBuilder.Entity<Pos>(entity =>
            {
                entity.ToTable("pos");

                entity.HasIndex(e => e.Imei)
                    .HasName("pos_un_imei");

                entity.HasIndex(e => e.Serialnumber)
                    .HasName("pos_un_serial")
                    .IsUnique();

                entity.Property(e => e.Posid)
                    .HasColumnName("posid")
                    .HasMaxLength(16);

                entity.Property(e => e.Createdby)
                    .HasColumnName("createdby")
                    .HasMaxLength(32);

                entity.Property(e => e.Datecreation).HasColumnName("datecreation");

                entity.Property(e => e.Dateupdate).HasColumnName("dateupdate");

                entity.Property(e => e.Description)
                    .HasColumnName("description")
                    .HasColumnType("character varying");

                entity.Property(e => e.Imei)
                    .HasColumnName("imei")
                    .HasMaxLength(128);

                entity.Property(e => e.Isaffiliated)
                    .HasColumnName("isaffiliated")
                    .HasDefaultValueSql("false");


                entity.Property(e => e.Locationid).HasColumnName("locationid");

                entity.Property(e => e.StatusPosCode)
                    .IsRequired()
                    .HasColumnName("statusposcode")
                    .HasMaxLength(8);

                entity.Property(e => e.Serialnumber)
                    .HasColumnName("serialnumber")
                    .HasMaxLength(128);

                entity.Property(e => e.Updateby)
                    .HasColumnName("updateby")
                    .HasMaxLength(32);

                entity.HasOne(d => d.StatusPosCodeNavigation)
                    .WithMany(p => p.Pos)
                    .HasForeignKey(d => d.StatusPosCode)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("pos_fk");
            });

            modelBuilder.Entity<StatusPos>(entity =>
            {
                entity.HasKey(e => e.StatusPosCode)
                    .HasName("statuspos_pk");

                entity.ToTable("statuspos");

                entity.HasIndex(e => e.Value)
                    .HasName("statuspos_un")
                    .IsUnique();

                entity.Property(e => e.StatusPosCode)
                    .HasColumnName("statusposcode");

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasColumnName("value");
            });

            //*********************************************************************************************************

            modelBuilder.Entity<Logs>(entity =>
            {
                entity.HasKey(e => e.LogId)
                    .HasName("logs_pk");

                entity.ToTable("logs");

                entity.Property(e => e.LogId)
                    .HasColumnName("log_id")
                    .ValueGeneratedNever();

                entity.Property(e => e.Action)
                    .IsRequired()
                    .HasColumnName("action")
                    .HasColumnType("character varying");

                entity.Property(e => e.Datecreation).HasColumnName("datecreation");

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasColumnName("description")
                    .HasColumnType("character varying");

                entity.Property(e => e.ProfilName)
                    .IsRequired()
                    .HasColumnName("profil_name")
                    .HasColumnType("character varying");

                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasColumnName("user_name")
                    .HasColumnType("character varying");
            });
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

            modelBuilder.Entity<Location>(entity =>
            {
                entity.ToTable("location");

                entity.HasIndex(e => e.Name)
                    .HasName("location_name")
                    .IsUnique();

                entity.Property(e => e.Locationid)
                    .HasColumnName("locationid")
                    .ValueGeneratedNever();

                entity.Property(e => e.Createdby)
                    .HasColumnName("createdby")
                    .HasMaxLength(32);

                entity.Property(e => e.Datecreation).HasColumnName("datecreation");
                entity.Property(e => e.Parentid).HasColumnName("parentid");

                entity.Property(e => e.Dateupdate).HasColumnName("dateupdate");

                entity.Property(e => e.Name)
                    .HasColumnName("name")
                    .HasColumnType("character varying");

                entity.Property(e => e.Updateby)
                    .HasColumnName("updateby")
                    .HasMaxLength(32);
            });


            modelBuilder.Entity<Agency>(entity =>
            {
                entity.ToTable("agency");

                entity.HasIndex(e => e.Name)
                    .HasName("agency_name")
                    .IsUnique();

                entity.Property(e => e.Agencyid)
                    .HasColumnName("agencyid")
                    .ValueGeneratedNever();

                entity.Property(e => e.Createdby)
                    .HasColumnName("createdby")
                    .HasMaxLength(32);

                entity.Property(e => e.Datecreation).HasColumnName("datecreation");

                entity.Property(e => e.Dateupdate).HasColumnName("dateupdate");

                entity.Property(e => e.Locationid).HasColumnName("locationid");

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("name")
                    .HasColumnType("character varying");

                entity.Property(e => e.Updateby)
                    .HasColumnName("updateby")
                    .HasMaxLength(32);

                entity.HasOne(d => d.Location)
                    .WithMany(p => p.Agency)
                    .HasForeignKey(d => d.Locationid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("agency_fklocation");
            });


            modelBuilder.Entity<Collector>(entity =>
            {
                entity.ToTable("collector");

                entity.HasIndex(e => e.Collectorcode, "collector_un")
                    .IsUnique();

                entity.Property(e => e.Collectorid)
                    .ValueGeneratedNever()
                    .HasColumnName("collectorid");

                entity.Property(e => e.CommissionAmount).HasColumnName("commissionAmount"); ;

                entity.Property(e => e.RateCommission).HasColumnName("rateCommission");

                entity.Property(e => e.CollectorCommission).HasColumnName("collectorCommission");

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

                entity.Property(e => e.CommissioIsfix).HasColumnName("commissioIsfix");
                entity.Property(e => e.Agencyid).HasColumnName("agencyid");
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

                entity.HasOne(d => d.Agency)
                      .WithMany(p => p.Collector)
                      .HasForeignKey(d => d.Agencyid)
                      .OnDelete(DeleteBehavior.ClientSetNull)
                      .HasConstraintName("collector_fkagency");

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

                entity.Property(e => e.Agencyid).HasColumnName("agencyid");

                entity.Property(e => e.Locationid);

                entity.Property(e => e.Zonecode).HasColumnType("character varying"); 

                entity.Property(e => e.Firstname)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Gender)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Ididentity)
                    .IsRequired()
                    .HasColumnType("character varying");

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

                entity.Property(e => e.Agencyid).HasColumnName("agencyid");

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

                entity.HasOne(d => d.Agency)
                   .WithMany(p => p.Zone)
                   .HasForeignKey(d => d.Agencyid)
                   .OnDelete(DeleteBehavior.ClientSetNull)
                   .HasConstraintName("zone_fk");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

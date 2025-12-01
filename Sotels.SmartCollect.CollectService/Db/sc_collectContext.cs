using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Sotels.SmartCollect.CollectService.Db
{
    public partial class sc_collectContext : DbContext
    {
        public sc_collectContext()
        {
        }

        public sc_collectContext(DbContextOptions<sc_collectContext> options)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        public virtual DbSet<Collect> Collect { get; set; }
        public virtual DbSet<Zone> Zone { get; set; }
        public virtual DbSet<Activity> Activities { get; set; }

//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//        {
//            if (!optionsBuilder.IsConfigured)
//            {
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
//                optionsBuilder.UseNpgsql("Host=stssql;Database=sc_collect;Username=smartcollect;Password=P@ssw0rd");
//            }
//        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Activity>(entity =>
            {
                entity.ToTable("activity");

                entity.Property(e => e.ActivityId)
                   .HasColumnName("activityId")
                   .ValueGeneratedNever();

                entity.Property(e => e.Name).HasColumnName("name").HasColumnType("character varying");
                entity.Property(e => e.Description).HasColumnName("description").HasColumnType("character varying");
                entity.Property(e => e.CreateBy).HasColumnName("createBy").HasColumnType("character varying");
                entity.Property(e => e.UpdateBy).HasColumnName("updateBy").HasColumnType("character varying");
                entity.Property(e => e.StartDate).HasColumnName("startDate");
                entity.Property(e => e.EndDate).HasColumnName("endDate");
                entity.Property(e => e.UpdateDate).HasColumnName("updateDate");
                entity.Property(e => e.PaymentCount).HasColumnName("paymentCount");
                entity.Property(e => e.IsPeriodic).HasColumnName("isPeriodic");
                entity.Property(e => e.IsTontine).HasColumnName("isTontine");
                entity.Property(e => e.Isactive).HasColumnName("isactive");
                entity.Property(e => e.Photourl).HasColumnName("photourl").HasColumnType("character varying");
                entity.Property(e => e.MemberCount).HasColumnName("memberCount");
                entity.Property(e => e.Photo).HasColumnName("photo");
                entity.Property(e => e.Amount).HasColumnName("amount").HasColumnType("numeric");

            });


                modelBuilder.Entity<Collect>(entity =>
            {
               
                entity.ToTable("collect");

                entity.Property(e => e.Collectid)
                   .HasColumnName("collectid")
                   .ValueGeneratedNever();

               
                entity.Property(e => e.Collectcycleid).HasColumnName("collectcycleid");

                entity.Property(e => e.Collectdate).HasColumnName("collectdate");

                entity.Property(e => e.Collectedamount)
                    .HasColumnName("collectedamount")
                    .HasColumnType("numeric");


                entity.Property(e => e.Collectorid).HasColumnName("collectorid");

                entity.Property(e => e.Memberid).HasColumnName("memberid");

                entity.Property(e => e.Syncdate).HasColumnName("syncdate");

                entity.Property(e => e.Syncedby)
                    .IsRequired()
                    .HasColumnName("syncedby")
                    .HasMaxLength(128);
            });

            modelBuilder.Entity<Zone>(entity =>
            {
                entity.HasKey(e => e.Zonecode)
                    .HasName("zone_pk");

                entity.ToTable("zone");

                entity.HasIndex(e => e.Name)
                    .HasName("zone_un")
                    .IsUnique();

                entity.Property(e => e.Zonecode)
                    .HasColumnName("zonecode")
                    .HasMaxLength(8);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("name")
                    .HasMaxLength(128);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

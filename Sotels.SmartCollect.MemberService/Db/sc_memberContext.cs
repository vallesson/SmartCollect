using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Sotels.SmartCollect.MemberService.Db
{
    public partial class sc_memberContext : DbContext
    {
        public sc_memberContext()
        {
        }

        public sc_memberContext(DbContextOptions<sc_memberContext> options)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        public virtual DbSet<Collectcycle> Collectcycle { get; set; }
        public virtual DbSet<Country> Country { get; set; }
        public virtual DbSet<Gender> Gender { get; set; }
        public virtual DbSet<Member> Member { get; set; }
        public virtual DbSet<Currency> Currency { get; set; }
        public virtual DbSet<MemberActivity> MemberActivities { get; set; }

        //        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //        {
        //            if (!optionsBuilder.IsConfigured)
        //            {
        //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
        //                optionsBuilder.UseNpgsql("Host=stssql;Database=sc_member;Username=smartcollect;Password=P@ssw0rd");
        //            }
        //        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<MemberActivity>(entity =>
            {
                entity.HasKey(e => new { e.Memberid, e.ActivityId })
                    .HasName("memberActivity_pk");
                entity.ToTable("memberActivity");
                entity.Property(e => e.Memberid).HasColumnName("memberid");
                entity.Property(e => e.ActivityId).HasColumnName("ActivityId");            
              
            });


            modelBuilder.Entity<Collectcycle>(entity =>
            {
                entity.ToTable("collectcycle");

                entity.Property(e => e.ActivityId).HasColumnName("activityId");

                entity.Property(e => e.Collectcycleid)
                    .HasColumnName("collectcycleid")
                    .ValueGeneratedNever();
                entity.Property(e => e.IsTontine).HasColumnName("isTontine");
                entity.Property(e => e.Cycledaycount)
                    .HasColumnName("cycledaycount")
                    .HasDefaultValueSql("31");

                entity.Property(e => e.Name).HasColumnName("name").HasColumnType("character varying");

                entity.Property(e => e.Cyclesubscriptiondate).HasColumnName("cyclesubscriptiondate");
                entity.Property(e => e.EventDate).HasColumnName("eventDate");


                entity.Property(e => e.Isclosed).HasColumnName("isclosed");

                entity.Property(e => e.Memberid).HasColumnName("memberid");

                entity.Property(e => e.Negociatedcomission)
                    .HasColumnName("negociatedcomission")
                    .HasColumnType("numeric");

                entity.Property(e => e.Stake)
                    .HasColumnName("stake")
                    .HasColumnType("numeric");

                entity.HasOne(d => d.Member)
                    .WithMany(p => p.Collectcycle)
                    .HasForeignKey(d => d.Memberid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("collectcycle_fk");
            });

            modelBuilder.Entity<Country>(entity =>
            {
                entity.HasKey(e => e.Countryisocode2)
                    .HasName("country_pk");

                entity.ToTable("country");

                entity.HasIndex(e => e.Countryisocode3)
                    .HasName("country_un")
                    .IsUnique();

                entity.HasIndex(e => e.Internetdomain)
                    .HasName("country_un_internetdom")
                    .IsUnique();

                entity.HasIndex(e => e.Name)
                    .HasName("country_un_name")
                    .IsUnique();

                entity.Property(e => e.Countryisocode2)
                    .HasColumnName("countryisocode2")
                    .HasMaxLength(2);

                entity.Property(e => e.Countryisocode3)
                    .IsRequired()
                    .HasColumnName("countryisocode3")
                    .HasMaxLength(3);

                entity.Property(e => e.Currencycode)
                    .HasColumnName("currencycode")
                    .HasMaxLength(8);

                entity.Property(e => e.Internetdomain)
                    .HasColumnName("internetdomain")
                    .HasMaxLength(16);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("name")
                    .HasMaxLength(128);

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

            modelBuilder.Entity<Gender>(entity =>
            {
                entity.HasKey(e => e.Gendercode)
                    .HasName("gender_pk");

                entity.ToTable("gender");

                entity.Property(e => e.Gendercode)
                    .HasColumnName("gendercode")
                    .HasMaxLength(8);

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasColumnName("value")
                    .HasColumnType("character varying");
            });

            modelBuilder.Entity<Member>(entity =>
            {
                entity.ToTable("member");

                entity.HasIndex(e => e.Membercode)
                    .HasName("member_un")
                    .IsUnique();

                entity.Property(e => e.Memberid)
                    .HasColumnName("memberid")
                    .ValueGeneratedNever();

                entity.Property(e => e.Contactpersondob)
                    .HasColumnName("contactpersondob")
                    .HasColumnType("date");

                entity.Property(e => e.Contactpersonfirstname)
                    .IsRequired()
                    .HasColumnName("contactpersonfirstname")
                    .HasMaxLength(64);

                entity.Property(e => e.Contactpersonlastname)
                    .IsRequired()
                    .HasColumnName("contactpersonlastname")
                    .HasMaxLength(64);

                entity.Property(e => e.Createdby)
                    .IsRequired()
                    .HasColumnName("createdby")
                    .HasMaxLength(32);

                entity.Property(e => e.Creationdate).HasColumnName("creationdate");

                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(64);

                entity.Property(e => e.Gendercode)
                    .IsRequired()
                    .HasColumnName("gendercode")
                    .HasMaxLength(8);

                entity.Property(e => e.Isactive).HasColumnName("isactive");
                entity.Property(e => e.Isaproved).HasColumnName("isaproved");

                entity.Property(e => e.Membercode)
                    .IsRequired()
                    .HasColumnName("membercode")
                    .HasMaxLength(16);

                entity.Property(e => e.Localisation).HasColumnName("localisation").HasColumnType("character varying"); 

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasColumnName("name")
                    .HasMaxLength(64);

                entity.Property(e => e.Nationnality)
                    .HasColumnName("nationnality")
                    .HasMaxLength(2);

                entity.Property(e => e.Photourl)
                    .HasColumnName("photourl")
                    .HasColumnType("character varying");

                entity.Property(e => e.Tel1)
                    .HasColumnName("tel1")
                    .HasMaxLength(32);

                entity.Property(e => e.Tel2)
                    .HasColumnName("tel2")
                    .HasMaxLength(32);

                entity.Property(e => e.Photo)
                    .HasColumnName("photo");

                entity.Property(e => e.Ididentity)
                    .IsRequired()
                    .HasColumnType("character varying");

                entity.Property(e => e.Login)
                   .IsRequired()
                   .HasColumnType("character varying");

                entity.Property(e => e.Mustchangepass).HasColumnName("mustchangepass");

                entity.Property(e => e.IdentityDocument)
                    .HasColumnName("identityDocument");

                entity.Property(e => e.Password)
                  .HasColumnType("character varying");

                entity.Property(e => e.IdentityDocumentName)
                   .HasColumnName("identityDocumentName")
                   .HasColumnType("character varying");

                entity.Property(e => e.IdentityDocumentReference)
                  .HasColumnName("identityDocumentReference")
                  .HasColumnType("character varying");

                entity.Property(e => e.AdditionalIdentityDocument)
                    .HasColumnName("additionalIdentityDocument");

                entity.Property(e => e.AdditionalIdentityDocumentName)
                  .HasColumnName("additionalIdentityDocumentName")
                  .HasColumnType("character varying");

                entity.Property(e => e.Updatedate).HasColumnName("updatedate");

                entity.Property(e => e.Updatedby)
                    .IsRequired()
                    .HasColumnName("updatedby")
                    .HasMaxLength(32);

                entity.Property(e => e.Zonecode)
                    .IsRequired()
                    .HasColumnName("zonecode")
                    .HasMaxLength(8);

                entity.HasOne(d => d.GendercodeNavigation)
                    .WithMany(p => p.Member)
                    .HasForeignKey(d => d.Gendercode)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("member_fk");

                entity.HasOne(d => d.NationnalityNavigation)
                    .WithMany(p => p.Member)
                    .HasForeignKey(d => d.Nationnality)
                    .HasConstraintName("member_fk_nationality");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

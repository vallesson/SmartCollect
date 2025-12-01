using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Sotels.SmartCollect.PaymentService.Db
{
    public partial class sc_paymentContext : DbContext
    {
        public sc_paymentContext()
        {
        }

        public sc_paymentContext(DbContextOptions<sc_paymentContext> options)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

     
        public virtual DbSet<Transaction> Transaction { get; set; }
        public virtual DbSet<TransactionStatus> TransactionStatus { get; set; }
        public virtual DbSet<Transactiontype> Transactiontype { get; set; }
        public virtual DbSet<TransactionSens> TransactionSens { get; set; }
        public virtual DbSet<SettingApiPayment> SettingApiPayments { get; set; }
		public virtual DbSet<ReversalRequest> ReversalRequest { get; set; }

		//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		//        {
		//            if (!optionsBuilder.IsConfigured)
		//            {
		//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
		//                optionsBuilder.UseNpgsql("Host=stssql;Database=sc_payment;Username=smartcollect;Password=P@ssw0rd");
		//            }
		//        }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<SettingApiPayment>(entity =>
            {
                entity.Property(e => e.SettingApiPaymentId).ValueGeneratedNever();
                entity.Property(e => e.MerchantId).ValueGeneratedNever();
                entity.Property(e => e.ApiKey).HasColumnType("character varying"); ;
                entity.Property(e => e.CountryIsoCode).HasColumnType("character varying"); 
                entity.Property(e => e.CountryCode).HasColumnType("character varying"); 
                entity.Property(e => e.ReversalRate);
            });

            modelBuilder.Entity<TransactionStatus>(entity =>
            {
                entity.HasKey(e => e.TransactionStatusCode)
                    .HasName("transactionstatus_pk");

                entity.Property(e => e.TransactionStatusCode).HasMaxLength(8);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(128);
            });

            modelBuilder.Entity<Transactiontype>(entity =>
            {
                entity.HasKey(e => e.TransactiontypeCode)
                    .HasName("transactionstype_pk");

                entity.Property(e => e.TransactiontypeCode).HasMaxLength(8);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(128);
            });

            modelBuilder.Entity<TransactionSens>(entity =>
            {
                entity.HasKey(e => e.TransactionSensCode)
                    .HasName("transactionsens_pk");

                entity.Property(e => e.TransactionSensCode).HasColumnType("character varying");

                entity.Property(e => e.Name).HasColumnType("character varying");
            });


            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.Property(e => e.TransactionId).ValueGeneratedNever();

                entity.Property(e => e.Amount).HasPrecision(18, 4);

                entity.Property(e => e.ReverseAmount);

                entity.Property(e => e.CommissionAmount);

                entity.Property(e => e.Checksum).HasMaxLength(64);

                entity.Property(e => e.Transactiondate);
                entity.Property(e => e.EventDate);

                entity.Property(e => e.Memberid).ValueGeneratedNever();

                entity.Property(e => e.Collectorid).ValueGeneratedNever();
                entity.Property(e => e.Createby).HasColumnType("character varying");
                entity.Property(e => e.Collectid).ValueGeneratedNever();

                entity.Property(e => e.Collectcycleid).ValueGeneratedNever();

                entity.Property(e => e.Method)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Reference)
                   .HasMaxLength(64);
                entity.Property(e => e.UpdateDate);
                entity.Property(e => e.Updateby).HasColumnType("character varying");

                entity.Property(e => e.Provider)
                   .HasMaxLength(64);

                entity.Property(e => e.Msisdn).HasMaxLength(32);

                entity.Property(e => e.TransactionStatusCode)
                    .IsRequired()
                    .HasMaxLength(8);

                entity.Property(e => e.TransactiontypeCode)
                    .IsRequired()
                    .HasMaxLength(8);

                entity.Property(e => e.TransactionSensCode)
                   .IsRequired()
                   .HasMaxLength(8);

				entity.HasOne(d => d.ReversalRequest)
					.WithMany(p => p.Transaction)
					.HasForeignKey(d => d.ReversalId)
					.HasConstraintName("transaction_fk_reversal");

				entity.HasOne(d => d.TransactionStatusCodeNavigation)
                    .WithMany(p => p.Transaction)
                    .HasForeignKey(d => d.TransactionStatusCode)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("transaction_fk_trastatus");

                entity.HasOne(d => d.TransactiontypeCodeNavigation)
                    .WithMany(p => p.Transaction)
                    .HasForeignKey(d => d.TransactiontypeCode)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("transaction_fk_transacttype");

                entity.HasOne(d => d.TransactionSensCodeNavigation)
                    .WithMany(p => p.Transaction)
                    .HasForeignKey(d => d.TransactionSensCode)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("transaction_fk_transactsens");
            });

			modelBuilder.Entity<ReversalRequest>(entity =>
			{
				entity.HasKey(e => e.ReversalId)
					.HasName("reversalrequest_pk");
                
				entity.Property(e => e.ReversalId).ValueGeneratedNever();
				entity.Property(e => e.Amount).HasPrecision(18, 4);
				entity.Property(e => e.UpdateDate);
				entity.Property(e => e.PaymentDate);
				entity.Property(e => e.Updateby).HasColumnType("character varying");				
				entity.Property(e => e.PaidBy).HasColumnType("character varying");				
				entity.Property(e => e.Checksum).HasColumnType("character varying");
				entity.Property(e => e.CreateDate);
				entity.Property(e => e.Createby).HasColumnType("character varying");
				entity.Property(e => e.Description).HasColumnType("character varying");
				entity.Property(e => e.Msisdn).HasColumnType("character varying");
				entity.Property(e => e.ReversalStatus).HasColumnType("character varying");
				entity.Property(e => e.Memberid).ValueGeneratedNever();
				entity.Property(e => e.ActivityId).ValueGeneratedNever();
				entity.Property(e => e.Approbator).HasColumnType("character varying");
				entity.Property(e => e.Documentname).HasMaxLength(128);
				entity.Property(e => e.Reversed).HasDefaultValueSql("false");
				entity.Property(e => e.IsMobileMoney).HasDefaultValueSql("true");

			});

			OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

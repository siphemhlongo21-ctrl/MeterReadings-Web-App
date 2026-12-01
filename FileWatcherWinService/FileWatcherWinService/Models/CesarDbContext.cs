using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Linq;
using System.Web;
using FileWatcherWinService.Models;

namespace FileWatcherWinService.Models
{
    public class CesarDbContext : DbContext
    {
        public CesarDbContext()

            : base("CesarDbContext")
        {
        }

        public DbSet<EmailQueueItem> EmailQueue { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            //Include this to remove cascade deletions.

            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();

            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();

            // Mapping to value assist table for property information.

            modelBuilder.Entity<EmailQueueItem>().ToTable("tb_EmailQueue");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.EmailQueueId).HasColumnName("EmailQueueId");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.ApplicationId).HasColumnName("ApplicationId");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.EmailAccountId).HasColumnName("EmailAccountId");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.QueueDateTime).HasColumnName("QueueDateTime");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.ToList).HasColumnName("ToList");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.CcList).HasColumnName("CcList");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.BccList).HasColumnName("BccList");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.Subject).HasColumnName("Subject");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.Body).HasColumnName("Body");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.IsHtml).HasColumnName("IsHtml");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.FailureCount).HasColumnName("FailureCount");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.ReferenceId).HasColumnName("ReferenceId");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.ReferenceTypeId).HasColumnName("ReferenceTypeId");

            modelBuilder.Entity<EmailQueueItem>().Property(o => o.HasAttachments).HasColumnName("HasAttachments");

            modelBuilder.Entity<EmailQueueItem>().HasKey(o => o.EmailQueueId);
        }   
    }
}
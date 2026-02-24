using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace TimescaleApp_.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Models.ResultRecord> ResultRecords { get; set; }
        public DbSet<Models.DataRecord> DataRecords { get; set; }

        public ApplicationContext()
        {
            // ResultRecords = Set<Models.ResultRecord>();
            // DataRecords = Set<Models.DataRecord>();
            // Database.EnsureCreated();
        }

        public ApplicationContext(DbContextOptions<ApplicationContext> options)
            : base(options)
        {
            // ResultRecords = Set<Models.ResultRecord>();
            // DataRecords = Set<Models.DataRecord>();
            // Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json")
                    .Build();

                var connectionString = configuration["ConnectionStrings:DefaultConnection"];
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException(
                        "Connection string 'DefaultConnection' not found."
                    );
                }

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Models.DataRecord>().HasIndex(d => d.FileName);

            modelBuilder.Entity<Models.DataRecord>().HasIndex(d => d.Time);

            modelBuilder.Entity<Models.ResultRecord>().HasIndex(d => d.FileName);

            modelBuilder.Entity<Models.ResultRecord>().HasIndex(d => d.StartTime);

            modelBuilder.Entity<Models.ResultRecord>().HasIndex(d => d.AvgExecutionTime);

            modelBuilder.Entity<Models.ResultRecord>().HasIndex(d => d.AvgValue);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace IQSMART.Shared.Data.MigrationData
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            // Change this to any tenant DB connection string temporarily

            #region Sharadha Connection String
            //var connectionString = "Server=154.61.76.112,1533;Database=SECU1_IQ_DB_2025-26;User Id=bspl;Password=U^b1p7j61;TrustServerCertificate=True;MultipleActiveResultSets=true";
            #endregion


            #region SNS Industries 
            // 2025 - 26
            //var connectionString = "Server=154.61.76.112,1533;Database=SNSIQ_TESTING_DB_2025-26;User Id=bspl;Password=U^b1p7j61;TrustServerCertificate=True;MultipleActiveResultSets=true";
            
            // 2026 - 27
            //var connectionString = "Server=154.61.76.112,1533;Database=SNSIQ_DB_2026-27;User Id=bspl;Password=U^b1p7j61;TrustServerCertificate=True;MultipleActiveResultSets=true";

            #endregion

            #region Accucom Connection String
            //2025-26
            //var connectionString = "Server=154.61.76.112,1533;Database=AMSPIQ_Testing-DB2025-26;User Id=bspl;Password=U^b1p7j61;TrustServerCertificate=True;MultipleActiveResultSets=true";

            //2026-27
            //var connectionString = "Server=154.61.76.112,1533;Database=AMSPIQ_DB_2026-27;User Id=bspl;Password=U^b1p7j61;TrustServerCertificate=True;MultipleActiveResultSets=true";
            #endregion


            #region Local / Testing ConnectionString Local/Cloud

            var connectionString = "Server=DESKTOP-ELJD9FR\\SQLEXPRESS;Database=IQSmartDb_2025-26;User Id=sa;Password=aDMIN@123;TrustServerCertificate=True;MultipleActiveResultSets=true";
            //var connectionString = "Server=154.61.76.112,1533;Database=IQSMARTDEMO_DB_2025-26;User Id=bspl;Password=U^b1p7j61;TrustServerCertificate=True;MultipleActiveResultSets=true";
           
            #endregion


            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(connectionString);

            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}

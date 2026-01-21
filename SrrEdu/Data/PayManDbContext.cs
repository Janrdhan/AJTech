using Microsoft.EntityFrameworkCore;
using Razorpay.Api.Errors;
using SrrEdu.Models.APP;
using SrrEdu.Models.PayManApp;

namespace SrrEdu.Data
{
    public class PayManDbContext : DbContext
    {
        public PayManDbContext(DbContextOptions<PayManDbContext> options) : base(options)
        {
        }
        public DbSet<PayManUsers> payManUsers { get; set; }
        public DbSet<AadharDetails> aadharDetails { get; set; }
        public DbSet<UserDocuments> userDocuments { get; set; }
        public DbSet<PayManPayIn> payManPayIns { get; set; }
        public DbSet<PayManGateways> payManGateways { get; set; }
        public DbSet<PayManPayOut> payManPayOuts { get; set; }
        public DbSet<PayManBeneficiaryAccounts> payManBeneficiaryAccounts { get; set; }

        public DbSet<PayManHistory> payManHistories { get; set; }
        public DbSet<BillAvenueCreditCardBillers> billAvenueCreditCardBillers { get; set; }
        public DbSet<PayInProfiles> payInProfiles { get; set; }

        public DbSet<SignedDocument> signedDocument { get; set; }
        public DbSet<Gateways> gateways { get; set; }


        //new system models

        public DbSet<AppUser> AppUser { get; set; }
        public DbSet<OtpLog> OtpLogs { get; set; }

        public DbSet<RefreshToken> RefreshToken { get; set; }
        public DbSet<PMUsers> pMUsers { get; set; }
        public DbSet<AadharKycDetails> aadharKycDetails { get; set; }
        public DbSet<PanDetails> panDetails { get; set; }
        public DbSet<AadharDocument> aadharDocuments { get; set; }
        public DbSet<UserLookUp> userLookUps { get; set; }
        public DbSet<PaymanLookUp> paymanLookUps { get; set; }

    }
}

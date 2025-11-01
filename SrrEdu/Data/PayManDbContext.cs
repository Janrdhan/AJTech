using Microsoft.EntityFrameworkCore;
using Razorpay.Api.Errors;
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
    }
}

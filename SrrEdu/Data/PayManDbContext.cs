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
    }
}

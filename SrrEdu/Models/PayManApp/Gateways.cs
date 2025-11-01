namespace SrrEdu.Models.PayManApp
{
    public class Gateways
    {
            public Guid Id { get; set; }
            public string GatewayName { get; set; }
            public bool IsActive { get; set; }
            public bool Web { get; set; }
            public bool App { get; set; }
    }
}

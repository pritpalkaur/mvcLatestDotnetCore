namespace mvcLatestDotnetCore.Models
{
    public class Tenant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Subdomain { get; set; }  // Make sure this exists// per-tenant database
    }
}


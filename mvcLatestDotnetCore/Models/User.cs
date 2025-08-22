namespace mvcLatestDotnetCore.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public int TenantId { get; set; }
        public Tenant Tenant { get; set; }
    }
}
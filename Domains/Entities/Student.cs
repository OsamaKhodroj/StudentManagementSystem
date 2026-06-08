using Pioneersacademy.Domains.Enums;

namespace Pioneersacademy.Domains.Entities;

public sealed class Student : BaseEntity<int>
{ 
    public string Name { get; set; } 
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public Status StudentStatus { get; set; }
    public AccountStatus AccountStatus { get; set; }
}

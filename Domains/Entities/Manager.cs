using System;
using System.Collections.Generic;
using System.Text;

namespace Pioneersacademy.Domains.Entities;

public class Manager: BaseEntity<Guid>
{
    public string FullName { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
}

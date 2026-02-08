using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CleanArchitectureApplication.Domain.Common;

namespace CleanArchitectureApplication.Domain;
public class LeaveType: BaseEntity
{
    public string Name { get; set; } = string.Empty;
    
    public double DefaultDays { get; set; } = 0;
}

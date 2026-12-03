using System;
using System.Collections.Generic;
using System.Text;

namespace Bajaj.Corporate.Events.Domain.VMs;

public class AuthenticationResponse
{
    public bool IsAuthenticated { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string AuthToken { get; set; } = string.Empty;
    public string Message { get; set; }
}

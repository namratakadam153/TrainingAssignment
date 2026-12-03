using Bajaj.Corporate.Events.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bajaj.Corporate.Events.Application.Contract;

public interface ISecurityRepository
{
    Task<User> AuthenticateCredentials(string userName);
}

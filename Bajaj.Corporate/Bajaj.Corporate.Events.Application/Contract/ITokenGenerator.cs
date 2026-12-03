using Bajaj.Corporate.Events.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bajaj.Corporate.Events.Application.Contract;

public interface ITokenGenerator
{
    string GenerateToken(User user);
}

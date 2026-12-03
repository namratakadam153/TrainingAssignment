using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bajaj.Corporate.Events.Infrastructure;

public class SecurityRepository(DbContext dbContext) : ISecurityRepository
{
    public async Task<User?> AuthenticateCredentials(string userName)
    {
        var loggedInUser = await dbContext.Users
            .Include(u => u.Role)
            .SingleOrDefaultAsync(u => u.UserName == userName);

        return loggedInUser;
    }
}

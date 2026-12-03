
using Bajaj.Corporate.Events.Application.Contract;
using Bajaj.Corporate.Events.Domain;
using Bajaj.Corporate.Events.Domain.VMs;


namespace Bajaj.Corporate.Events.Application.Service;

public class SecurityService(
    ISecurityRepository _securityRepository,ITokenGenerator _tokenGenerator)

{
    public async Task<AuthenticationResponse> AuthenticateCredentials(User user)
    {
        var existingUser = await _securityRepository.AuthenticateCredentials(user.UserName);

        if (existingUser != null)
        {
            bool isUser = BCrypt.Net.BCrypt.Verify(
                user.Password,
                existingUser.Password
            );

            if (isUser == true)
            {
                string roleName  = existingUser.Role.RoleName; ;

                return new AuthenticationResponse()
                {
                    IsAuthenticated = true,
                    UserName = user.UserName,
                    AuthToken = _tokenGenerator.GenerateToken(existingUser),
                    Role = roleName,
                    Message = "You have logged in successfully!"
                };
            }
        }

        return new AuthenticationResponse()
        {
            IsAuthenticated = false,
            Message = "Login Failed! Please check your credentials!"
        };
    }
}

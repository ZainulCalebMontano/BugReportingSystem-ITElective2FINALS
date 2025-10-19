using Microsoft.AspNetCore.Identity;

namespace BugReportingSystem_Montano.Services.PasswordValidators
{
    public class CustomPasswordValidator<TUser> : IPasswordValidator<TUser> where TUser : class
    {
        public Task<IdentityResult> ValidateAsync(UserManager<TUser> manager, TUser user, string password)
        {
            var errors = new List<IdentityError>();

            if (password.Count(char.IsUpper) < 2)
            {
                errors.Add(new IdentityError { Code = "PasswordUppercase", Description = "Password must contain at least 2 uppercase letters." });
            }
            if (password.Count(char.IsDigit) < 3)
            {
                errors.Add(new IdentityError { Code = "PasswordDigits", Description = "Password must contain at least 3 digits." });
            }
            if (password.Count(ch => !char.IsLetterOrDigit(ch)) < 3)
            {
                errors.Add(new IdentityError { Code = "PasswordSymbols", Description = "Password must contain at least 3 symbols." });
            }

            if (errors.Any()) return Task.FromResult(IdentityResult.Failed(errors.ToArray()));
            return Task.FromResult(IdentityResult.Success);
        }
    }
}
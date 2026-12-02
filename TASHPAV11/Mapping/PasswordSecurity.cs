using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;


namespace TASHPAV11.Mapping
{
    public class PasswordSecurity
    {
        private static readonly PasswordHasher<object> hasher =
               new PasswordHasher<object>(
                   Options.Create(new PasswordHasherOptions
                   {
                       IterationCount = 220000
                   }));

        public static string HashPassword(string password)
        {
            return hasher.HashPassword(null!, password);
        }

        public static bool VerifyPassword(string storedHash,
                                          string enteredPassword)
        {
            return hasher.VerifyHashedPassword(
                null!, storedHash, enteredPassword)
                != PasswordVerificationResult.Failed;
        }
    }
}

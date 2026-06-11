using System.Security.Cryptography;
using System.Text;

namespace ASPTrainingAttendance.Services
{
    public interface IPasswordHasher
    {
 string HashPassword(string password, out string salt);
        bool VerifyPassword(string password, string hash, string salt);
    }

public class PasswordHasher : IPasswordHasher
 {
        private const int SaltSize = 32; // 256 bits
        private const int HashSize = 32; // 256 bits
        private const int Iterations = 100000; // PBKDF2 iterations

      public string HashPassword(string password, out string salt)
{
   // Generate a random salt
            byte[] saltBytes = new byte[SaltSize];
         using (var rng = RandomNumberGenerator.Create())
          {
   rng.GetBytes(saltBytes);
}
            salt = Convert.ToBase64String(saltBytes);

            // Hash the password with the salt
   byte[] hashBytes = HashPasswordWithSalt(password, saltBytes);
            return Convert.ToBase64String(hashBytes);
    }

   public bool VerifyPassword(string password, string hash, string salt)
        {
  try
       {
        byte[] saltBytes = Convert.FromBase64String(salt);
                byte[] hashBytes = Convert.FromBase64String(hash);

// Hash the provided password with the stored salt
                byte[] computedHash = HashPasswordWithSalt(password, saltBytes);

                // Compare the hashes
                return CryptographicOperations.FixedTimeEquals(hashBytes, computedHash);
        }
        catch
            {
                return false;
      }
        }

        private byte[] HashPasswordWithSalt(string password, byte[] salt)
    {
   using (var pbkdf2 = new Rfc2898DeriveBytes(
     password,
     salt,
          Iterations,
 HashAlgorithmName.SHA256))
          {
     return pbkdf2.GetBytes(HashSize);
            }
    }
    }
}

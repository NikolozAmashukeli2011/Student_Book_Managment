using System.Security.Cryptography;

namespace Student_Book_Managment.Helpers
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16; // salt's byte amount.
        private const int HashSize = 32; // hash's byte amount.
        private const int Iteration = 600_000; // amount of iteration for HMAC SHA256 hashing to pass into Pbkdf2 method.
        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256; // algorithm which will be used on each iteration.
        private static byte[] Hash(string password, byte[] salt) => Rfc2898DeriveBytes.Pbkdf2(password, salt, Iteration, Algorithm, HashSize); // Hash method taking string password
                                                                                                                                               //and byte array salt as a param, and returning hashed password (byte[]) by using Pbkdf2 method, which runs Hashing algorithm (SHA256 in our case) multiple of times (600k in my case).

        // Create method takes in string password as param, and returns tuple of hash and salt by generating random salt, 
        // hashing the passed in password with that salt, then turning that salt and hash (which are byte array) to string.
        public static (string hash, string salt) Create(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize); // generating random bytes, size of constant saltSize (16) to use as salt.
            byte[] hash = Hash(password, salt); // hashing the passed in password

            string saltResult = Convert.ToBase64String(salt); // byte[] -> string
            string hashResult = Convert.ToBase64String(hash);

            return (hashResult, saltResult);
        }

        // hashing the passed in password, and comparing it with stored hash, if they match, we return true.
        public static bool Verify(string password, string storedHash, string storedSalt)
        {
            byte[] salt = Convert.FromBase64String(storedSalt); // string storedSalt -> byte[]
            byte[] hash = Convert.FromBase64String(storedHash); // string storedhash -> byte[]

            byte[] passHash = Hash(password, salt); // string password -> hash (byte[]).

            return CryptographicOperations.FixedTimeEquals(passHash, hash);
            // not using simple == check because == comparator checks strings and arrays items one by one, so for example, if i have abc and abd, the == comparator returns false
            // on third check, which is not secure since attacker could check how long each check takes, and from that tiny difference he learns how much of their guess was right,
            // which allows them to learn hash byte by byte. FixedTimeEquals checks every byte, so where the difference is doesnt matter.
        }
    }
}
using System.Security.Cryptography;
using System.Text;

namespace ClinicManagementSystem.Classes
{
    public sealed record UserAccount(string Username, string Role);

    public sealed class UserAccountStore
    {
        private readonly string _filePath;

        public UserAccountStore()
        {
            string dataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ClinicManagementSystem");
            Directory.CreateDirectory(dataDirectory);
            _filePath = Path.Combine(dataDirectory, "Users.txt");
        }

        public bool HasAccounts => File.Exists(_filePath) && File.ReadLines(_filePath).Any(line => !string.IsNullOrWhiteSpace(line));

        public List<UserAccount> GetAccounts() => ReadAccounts().Select(account => new UserAccount(account.Username, account.Role)).ToList();

        public void CreateAccount(string username, string password, string role)
        {
            username = username.Trim();
            if (username.Length < 3 || username.Contains('|') || username.Contains('\r') || username.Contains('\n'))
            {
                throw new ArgumentException("Username must be at least 3 characters and cannot contain | or line breaks.");
            }
            if (password.Length < 8)
            {
                throw new ArgumentException("Password must be at least 8 characters.");
            }
            if (role is not ("Admin" or "Receptionist"))
            {
                throw new ArgumentException("Choose a valid user role.");
            }
            if (ReadAccounts().Any(account => account.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("That username already exists.");
            }

            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] passwordHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 210_000, HashAlgorithmName.SHA256, 32);
            string record = string.Join('|', username, role, Convert.ToHexString(salt), Convert.ToHexString(passwordHash));
            File.AppendAllText(_filePath, record + Environment.NewLine, Encoding.UTF8);
        }

        public UserAccount? Authenticate(string username, string password)
        {
            foreach ((string storedUsername, string role, byte[] salt, byte[] expectedHash) in ReadAccounts())
            {
                if (!storedUsername.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 210_000, HashAlgorithmName.SHA256, 32);
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash)
                    ? new UserAccount(storedUsername, role)
                    : null;
            }

            return null;
        }

        private List<(string Username, string Role, byte[] Salt, byte[] Hash)> ReadAccounts()
        {
            var accounts = new List<(string, string, byte[], byte[])>();
            if (!File.Exists(_filePath))
            {
                return accounts;
            }

            int lineNumber = 0;
            foreach (string line in File.ReadLines(_filePath))
            {
                lineNumber++;
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] fields = line.Split('|');
                if (fields.Length != 4 || fields[0].Length < 3 || fields[1] is not ("Admin" or "Receptionist"))
                {
                    throw new FormatException($"Invalid user account data at line {lineNumber}.");
                }

                try
                {
                    byte[] salt = Convert.FromHexString(fields[2]);
                    byte[] hash = Convert.FromHexString(fields[3]);
                    if (salt.Length != 16 || hash.Length != 32)
                    {
                        throw new FormatException("Invalid password hash.");
                    }
                    accounts.Add((fields[0], fields[1], salt, hash));
                }
                catch (FormatException exception)
                {
                    throw new FormatException($"Invalid user account data at line {lineNumber}.", exception);
                }
            }

            return accounts;
        }
    }
}

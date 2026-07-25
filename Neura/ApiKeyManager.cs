using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Neura
{
    /// <summary>
    /// Stores the user's API key encrypted on disk.
    /// Uses Windows DPAPI (bound to the current Windows user account) instead of a
    /// hardcoded application secret, since a secret embedded in source/binary can
    /// always be extracted by anyone who has the app installed.
    /// </summary>
    public static class ApiKeyManager
    {
        private static readonly string folder =
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Neura"
            );

        private static readonly string path =
            Path.Combine(folder, "apikey.dat");

        // Extra entropy, just adds a bit of defense-in-depth on top of DPAPI.
        private static readonly byte[] entropy = Encoding.UTF8.GetBytes("Neura-DPAPI-Entropy-v1");

        public static void SaveApiKey(string apiKey)
        {
            Directory.CreateDirectory(folder);

            byte[] plainBytes = Encoding.UTF8.GetBytes(apiKey);

            byte[] protectedBytes = ProtectedData.Protect(
                plainBytes,
                entropy,
                DataProtectionScope.CurrentUser);

            File.WriteAllBytes(path, protectedBytes);
        }

        public static string GetApiKey()
        {
            if (!File.Exists(path))
                return null;

            try
            {
                byte[] protectedBytes = File.ReadAllBytes(path);

                byte[] plainBytes = ProtectedData.Unprotect(
                    protectedBytes,
                    entropy,
                    DataProtectionScope.CurrentUser);

                return Encoding.UTF8.GetString(plainBytes);
            }
            catch (CryptographicException)
            {
                // Key was created on a different machine/user account, or the file is
                // corrupted. Treat it as "no key" instead of crashing the app.
                DeleteApiKey();
                return null;
            }
        }

        public static void DeleteApiKey()
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}

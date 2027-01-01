using System;
using System.Threading.Tasks;
using PyMasker.Licensing;

namespace PyMaskerExample
{
    internal static class Program
    {
        private const string KEY_ENV = "LICENSE_KEY";
        private const string VAR_ENV = "SERVER_VAR";
        private const string FILE_ENV = "SERVER_FILE";

        private static string ReadKey()
        {
            var envKey = Environment.GetEnvironmentVariable(KEY_ENV);
            if (!string.IsNullOrWhiteSpace(envKey))
            {
                return envKey.Trim();
            }
            Console.Write("License key: ");
            return (Console.ReadLine() ?? string.Empty).Trim();
        }

        private static async Task RunProtectedFlowAsync(LicenseClient client)
        {
            Console.WriteLine("Status: active");
            Console.WriteLine($"Label: {(string.IsNullOrEmpty(client.Label) ? "none" : client.Label)}");
            Console.WriteLine($"Expires: {(string.IsNullOrEmpty(client.ExpiresAt) ? "lifetime" : client.ExpiresAt)}");
            Console.WriteLine($"HWID: {client.Hwid}");

            var varName = (Environment.GetEnvironmentVariable(VAR_ENV) ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(varName))
            {
                var value = await client.GetVarAsync(varName);
                Console.WriteLine($"Var {varName}: {value}");
            }

            var fileName = (Environment.GetEnvironmentVariable(FILE_ENV) ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(fileName))
            {
                var raw = await client.DownloadFileAsync(fileName);
                Console.WriteLine($"File {fileName}: {raw.Length} bytes");
            }

            var live = await client.CheckAsync();
            Console.WriteLine($"Live check: {live}");
        }

        public static async Task<int> Main()
        {
            var key = ReadKey();
            if (string.IsNullOrEmpty(key))
            {
                Console.Error.WriteLine("Missing license key.");
                return 1;
            }

            using var client = new LicenseClient();
            var ok = await client.AuthAsync(key);
            if (!ok)
            {
                Console.Error.WriteLine($"Denied: {client.LastErrorCode} {client.LastError}");
                return 1;
            }

            try
            {
                await RunProtectedFlowAsync(client);
            }
            finally
            {
                await client.LogoutAsync();
            }
            return 0;
        }
    }
}

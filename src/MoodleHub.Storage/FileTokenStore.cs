using System.Security.Cryptography;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Logging;
using MoodleHub.Core.Auth;
using MoodleHub.Core.Configuration;

namespace MoodleHub.Storage
{
    /// <summary>JSON file with one encrypted token per instance name.</summary>
    public class FileTokenStore : ITokenStore
    {
        private readonly JsonFile<Dictionary<string, string>> _file;
        private readonly IDataProtectionProvider _protectionProvider;
        private readonly ILogger<FileTokenStore> _logger;
        private readonly Lock _lock = new();

        public FileTokenStore(string path, IDataProtectionProvider protectionProvider, ILogger<FileTokenStore> logger)
        {
            _file = new JsonFile<Dictionary<string, string>>(path, logger);
            _protectionProvider = protectionProvider;
            _logger = logger;
        }

        public Task<string?> GetAsync(MoodleInstance instance, CancellationToken ct = default)
        {
            lock (_lock)
            {
                var encrypted = _file.Read().GetValueOrDefault(instance.Name);
                return Task.FromResult(encrypted == null ? null : Decrypt(instance, encrypted));
            }
        }

        public Task SetAsync(MoodleInstance instance, string token, CancellationToken ct = default)
            => Change(tokens => tokens[instance.Name] = GetProtector(instance).Protect(token));

        public Task RemoveAsync(MoodleInstance instance, CancellationToken ct = default)
            => Change(tokens => tokens.Remove(instance.Name));

        private Task Change(Action<Dictionary<string, string>> change)
        {
            lock (_lock)
            {
                var tokens = _file.Read();
                change(tokens);
                _file.Write(tokens);
            }
            return Task.CompletedTask;
        }

        private string? Decrypt(MoodleInstance instance, string encrypted)
        {
            try
            {
                return GetProtector(instance).Unprotect(encrypted);
            }
            catch (CryptographicException)
            {
                _logger.LogWarning("The stored token for {Instance} cannot be decrypted (keys or BaseUrl changed). Log in again.", instance.Name);
                return null;
            }
        }

        // The base URL is part of the purpose, so a token cannot be read after the instance was pointed elsewhere
        private IDataProtector GetProtector(MoodleInstance instance)
            => _protectionProvider.CreateProtector(
                "MoodleHub.Token",
                instance.Name.ToLowerInvariant(),
                instance.BaseUrl.TrimEnd('/').ToLowerInvariant());
    }
}

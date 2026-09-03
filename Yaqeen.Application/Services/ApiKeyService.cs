using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;
using Yaqeen.Application.DTOs.ApiKey;
using Yaqeen.Application.Options;
using Yaqeen.Application.ServiceContracts;
using Yaqeen.Domain.Entities;
using Yaqeen.Domain.RepositoryContracts;

namespace Yaqeen.Application.Services
{
    public class ApiKeyService(IApiKeyRepository apiKeyRepository, IMemoryCache cache, ILogger<ApiKeyService> logger, IOptions<CacheOptions> cacheOptions) : IApiKeyService
    {
        private readonly CacheOptions _cacheOptions = cacheOptions.Value;

        public async Task<IssueApiKeyResponseDto> IssueApiKeyAsync(IssueApiKeyRequestDto issueApiKeyRequest, CancellationToken cancellationToken = default)
        {
            var plaintext = GenerateApiKey("yq_live_");

            var apiKey = new ApiKey
            {
                KeyPrefix = plaintext[..12],
                KeyHash = Hash(plaintext),
                ClientName = issueApiKeyRequest.ClientName,
                ClientId = issueApiKeyRequest.ClientId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = issueApiKeyRequest.ExpiratinDays.HasValue
                    ? DateTime.UtcNow.AddDays(issueApiKeyRequest.ExpiratinDays.Value)
                    : null
            };

            await apiKeyRepository.AddAsync(apiKey, cancellationToken);
            await apiKeyRepository.SaveChangesAsync(cancellationToken);

            return new IssueApiKeyResponseDto
            {
                ClientName = apiKey.ClientName,
                PlaintextKey = plaintext,
                ExpiresAt = apiKey.ExpiresAt
            };
        }

        public async Task<ApiKeyValidationResult> ValidateAsync(string plaintextKey, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(plaintextKey)) return ApiKeyValidationResult.Invalid("API key is empty.");

            var prefix = plaintextKey.Length >= 12 ? plaintextKey[..12] : plaintextKey;
            var hashedKey = Hash(plaintextKey);

            var chacheKey = $"api_key_{hashedKey[..12]}";
            var chachedEntity = await GetOrCreateCachedAsync(chacheKey, () => apiKeyRepository.GetByKeyHashAsync(hashedKey, cancellationToken));


            if (chachedEntity is null) return ApiKeyValidationResult.Invalid("API key not found.", prefix);

            if (!chachedEntity.IsActive) return ApiKeyValidationResult.Invalid("API key is inactive.", prefix);

            if (chachedEntity.ExpiresAt.HasValue && chachedEntity.ExpiresAt.Value <= DateTime.UtcNow)
                return ApiKeyValidationResult.Invalid("API key has expired.", prefix);

            return ApiKeyValidationResult.Valid(chachedEntity.Id, chachedEntity.ClientName, chachedEntity.ClientId, prefix);
        }

        private static string Hash(string plaintextKey)
        {
            Span<byte> hash = stackalloc byte[32];
            SHA256.HashData(Encoding.UTF8.GetBytes(plaintextKey), hash);
            return Convert.ToHexString(hash);
        }

        private static string GenerateApiKey(string prefix = "yq_live_")
        {
            Span<byte> bytes = stackalloc byte[32];
            RandomNumberGenerator.Fill(bytes);
            var secret = Convert.ToBase64String(bytes)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
            return $"{prefix}{secret}";
        }

        private async Task<T?> GetOrCreateCachedAsync<T>(string cacheKey, Func<Task<T>> factory)
        {
            return await cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                entry.SetSlidingExpiration(TimeSpan.FromSeconds(_cacheOptions.SlidingExpirationInSeconds))
                     .SetAbsoluteExpiration(TimeSpan.FromMinutes(_cacheOptions.AbsoluteExpirationInMinutes));

                if (logger.IsEnabled(LogLevel.Information))
                {
                    logger.LogInformation("Cache miss for key: {CacheKey}. Fetching from database.", cacheKey);
                }

                return await factory();
            });
        }
    }
}

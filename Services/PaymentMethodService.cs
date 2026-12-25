using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Car_House.DTOs;
using Car_House.Interfaces;
using Car_House.Models;
using Car_House.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace Car_House.Services;

public class PaymentMethodService : IPaymentMethodService
{
    private readonly AppDbContext dbContext;

    public PaymentMethodService(AppDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<SavedPaymentMethodDto>> GetPaymentMethodsAsync(Guid userId)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var cards = await dbContext.SavedPaymentMethods
            .AsNoTracking()
            .Where(spm => spm.CustomerId == customerId && spm.IsActive)
            .OrderByDescending(spm => spm.IsDefault)
            .ThenByDescending(spm => spm.CreatedAtUtc)
            .ToListAsync();

        return cards.Select(MapToDto).ToList();
    }

    public async Task<SavedPaymentMethodDto> AddPaymentMethodAsync(Guid userId, AddPaymentMethodDto dto)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var cardholderName = dto.CardholderName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(cardholderName))
            throw new ArgumentException("Cardholder name is required.");

        var (expiryMonth, expiryYear) = ParseAndValidateExpiry(dto.ExpiryDate, dto.ExpiryMonth, dto.ExpiryYear);

        string providerName;
        string providerToken;
        string cardBrand;
        string last4;

        if (!string.IsNullOrWhiteSpace(dto.ProviderPaymentMethodToken))
        {
            providerName = string.IsNullOrWhiteSpace(dto.ProviderName) ? "PaymentGateway" : dto.ProviderName.Trim();
            providerToken = dto.ProviderPaymentMethodToken.Trim();

            if (string.IsNullOrWhiteSpace(dto.Last4) || !Regex.IsMatch(dto.Last4.Trim(), @"^\d{4}$"))
                throw new ArgumentException("Last 4 card digits are required when adding a tokenized payment method.");

            last4 = dto.Last4.Trim();
            cardBrand = NormalizeCardBrand(dto.CardBrand, null);

            var duplicateToken = await dbContext.SavedPaymentMethods
                .AnyAsync(spm => spm.CustomerId == customerId
                    && spm.ProviderName == providerName
                    && spm.ProviderPaymentMethodToken == providerToken
                    && spm.IsActive);

            if (duplicateToken)
                throw new InvalidOperationException("This payment card is already saved to your account.");
        }
        else if (!string.IsNullOrWhiteSpace(dto.CardNumber))
        {
            var digits = Regex.Replace(dto.CardNumber.Trim(), @"[\s\-]", "");
            if (digits.Length < 16 || digits.Length > 19 || !digits.All(char.IsAsciiDigit))
                throw new ArgumentException("Please enter a valid 16-to-19-digit card number.");

            cardBrand = NormalizeCardBrand(dto.CardBrand, digits);
            last4 = digits[^4..];

            // Generate an opaque vault reference and never persist or log the raw card number
            providerName = string.IsNullOrWhiteSpace(dto.ProviderName) ? "SimulatedVault" : dto.ProviderName.Trim();
            providerToken = $"sim_tok_{Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant()}";
        }
        else
        {
            throw new ArgumentException("Either a gateway payment token or a card number must be provided.");
        }

        var hasActiveCards = await dbContext.SavedPaymentMethods
            .AnyAsync(spm => spm.CustomerId == customerId && spm.IsActive);

        var shouldBeDefault = dto.SetAsDefault || !hasActiveCards;
        var now = DateTime.UtcNow;

        await using var tx = await dbContext.Database.BeginTransactionAsync();

        if (shouldBeDefault)
        {
            await ClearCurrentDefaultAsync(customerId, now);
        }

        var newCard = new SavedPaymentMethod
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            ProviderName = providerName,
            ProviderPaymentMethodToken = providerToken,
            CardBrand = cardBrand,
            Last4 = last4,
            CardholderName = cardholderName,
            ExpiryMonth = expiryMonth,
            ExpiryYear = expiryYear,
            IsDefault = shouldBeDefault,
            IsActive = true,
            CreatedAtUtc = now
        };

        dbContext.SavedPaymentMethods.Add(newCard);
        await dbContext.SaveChangesAsync();
        await tx.CommitAsync();

        return MapToDto(newCard);
    }

    public async Task<SavedPaymentMethodDto> UpdatePaymentMethodAsync(Guid userId, Guid paymentMethodId, UpdatePaymentMethodDto dto)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var card = await dbContext.SavedPaymentMethods
            .SingleOrDefaultAsync(spm => spm.Id == paymentMethodId && spm.CustomerId == customerId && spm.IsActive);

        if (card is null)
            throw new KeyNotFoundException("Payment method not found.");

        var cardholderName = dto.CardholderName?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(cardholderName))
            throw new ArgumentException("Cardholder name is required.");

        var (expiryMonth, expiryYear) = ParseAndValidateExpiry(dto.ExpiryDate, dto.ExpiryMonth, dto.ExpiryYear);
        var now = DateTime.UtcNow;

        await using var tx = await dbContext.Database.BeginTransactionAsync();

        if (dto.SetAsDefault == true && !card.IsDefault)
        {
            await ClearCurrentDefaultAsync(customerId, now, excludeCardId: card.Id);
            card.IsDefault = true;
        }
        else if (dto.SetAsDefault == false && card.IsDefault)
        {
            var replacement = await dbContext.SavedPaymentMethods
                .Where(spm => spm.CustomerId == customerId && spm.IsActive && spm.Id != card.Id)
                .OrderByDescending(spm => spm.CreatedAtUtc)
                .FirstOrDefaultAsync();

            if (replacement is not null)
            {
                card.IsDefault = false;
                card.UpdatedAtUtc = now;
                await dbContext.SaveChangesAsync();

                replacement.IsDefault = true;
                replacement.UpdatedAtUtc = now;
            }
        }

        card.CardholderName = cardholderName;
        card.ExpiryMonth = expiryMonth;
        card.ExpiryYear = expiryYear;
        card.UpdatedAtUtc = now;

        await dbContext.SaveChangesAsync();
        await tx.CommitAsync();

        return MapToDto(card);
    }

    public async Task<SavedPaymentMethodDto> SetDefaultPaymentMethodAsync(Guid userId, Guid paymentMethodId)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var card = await dbContext.SavedPaymentMethods
            .SingleOrDefaultAsync(spm => spm.Id == paymentMethodId && spm.CustomerId == customerId && spm.IsActive);

        if (card is null)
            throw new KeyNotFoundException("Payment method not found.");

        if (!card.IsDefault)
        {
            var now = DateTime.UtcNow;
            await using var tx = await dbContext.Database.BeginTransactionAsync();

            await ClearCurrentDefaultAsync(customerId, now, excludeCardId: card.Id);

            card.IsDefault = true;
            card.UpdatedAtUtc = now;

            await dbContext.SaveChangesAsync();
            await tx.CommitAsync();
        }

        return MapToDto(card);
    }

    public async Task DeletePaymentMethodAsync(Guid userId, Guid paymentMethodId)
    {
        var customerId = await ResolveActiveCustomerIdAsync(userId);

        var card = await dbContext.SavedPaymentMethods
            .SingleOrDefaultAsync(spm => spm.Id == paymentMethodId && spm.CustomerId == customerId && spm.IsActive);

        if (card is null)
            throw new KeyNotFoundException("Payment method not found.");

        var wasDefault = card.IsDefault;
        var now = DateTime.UtcNow;

        await using var tx = await dbContext.Database.BeginTransactionAsync();

        card.IsActive = false;
        card.IsDefault = false;
        card.DeactivatedAtUtc = now;
        card.UpdatedAtUtc = now;

        await dbContext.SaveChangesAsync();

        if (wasDefault)
        {
            var nextDefault = await dbContext.SavedPaymentMethods
                .Where(spm => spm.CustomerId == customerId && spm.IsActive)
                .OrderByDescending(spm => spm.CreatedAtUtc)
                .FirstOrDefaultAsync();

            if (nextDefault is not null)
            {
                nextDefault.IsDefault = true;
                nextDefault.UpdatedAtUtc = now;
                await dbContext.SaveChangesAsync();
            }
        }

        await tx.CommitAsync();
    }

    private async Task ClearCurrentDefaultAsync(Guid customerId, DateTime now, Guid? excludeCardId = null)
    {
        var currentDefaults = await dbContext.SavedPaymentMethods
            .Where(spm => spm.CustomerId == customerId && spm.IsActive && spm.IsDefault && (excludeCardId == null || spm.Id != excludeCardId.Value))
            .ToListAsync();

        if (currentDefaults.Count > 0)
        {
            foreach (var existing in currentDefaults)
            {
                existing.IsDefault = false;
                existing.UpdatedAtUtc = now;
            }

            // Persist before setting the new default so UX_SavedPaymentMethods_DefaultPerCustomer is never violated
            await dbContext.SaveChangesAsync();
        }
    }

    private async Task<Guid> ResolveActiveCustomerIdAsync(Guid userId)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(u => u.CustomerProfile)
            .SingleOrDefaultAsync(u => u.Id == userId);

        if (user is null || user.AccountStatus != AccountStatus.Active)
            throw new UnauthorizedAccessException("Account is not active or could not be found.");

        if (user.CustomerProfile is null)
            throw new InvalidOperationException("Payment methods are only available for customer accounts.");

        if (user.CustomerProfile.IsBanned)
            throw new UnauthorizedAccessException("Your account has been banned.");

        return user.CustomerProfile.Id;
    }

    private static (byte Month, short Year) ParseAndValidateExpiry(string? expiryDate, byte? expiryMonth, short? expiryYear)
    {
        int month;
        int year;

        if (!string.IsNullOrWhiteSpace(expiryDate))
        {
            var match = Regex.Match(expiryDate.Trim(), @"^(?<m>\d{1,2})\s*/\s*(?<y>\d{2}|\d{4})$");
            if (!match.Success)
                throw new ArgumentException("Expiry date must be in MM/YY or MM/YYYY format.");

            month = int.Parse(match.Groups["m"].Value);
            year = int.Parse(match.Groups["y"].Value);
        }
        else if (expiryMonth.HasValue && expiryYear.HasValue)
        {
            month = expiryMonth.Value;
            year = expiryYear.Value;
        }
        else
        {
            throw new ArgumentException("Card expiry date is required.");
        }

        if (month < 1 || month > 12)
            throw new ArgumentException("Expiry month must be between 01 and 12.");

        if (year < 100)
            year += 2000;

        var now = DateTime.UtcNow;
        if (year < now.Year || (year == now.Year && month < now.Month) || year > now.Year + 25)
            throw new ArgumentException("Card expiry date is invalid or expired.");

        return ((byte)month, (short)year);
    }

    private static string NormalizeCardBrand(string? explicitBrand, string? digits)
    {
        if (!string.IsNullOrWhiteSpace(digits))
        {
            // Egyptian Meeza BIN ranges (e.g., 5078xx / 50xxxx)
            if (digits.StartsWith("5078", StringComparison.Ordinal) || digits.StartsWith("50", StringComparison.Ordinal))
                return "Meeza";

            if (digits.StartsWith('4'))
                return "Visa";

            if (digits.Length >= 2 && int.TryParse(digits[..2], out var twoDigitPrefix) && twoDigitPrefix is >= 51 and <= 55)
                return "Mastercard";

            if (digits.Length >= 4 && int.TryParse(digits[..4], out var fourDigitPrefix) && fourDigitPrefix is >= 2221 and <= 2720)
                return "Mastercard";
        }

        if (!string.IsNullOrWhiteSpace(explicitBrand))
        {
            var trimmed = explicitBrand.Trim();
            return trimmed.ToLowerInvariant() switch
            {
                "visa" => "Visa",
                "mastercard" or "master card" => "Mastercard",
                "meeza" or "ميزة" => "Meeza",
                _ => trimmed.Length > 30 ? trimmed[..30] : trimmed
            };
        }

        return "Card";
    }

    private static SavedPaymentMethodDto MapToDto(SavedPaymentMethod spm)
    {
        var now = DateTime.UtcNow;
        var isExpired = spm.ExpiryYear < now.Year || (spm.ExpiryYear == now.Year && spm.ExpiryMonth < now.Month);

        return new SavedPaymentMethodDto
        {
            Id = spm.Id,
            CardBrand = spm.CardBrand,
            Last4 = spm.Last4,
            MaskedCardNumber = $"•••• •••• •••• {spm.Last4}",
            CardholderName = spm.CardholderName,
            ExpiryMonth = spm.ExpiryMonth,
            ExpiryYear = spm.ExpiryYear,
            ExpiryFormatted = $"{spm.ExpiryMonth:D2}/{spm.ExpiryYear % 100:D2}",
            IsExpired = isExpired,
            IsDefault = spm.IsDefault,
            CreatedAtUtc = spm.CreatedAtUtc
        };
    }
}

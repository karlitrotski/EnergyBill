namespace EnergyBill.Api.Domain;

/// <summary>
/// A customer of the energy retailer: the person or company that receives invoices.
/// </summary>
public class Customer
{
    public const int FullNameMaxLength = 200;
    public const int EmailMaxLength = 254;
    public const int TaxCodeMaxLength = 20;

    private Customer(Guid id, string fullName, string email, string? taxCode, DateTime createdAtUtc)
    {
        Id = id;
        FullName = fullName;
        Email = email;
        TaxCode = taxCode;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    /// <summary>National tax identifier (e.g. Italian codice fiscale). Optional.</summary>
    public string? TaxCode { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static Customer Create(string fullName, string email, string? taxCode, DateTime createdAtUtc) =>
        new(Guid.CreateVersion7(),
            NormalizeName(fullName),
            NormalizeEmail(email),
            NormalizeTaxCode(taxCode),
            createdAtUtc);

    public void Update(string fullName, string email, string? taxCode)
    {
        FullName = NormalizeName(fullName);
        Email = NormalizeEmail(email);
        TaxCode = NormalizeTaxCode(taxCode);
    }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static string NormalizeName(string fullName) => fullName.Trim();

    private static string? NormalizeTaxCode(string? taxCode) =>
        string.IsNullOrWhiteSpace(taxCode) ? null : taxCode.Trim().ToUpperInvariant();
}

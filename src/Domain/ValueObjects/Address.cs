namespace Domain.ValueObjects;

public class Address(string calle, string ciudad, string provincia, string postalCode)
{
    public string Street { get; } = ValidateRequired(calle, nameof(Street));
    public string City { get; } = ValidateRequired(ciudad, nameof(City));
    public string Province { get; } = ValidateRequired(provincia, nameof(Province));
    public string PostalCode { get; } = ValidateRequired(postalCode, nameof(PostalCode));

    private static string ValidateRequired(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{fieldName} es requerido");
        }
        return value.Trim();
    }

    public override string ToString() => $"{Street}, {City}, {Province} {PostalCode}";
}
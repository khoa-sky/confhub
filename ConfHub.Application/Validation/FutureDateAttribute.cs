using System.ComponentModel.DataAnnotations;

namespace ConfHub.Application.Validation;

/// <summary>
/// Custom DataAnnotation validation attribute ensuring a DateTime property is in the future (Chapter 4.4).
/// </summary>
public sealed class FutureDateAttribute : ValidationAttribute
{
    /// <summary>Initializes a new instance of <see cref="FutureDateAttribute"/>.</summary>
    public FutureDateAttribute()
        : base("Thời hạn nộp bài phải lớn hơn thời điểm hiện tại.")
    {
    }

    /// <summary>Validates that the supplied value is a future UTC date/time.</summary>
    public override bool IsValid(object? value) =>
        value is DateTime dt && dt.ToUniversalTime() > DateTime.UtcNow;
}

namespace ConfHub.Domain.Entities;

/// <summary>
/// Represents an academic conference or track accepting scientific paper submissions.
/// </summary>
public class Conference
{
    /// <summary>Unique identifier of the conference.</summary>
    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>Short acronym of the conference (e.g., "DTHU-ICCS 2026").</summary>
    public string Acronym { get; private set; } = string.Empty;

    /// <summary>Full title of the conference.</summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>Description and call-for-papers summary.</summary>
    public string Description { get; private set; } = string.Empty;

    /// <summary>Paper submission deadline in UTC.</summary>
    public DateTime SubmissionDeadlineUtc { get; private set; }

    /// <summary>Timestamp when the conference was created in UTC.</summary>
    public DateTime CreatedAtUtc { get; private set; } = DateTime.UtcNow;

    private Conference() { }

    /// <summary>
    /// Creates a new validated <see cref="Conference"/> entity.
    /// </summary>
    public static Conference Create(
        string acronym,
        string name,
        string description,
        DateTime submissionDeadlineUtc)
    {
        if (string.IsNullOrWhiteSpace(acronym))
            throw new ArgumentException("Mã viết tắt hội nghị không được để trống.", nameof(acronym));
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên hội nghị không được để trống.", nameof(name));

        return new Conference
        {
            Id = Guid.NewGuid(),
            Acronym = acronym.Trim(),
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            SubmissionDeadlineUtc = submissionDeadlineUtc.ToUniversalTime(),
            CreatedAtUtc = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Checks whether the conference is currently open for paper submissions at the given UTC time.
    /// </summary>
    public bool IsSubmissionOpen(DateTime currentUtc) => currentUtc <= SubmissionDeadlineUtc;
}

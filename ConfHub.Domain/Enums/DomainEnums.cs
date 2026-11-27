namespace ConfHub.Domain.Enums;

/// <summary>
/// Represents the lifecycle status of a submitted conference paper.
/// </summary>
public enum PaperStatus
{
    /// <summary>Paper has been submitted by the author and awaits reviewer assignment.</summary>
    Submitted = 0,

    /// <summary>Paper has active reviewers assigned and is currently under blind review.</summary>
    UnderReview = 1,

    /// <summary>Paper has received all 2 required reviews and passed the acceptance threshold.</summary>
    Accepted = 2,

    /// <summary>Paper has received all 2 required reviews and did not pass the acceptance threshold.</summary>
    Rejected = 3
}

/// <summary>
/// Represents the status of a one-time blind review invitation sent to a reviewer.
/// </summary>
public enum InvitationStatus
{
    /// <summary>Invitation link has been generated and awaits reviewer response.</summary>
    Pending = 0,

    /// <summary>Reviewer used the one-time link to accept the review assignment.</summary>
    Accepted = 1,

    /// <summary>Reviewer used the one-time link to decline the review assignment.</summary>
    Declined = 2
}

/// <summary>
/// Represents the recommendation decision of a reviewer on a paper.
/// </summary>
public enum ReviewRecommendation
{
    /// <summary>Strong Reject (Score 1).</summary>
    StrongReject = 1,

    /// <summary>Weak Reject (Score 2).</summary>
    WeakReject = 2,

    /// <summary>Borderline (Score 3).</summary>
    Borderline = 3,

    /// <summary>Weak Accept (Score 4).</summary>
    WeakAccept = 4,

    /// <summary>Strong Accept (Score 5).</summary>
    StrongAccept = 5
}

/// <summary>
/// Notification channel types supported by the Factory pattern.
/// </summary>
public enum NotificationChannel
{
    /// <summary>Email notification channel.</summary>
    Email = 0,

    /// <summary>Console log notification channel.</summary>
    Console = 1,

    /// <summary>Slack webhook notification channel.</summary>
    Slack = 2
}

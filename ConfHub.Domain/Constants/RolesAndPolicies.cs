namespace ConfHub.Domain.Constants;

/// <summary>
/// Defines system roles for role-based and policy-based authorization.
/// </summary>
public static class Roles
{
    /// <summary>Program Chair / Conference Administrator role.</summary>
    public const string Chair = "Chair";

    /// <summary>Paper Author role.</summary>
    public const string Author = "Author";

    /// <summary>Blind Peer Reviewer role.</summary>
    public const string Reviewer = "Reviewer";
}

/// <summary>
/// Defines authorization policy names and custom claim types.
/// </summary>
public static class Policies
{
    /// <summary>Policy allowing only Program Chairs or users with chair permission.</summary>
    public const string ChairOnly = "ChairOnly";

    /// <summary>Policy allowing Program Chairs or users with invitation permission.</summary>
    public const string CanAssignReviewer = "CanAssignReviewer";

    /// <summary>Custom claim type for fine-grained permissions.</summary>
    public const string PermissionClaimType = "permission";

    /// <summary>Permission value for assigning reviewers and issuing one-time invitation links.</summary>
    public const string AssignReviewerPermission = "review.assign";
}

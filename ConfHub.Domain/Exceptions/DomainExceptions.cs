namespace ConfHub.Domain.Exceptions;

/// <summary>
/// Exception thrown when a requested domain entity or resource cannot be found (maps to HTTP 404).
/// </summary>
public sealed class NotFoundException : Exception
{
    /// <summary>Initializes a new instance of <see cref="NotFoundException"/>.</summary>
    public NotFoundException(string message) : base(message) { }
}

/// <summary>
/// Exception thrown when an operation conflicts with current resource state, such as duplicate assignment
/// or reusing a one-time invitation link (maps to HTTP 409).
/// </summary>
public sealed class ConflictException : Exception
{
    /// <summary>Initializes a new instance of <see cref="ConflictException"/>.</summary>
    public ConflictException(string message) : base(message) { }
}

/// <summary>
/// Exception thrown when a domain business rule is violated, such as conflict of interest (same affiliation)
/// or exceeding the 2-reviewer limit (maps to HTTP 400).
/// </summary>
public sealed class BusinessRuleException : Exception
{
    /// <summary>Initializes a new instance of <see cref="BusinessRuleException"/>.</summary>
    public BusinessRuleException(string message) : base(message) { }
}

/// <summary>
/// Exception thrown when the current user lacks permission to access a specific resource (IDOR protection, maps to HTTP 403).
/// </summary>
public sealed class ForbiddenAccessException : Exception
{
    /// <summary>Initializes a new instance of <see cref="ForbiddenAccessException"/>.</summary>
    public ForbiddenAccessException(string message) : base(message) { }
}

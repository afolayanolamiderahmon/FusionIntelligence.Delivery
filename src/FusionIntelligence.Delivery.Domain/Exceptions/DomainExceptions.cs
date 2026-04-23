namespace FusionIntelligence.Delivery.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}


public sealed class InvalidStatusTransitionException : DomainException
{
    public InvalidStatusTransitionException(string message) : base(message) { }
}


public sealed class InvalidAssignmentException : DomainException
{
    public InvalidAssignmentException(string message) : base(message) { }
}

/// <summary>Thrown when a required aggregate cannot be located.</summary>
public sealed class EntityNotFoundException : DomainException
{
    public EntityNotFoundException(string entityName, object key)
        : base($"{entityName} with key '{key}' was not found.") { }
}

namespace WiseHomeFinance.Domain.Exceptions
{
    // Exceção base para erros relacionados ao domínio de negócio.
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }
        public DomainException(string message, Exception innerException) : base(message, innerException) { }
    }

    // Exceção lançada quando uma entidade solicitada não é encontrada.
    public class EntityNotFoundException : DomainException
    {
        public string EntityName { get; }
        public object? EntityId { get; }

        public EntityNotFoundException(string entityName, object? id = null)
            : base($"{entityName} not found" + (id != null ? $" with ID: {id}" : string.Empty))
        {
            EntityName = entityName;
            EntityId = id;
        }
    }

    // Exceção lançada quando ocorre falha de autenticação.
    public class AuthenticationException : DomainException
    {
        public AuthenticationException(string message) : base(message) { }
    }

    // Exceção lançada quando uma regra de negócio é violada.
    public class BusinessRuleException : DomainException
    {
        public string RuleName { get; }

        public BusinessRuleException(string ruleName, string message) : base(message)
        {
            RuleName = ruleName;
        }
    }

    // Exceção lançada quando uma validação falha.
    public class ValidationException : DomainException
    {
        public IDictionary<string, string[]> Errors { get; }

        public ValidationException(string message) : base(message)
        {
            Errors = new Dictionary<string, string[]>();
        }

        public ValidationException(IDictionary<string, string[]> errors)
            : base("One or more validation errors occurred.")
        {
            Errors = errors;
        }
    }
}

namespace Vales.Domain.Exceptions;

public class EntityNotFoundException : DomainException
{
    public string EntityName { get; }
    public object Key { get; }

    public EntityNotFoundException(string entityName, object key)
        : base($"{entityName} com identificador '{key}' não foi encontrado(a).")
    {
        EntityName = entityName;
        Key = key;
    }
}

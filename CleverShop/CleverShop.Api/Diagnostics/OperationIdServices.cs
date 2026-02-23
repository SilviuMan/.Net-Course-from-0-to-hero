namespace CleverShop.Api.Diagnostics
{
    public interface IOperationId
    {
        string Id { get; }
    }

    public interface ITransientOperation : IOperationId { }
    public interface IScopedOperation : IOperationId { }
    public interface ISingletonOperation : IOperationId { }

    public sealed class OperationIdService :
       ITransientOperation,
       IScopedOperation,
       ISingletonOperation
    {
        // New ID when object is created
        public string Id { get; } = Guid.NewGuid().ToString("N")[..8];
    }

}

using CleverShop.Api.Diagnostics;

namespace CleverShop.Api.Services
{
    public sealed class LifetimeProbeService
    {
        public LifetimeProbeService(
            ITransientOperation transient,
            IScopedOperation scoped,
            ISingletonOperation singleton)
        {
            TransientId = transient.Id;
            ScopedId = scoped.Id;
            SingletonId = singleton.Id;
        }

        public string TransientId { get; }
        public string ScopedId { get; }
        public string SingletonId { get; }
    }

}

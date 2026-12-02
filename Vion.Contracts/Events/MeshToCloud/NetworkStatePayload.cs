using System.Collections.Generic;

namespace Vion.Contracts.Events.MeshToCloud
{
    /// <summary>
    ///     This gateway's network state.
    /// </summary>
    /// <param name="Addresses">
    ///     The gateway's own host names or IP literals, in order of preference, any address family; empty when there are
    ///     none.
    /// </param>
    /// <param name="BrokerMtlsPort">The port of the mTLS listener of this gateway's local broker.</param>
    [Schema("NetworkStatePayload")]
    public record NetworkStatePayload(List<string> Addresses, int BrokerMtlsPort) : IMessage;
}

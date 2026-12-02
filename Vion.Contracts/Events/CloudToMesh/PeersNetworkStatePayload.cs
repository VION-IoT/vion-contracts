using System;
using System.Collections.Generic;

namespace Vion.Contracts.Events.CloudToMesh
{
    /// <summary>
    ///     This gateway's peers and where each one can be reached. Every message carries the whole list.
    /// </summary>
    [Schema("PeersNetworkStatePayload")]
    public record PeersNetworkStatePayload(List<PeerNetworkState> Peers) : IMessage;

    /// <summary>
    ///     A peer gateway with its identity and its network state.
    /// </summary>
    /// <param name="GatewayId">The peer gateway's id.</param>
    /// <param name="InstallationTopic">The peer gateway's installation topic.</param>
    /// <param name="Addresses">
    ///     The peer gateway's own host names or IP literals, in order of preference, any address family; empty when there
    ///     are none.
    /// </param>
    /// <param name="BrokerMtlsPort">The port of the mTLS listener of the peer gateway's local broker.</param>
    public readonly record struct PeerNetworkState(Guid GatewayId, string InstallationTopic, List<string> Addresses, int BrokerMtlsPort);
}

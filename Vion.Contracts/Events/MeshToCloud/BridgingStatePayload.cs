using System;
using System.Collections.Generic;

namespace Vion.Contracts.Events.MeshToCloud
{
    /// <summary>
    ///     The connection state of this gateway's bridges. Every message carries the whole list: one entry per bridge this
    ///     gateway should have; empty when the gateway needs no bridge.
    /// </summary>
    [Schema("BridgingStatePayload")]
    public record BridgingStatePayload(List<BridgeState> Bridges) : IMessage;

    /// <summary>
    ///     One bridge and its connection status.
    /// </summary>
    /// <param name="GatewayId">The gateway the bridge leads to.</param>
    /// <param name="Status">The bridge's connection status.</param>
    public readonly record struct BridgeState(Guid GatewayId, BridgeConnectionStatus Status);

    public enum BridgeConnectionStatus
    {
        /// <summary>No state has been received for the bridge. First on purpose, so a missing status reads as this.</summary>
        Unknown,

        Disconnected,

        Connected,
    }
}

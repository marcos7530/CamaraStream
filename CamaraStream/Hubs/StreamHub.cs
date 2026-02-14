using Microsoft.AspNetCore.SignalR;

namespace CamaraStream.Hubs;

public class StreamHub : Hub
{
    /// <summary>
    /// El broadcaster notifica que está disponible para transmitir.
    /// </summary>
    public async Task BroadcasterReady()
    {
        await Clients.Others.SendAsync("BroadcasterReady");
    }

    /// <summary>
    /// Un viewer quiere conectarse al stream.
    /// </summary>
    public async Task ViewerReady()
    {
        await Clients.Others.SendAsync("ViewerReady", Context.ConnectionId);
    }

    /// <summary>
    /// Reenviar oferta WebRTC del broadcaster al viewer.
    /// </summary>
    public async Task SendOffer(string viewerConnectionId, string offer)
    {
        await Clients.Client(viewerConnectionId).SendAsync("ReceiveOffer", Context.ConnectionId, offer);
    }

    /// <summary>
    /// Reenviar respuesta WebRTC del viewer al broadcaster.
    /// </summary>
    public async Task SendAnswer(string broadcasterConnectionId, string answer)
    {
        await Clients.Client(broadcasterConnectionId).SendAsync("ReceiveAnswer", Context.ConnectionId, answer);
    }

    /// <summary>
    /// Reenviar candidatos ICE entre peers.
    /// </summary>
    public async Task SendIceCandidate(string targetConnectionId, string candidate)
    {
        await Clients.Client(targetConnectionId).SendAsync("ReceiveIceCandidate", Context.ConnectionId, candidate);
    }
}

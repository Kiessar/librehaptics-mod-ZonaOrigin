#if VARIANT_LHNATIVE
using System;
using LibreHaptics.Sdk;

namespace EventForge
{
    /// <summary>
    /// LH Native sender: 64-byte LH_EventPacket over the local LibreHaptics ABI
    /// (UDP 127.0.0.1:19800, 128 KB SHM ring on Windows when the Player exposes it).
    /// Packets are sent synchronously from the game's main thread - no queue, no background
    /// thread, no per-packet allocation (upstream docs ch. 08 B / 09).
    /// </summary>
    internal sealed class NativeSink
    {
        readonly LhClient _client;
        readonly bool _testOnConnect;
        readonly string _endpoint;
        bool _tested, _reachable, _loggedFailure;
        long _lastFailMs = -30000;

        public NativeSink(string host, int port, bool useShm, bool testOnConnect)
        {
            _client = new LhClient(host, port, enableWindowsShm: useShm);
            _testOnConnect = testOnConnect;
            _endpoint = "udp://" + host + ":" + port + (useShm ? "+shm" : "");
        }

        public string Endpoint => _endpoint;

        public void Start()
        {
            if (_testOnConnect && !_tested)
            {
                _tested = true;
                RT.SendTestPattern();
            }
        }

        /// <summary>Tells the engine which game owns the current asset packs (packs /&lt;gameId&gt;
        /// overrides, GAME: badge). Called once at startup; max 24 UTF-8 bytes over UDP.</summary>
        public void SendActiveGame(string gameId)
        {
            if (string.IsNullOrEmpty(gameId)) return;
            bool ok;
            try { ok = _client.SendSetActiveGame(gameId); }
            catch (Exception ex)
            {
                ThrottledFailure(ex);
                return;
            }
            if (ok) RT.Log.LogInfo($"[{RT.VariantName}] active game -> {gameId}");
            else ThrottledFailure(null);
        }

        public void Send(LhEventPacket packet)
        {
            bool ok;
            try { ok = _client.Send(packet); }
            catch (Exception ex) { ThrottledFailure(ex); return; }
            if (ok)
            {
                if (!_reachable)
                {
                    _reachable = true;
                    _loggedFailure = false;
                    RT.Log.LogInfo($"[{RT.VariantName}] transport sending to {_endpoint} (packets sent: {_client.PacketsSent})");
                }
                return;
            }
            ThrottledFailure(null);
        }

        public bool SendBatch(LhEventPacket[] packets, int count)
        {
            try { return _client.SendBatch(packets, count); }
            catch (Exception ex) { ThrottledFailure(ex); return false; }
        }

        void ThrottledFailure(Exception ex)
        {
            long now = RT.NowMs;
            if (_loggedFailure && now - _lastFailMs < 30000) return;
            _loggedFailure = true;
            _lastFailMs = now;
            RT.Log.LogWarning($"[{RT.VariantName}] packet not sent ({_endpoint}), errors={_client.SendErrors}"
                + (ex != null ? ": " + ex.GetType().Name + ": " + ex.Message : ""));
        }

        public void Dispose()
        {
            try { _client.Dispose(); } catch { }
        }
    }
}
#endif

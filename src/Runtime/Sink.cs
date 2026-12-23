#if !VARIANT_LHNATIVE
using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EventForge
{
    /// <summary>
    /// Effect sender. Opens a short-lived WebSocket connection per effect and closes it
    /// after the frame is written (what the TrueGear Player and the LibreHaptics phone
    /// relay reliably accept; a kept-open connection was silently dropped after frame 1).
    /// </summary>
    internal sealed class Sink
    {
        readonly Uri _uri;
        readonly bool _testOnConnect;
        readonly ConcurrentQueue<string> _queue = new ConcurrentQueue<string>();
        readonly CancellationTokenSource _cts = new CancellationTokenSource();
        bool _tested;
        bool _firstFrameSent;
        bool _loggedFirstFailure;

        public Sink(Uri uri, bool testOnConnect)
        {
            _uri = uri;
            _testOnConnect = testOnConnect;
        }

        public Uri Uri => _uri;
        public bool Connected => _firstFrameSent;

        public void Start() => _ = Loop();

        public void Enqueue(string message)
        {
            while (_queue.Count > 32 && _queue.TryDequeue(out _)) { }
            _queue.Enqueue(message);
        }

        async Task Loop()
        {
            if (_testOnConnect && !_tested)
            {
                _tested = true;
                RT.SendTestPattern();
            }

            while (!_cts.IsCancellationRequested)
            {
                if (!_queue.TryDequeue(out string msg))
                {
                    try { await Task.Delay(3, _cts.Token).ConfigureAwait(false); } catch { }
                    continue;
                }

                try
                {
                    using (var ws = new ClientWebSocket())
                    {
                        await ws.ConnectAsync(_uri, _cts.Token).ConfigureAwait(false);
                        _loggedFirstFailure = false;

                        var bytes = Encoding.UTF8.GetBytes(msg);
                        await ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, _cts.Token)
                            .ConfigureAwait(false);

                        if (!_firstFrameSent)
                        {
                            _firstFrameSent = true;
                            RT.Log.LogInfo($"[{RT.VariantName}] transport reachable: {_uri}");
                        }

                        using (var closeCts = new CancellationTokenSource(400))
                        {
                            try { await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "done", closeCts.Token).ConfigureAwait(false); }
                            catch { }
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (!_loggedFirstFailure)
                    {
                        _loggedFirstFailure = true;
                        RT.Log.LogWarning($"[{RT.VariantName}] transport send failed ({_uri}): {ex.GetType().Name}: {ex.Message}");
                    }
                    try { await Task.Delay(1200, _cts.Token).ConfigureAwait(false); } catch { }
                }
            }
        }
    }
}
#endif

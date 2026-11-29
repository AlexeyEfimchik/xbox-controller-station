using System.Diagnostics;
using System.Runtime.InteropServices;

namespace XboxControllerStation.Core.Controllers;

public sealed partial class ControllerPoller(ControllerService service) : IDisposable
{
    private static readonly TimeSpan Interval = TimeSpan.FromMilliseconds(8);

    private Thread? _thread;
    private volatile bool _running;

    public void Start()
    {
        if (_running)
        {
            return;
        }

        _running = true;
        _thread = new Thread(Run) { IsBackground = true, Name = "Controller poller" };
        _thread.Start();
    }

    public void Stop()
    {
        _running = false;
        _thread?.Join();
        _thread = null;
    }

    public void Dispose() => Stop();

    private void Run()
    {
        // Default timer resolution is ~15.6 ms; 1 ms is needed to keep the 8 ms schedule (ADR-002).
        TimeBeginPeriod(1);
        try
        {
            var clock = Stopwatch.StartNew();
            var nextTick = TimeSpan.Zero;
            while (_running)
            {
                try
                {
                    service.Poll();
                }
                catch (Exception e)
                {
                    Trace.TraceError($"Controller poll failed: {e}");
                }

                nextTick += Interval;
                var delay = nextTick - clock.Elapsed;
                if (delay > TimeSpan.Zero)
                {
                    Thread.Sleep(delay);
                }
                else
                {
                    nextTick = clock.Elapsed;
                }
            }
        }
        finally
        {
            TimeEndPeriod(1);
        }
    }

    [LibraryImport("winmm.dll", EntryPoint = "timeBeginPeriod")]
    private static partial uint TimeBeginPeriod(uint period);

    [LibraryImport("winmm.dll", EntryPoint = "timeEndPeriod")]
    private static partial uint TimeEndPeriod(uint period);
}

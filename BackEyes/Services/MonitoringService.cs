using BackEyes.Models;

namespace BackEyes.Services
{
    public class MonitoringService
    {
        public Action? WorkingEvent { get; set; }
        
        private System.Timers.Timer? timer;
        private int excahnged;
        private bool started;

        private readonly AlertRunner alertRunner;

        public MonitoringService(AlertRunner alertRunner)
        {
            this.alertRunner = alertRunner;
        }

        public void Start(Alert alert)
        {
            timer = new System.Timers.Timer(250);
            timer.AutoReset = true;

            timer.Elapsed += async (s, e) =>
            {
                if (Interlocked.Exchange(ref  excahnged, 1) == 1)
                {
                    return;
                }

                try
                {
                    var currentTime = new TimeSpan(DateTime.Now.Hour, DateTime.Now.Minute, 0);

                    if (!started && currentTime == alert.StartTime)
                    {
                        await alertRunner!.SetupAsync(alert);
                        started = true;

                        timer.Stop();
                        timer.Interval = TimeSpan.FromMinutes(alert.Interval).TotalMilliseconds;
                        timer.Start();

                        return;
                    }

                    if (started)
                    {
                        await alert.BeepAsync();

                        var nextTime = currentTime.Add(TimeSpan.FromMinutes(alert.Interval));

                        if (nextTime > alert.EndTime)
                        {
                            Stop(alert);
                        }
                    }
                }
                finally
                {
                    Interlocked.Exchange(ref excahnged, 0);
                }
            };

            timer.Enabled = true;
        }

        public void Stop(Alert alert)
        {
            timer!.Stop();
            alertRunner!.Terminate(alert);
            Interlocked.Exchange(ref excahnged, 0); 
            WorkingEvent!.Invoke();
            started = false;
        }
    }
}
namespace BackEyes.Models
{
    public class Alert
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int Interval { get; set; }
        public string? LogFile { get; set; }
        public string? Address { get; set; }
        public bool RunOnStart { get; set; }
        public Mail? Mail { get; set; }

        public bool HasExpired => DateTime.Now.TimeOfDay >= StartTime;

        public Alert()
        {
            Address = "https://rentry.co";
        }

        public override string ToString()
        {
            var startTime = StartTime.ToString(@"hh\:mm");
            var endTime = EndTime.ToString(@"hh\:mm");

            return $"Title: {Title}; Time: {startTime}-{endTime}; Repeat every: {Interval} minutes";
        }

        public bool HasValidInput()
        {
            return !string.IsNullOrWhiteSpace(Title)
                && !string.IsNullOrWhiteSpace(Description)
                && !string.IsNullOrWhiteSpace(LogFile)
                && (EndTime - StartTime).TotalMinutes >= Interval;
        }

        public async Task BeepAsync()
        {
            const int max = 5;
            const int frequency = 800;
            const int duration = 1000;

            for(var i = 0; i < max; i++)
            {
                await Task.Delay(duration);
                Console.Beep(frequency,duration);
            }
        }
    }
}
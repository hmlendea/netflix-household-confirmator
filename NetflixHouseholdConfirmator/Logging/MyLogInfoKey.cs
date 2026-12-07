using NuciLog.Core;

namespace NetflixHouseholdConfirmator.Logging
{
    public sealed class MyLogInfoKey : LogInfoKey
    {
        private MyLogInfoKey(string name)
            : base(name)
        {
        }

        private MyLogInfoKey(string name, bool isSensitive)
            : base(name, isSensitive)
        {
        }

        public static LogInfoKey MaximumAge => new MyLogInfoKey(nameof(MaximumAge));

        public static LogInfoKey Password => new MyLogInfoKey(nameof(Password), true);

        public static LogInfoKey Port => new MyLogInfoKey(nameof(Port));

        public static LogInfoKey Server => new MyLogInfoKey(nameof(Server));

        public static LogInfoKey Username => new MyLogInfoKey(nameof(Username));
    }
}
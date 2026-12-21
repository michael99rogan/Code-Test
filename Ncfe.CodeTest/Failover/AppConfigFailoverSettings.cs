using System;
using System.Collections.Specialized;
using System.Globalization;
using Ncfe.CodeTest.Abstractions;

namespace Ncfe.CodeTest.Failover
{
    /// <summary>
    /// Reads failover settings from appSettings. The NameValueCollection is injected (rather than
    /// calling ConfigurationManager.AppSettings directly) so parsing can be unit tested.
    ///
    /// Keys:
    ///   IsFailoverModeEnabled           "true"/"false"  (default false - same as original when key is missing)
    ///   FailoverFailedRequestThreshold  integer         (default 100 - the original hard-coded value)
    ///   FailoverWindowMinutes           integer         (default 10  - the original hard-coded value)
    /// </summary>
    public class AppConfigFailoverSettings : IFailoverSettings
    {
        public const string EnabledKey = "IsFailoverModeEnabled";
        public const string ThresholdKey = "FailoverFailedRequestThreshold";
        public const string WindowMinutesKey = "FailoverWindowMinutes";

        public const int DefaultThreshold = 100;
        public const int DefaultWindowMinutes = 10;

        private readonly NameValueCollection _appSettings;

        public AppConfigFailoverSettings(NameValueCollection appSettings)
        {
            _appSettings = appSettings ?? throw new ArgumentNullException(nameof(appSettings));
        }

        public bool IsFailoverModeEnabled
        {
            get
            {
                // bool.TryParse is case-insensitive, so "true", "True" and "TRUE" all work.
                // Missing or unparseable values safely fall back to false (failover off).
                bool enabled;
                return bool.TryParse(_appSettings[EnabledKey], out enabled) && enabled;
            }
        }

        public int FailedRequestThreshold
        {
            get { return ReadPositiveInt(ThresholdKey, DefaultThreshold); }
        }

        public TimeSpan FailureWindow
        {
            get { return TimeSpan.FromMinutes(ReadPositiveInt(WindowMinutesKey, DefaultWindowMinutes)); }
        }

        // Returns the configured value if it is a valid positive integer, otherwise the default.
        private int ReadPositiveInt(string key, int defaultValue)
        {
            int value;
            var parsed = int.TryParse(_appSettings[key], NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
            return parsed && value > 0 ? value : defaultValue;
        }
    }
}

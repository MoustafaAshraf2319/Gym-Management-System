using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymDataAccessLayer
{
    public class clsEventLog
    {
        private static string sourceName = "GYM";

        public static void LogException(Exception ex)
        {
            try
            {
                if (!EventLog.SourceExists(sourceName))
                {
                    EventLog.CreateEventSource(sourceName, "Application");
                }

                string ErrorMessage =
                   $"Exception Message: {ex.Message}\n" +
                   $"Stack Trace: {ex.StackTrace}\n" +
                   $"Target Site: {ex.TargetSite}";

                EventLog.WriteEntry(sourceName, ErrorMessage, EventLogEntryType.Error);
            }
            catch
            {
            }
        }
    }
}

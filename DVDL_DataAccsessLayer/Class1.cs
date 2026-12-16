using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVDL_DataAccsessLayer
{
    public class GlobalEventLog
    {

        private static string SourceName = "DVDL App";
        public GlobalEventLog() { }

        public static void SetErrorEventLog(string LogInfo) {

            if (!EventLog.SourceExists(SourceName))
            {
                EventLog.CreateEventSource(SourceName, "Application");
               
            }

            EventLog.WriteEntry(SourceName,LogInfo,EventLogEntryType.Error);

        }
       

     
    }
}

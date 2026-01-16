using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemLog
{
    public abstract class HQSLogAlertProvider
    {
        /// <summary>
        /// Insert an alert into the NMS Alert subsystem
        /// </summary>
        /// <param name="severity">Severity of the alert</param>
        /// <param name="alertId">ID of the alert</param>
        /// <param name="description">Short description of the alert</param>
        /// <param name="details">Additional details of the alert</param>
        protected abstract internal void InsertAlert(NMAlertSeverity severity, int alertId, string description, string details);
        /// <summary>
        /// Allow the implementor to decide if the alert should be written to the Windows Event Log.  The implementor
        /// can perform some sort of spam detection if desired.
        /// </summary>
        /// <param name="severity"></param>
        /// <param name="eventId"></param>
        /// <param name="description"></param>
        /// <param name="details"></param>
        /// <returns>true, if the alert should be written to the log.</returns>
        protected abstract internal bool ShouldWriteToEventLog(NMAlertSeverity severity, int eventId, string description, string details);
    }
}

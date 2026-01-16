using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalQueueSystemLog
{
    public enum NMAlertSeverity : byte
    {
        /// <summary>
        /// The Alert severity is undefined
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// Defines the Information category of alerts
        /// </summary>
        Information = 10,

        /// <summary>
        /// Defines the Warning category of alerts
        /// </summary>
        Warning = 20,

        /// <summary>
        /// Informational
        /// </summary>
        Error = 30,

        /// <summary>
        /// Informational
        /// </summary>
        Critical = 40,
    }
}

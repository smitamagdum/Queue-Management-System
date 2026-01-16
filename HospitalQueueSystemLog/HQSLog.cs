using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HospitalQueueSystemLog
{
    public class HQSLog : IDisposable
    {
        #region Constants
        private const string LogFileTraceSourceName = "MMxml";
        private const string EventLogTraceSourceName = "MMevent";
        #endregion

        #region Data

        private TraceSource m_traceLog;
        private TraceSource m_windowsEventLog;
        private HQSLogAlertProvider m_alertProvider;

        private static HQSLog Instance { get; set; }

        private static string m_eventLogSourceName = "";
        private static string m_eventLogLogName = "";
        private static string m_logFolder = "";

        #endregion

        #region Constructors

        private HQSLog()
        {
            m_alertProvider = new NullAlertProvider();
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            m_traceLog.Flush();
            m_traceLog.Close();

            m_windowsEventLog.Flush();
            m_windowsEventLog.Close();
        }
        #endregion


        #region Methods

        public static void Close()
        {
            if (Instance != null)
            {
                Instance.Dispose();
                Instance = null;
            }
        }

        public static void Create(string sApplicationName)
        {
            string sFolder = ConfigurationManager.AppSettings["HQSLogFolder"];
            string sMaxFileSize = ConfigurationManager.AppSettings["HQSLogMaxFileSizeBytes"];
            string sMaxNumberFiles = ConfigurationManager.AppSettings["HQSLogMaxFiles"];

            if (String.IsNullOrEmpty(sFolder))
            {
                sFolder = Path.Combine(System.Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "NM\\Logs\\" + sApplicationName);
            }

            if (String.IsNullOrEmpty(sMaxFileSize))
            {
                sMaxFileSize = "30000000";
            }

            if (String.IsNullOrEmpty(sMaxNumberFiles))
            {
                sMaxNumberFiles = "100";
            }

            Create(sApplicationName, sFolder, Convert.ToInt32(sMaxFileSize), Convert.ToInt32(sMaxNumberFiles), true);
        }

        public static void Create(string sApplicationName, bool purgeOldTraceFiles)
        {
            string sFolder = ConfigurationManager.AppSettings["HQSLogFolder"];
            string sMaxFileSize = ConfigurationManager.AppSettings["HQSLogMaxFileSizeBytes"];
            string sMaxNumberFiles = ConfigurationManager.AppSettings["HQSLogMaxFiles"];

            if (String.IsNullOrEmpty(sFolder))
            {
                sFolder = Path.Combine(System.Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "NM\\Logs\\" + sApplicationName);
            }

            if (String.IsNullOrEmpty(sMaxFileSize))
            {
                sMaxFileSize = "30000000";
            }

            if (String.IsNullOrEmpty(sMaxNumberFiles))
            {
                sMaxNumberFiles = "100";
            }

            Create(sApplicationName, sFolder, Convert.ToInt32(sMaxFileSize), Convert.ToInt32(sMaxNumberFiles), purgeOldTraceFiles);
        }

        public static void Create(string sApplicationName, string sFolder)
        {
            string sMaxFileSize = ConfigurationManager.AppSettings["HQSLogMaxFileSizeBytes"];
            string sMaxNumberFiles = ConfigurationManager.AppSettings["HQSLogMaxFiles"];

            if (String.IsNullOrEmpty(sMaxFileSize))
            {
                sMaxFileSize = "30000000";
            }

            if (String.IsNullOrEmpty(sMaxNumberFiles))
            {
                sMaxNumberFiles = "100";
            }

            Create(sApplicationName, sFolder, Convert.ToInt32(sMaxFileSize), Convert.ToInt32(sMaxNumberFiles), true);
        }

        /// <summary>
        /// Create a static HQSLog object for use throughout the application.
        /// </summary>
        /// <param name="sApplicationName">The application name, which is only used for creating the message sink.</param>
        /// <param name="sLogFolder">The folder to store the log files</param>
        /// <param name="MaxFiles">The maximun number of logs to keep in the folder</param>
        /// <param name="MaxTraceFileSize">The maximum size, in bytes, of the log file.</param>
        /// <param name="purgeOldTraceFiles">True, to purge old files.</param>
        public static void Create(string sApplicationName, string sLogFolder, int MaxTraceFileSize, int MaxFiles, bool purgeOldTraceFiles)
        {
            //-- Can only create once
            if (Instance != null)
                return;

            Instance = new HQSLog();

            try
            {
                m_eventLogSourceName = sApplicationName;
                m_eventLogLogName = sApplicationName;
                m_logFolder = sLogFolder;

                System.Diagnostics.EventLog.CreateEventSource(sApplicationName, sApplicationName);
                // above code will throw an exception if it already exists
                // so we only get here when it is created

                EventLog eventLog = new EventLog(sApplicationName, ".", sApplicationName);
                if (null != eventLog)
                {
                    eventLog.ModifyOverflowPolicy(OverflowAction.OverwriteAsNeeded, 0);
                }
            }
            catch (Exception)
            {
            }

            if (String.IsNullOrEmpty(sLogFolder))
            {
                sLogFolder = Path.Combine(System.Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "NM\\Logs\\" + sApplicationName);
            }

            Directory.CreateDirectory(sLogFolder);

            string sBaseLogname;

            if (String.IsNullOrEmpty(sLogFolder))
                sBaseLogname = sApplicationName + ".svclog";
            else sBaseLogname = Path.Combine(sLogFolder, sApplicationName + ".svclog");

            // Create rolling xml listener.
            RollingXmlWriterTraceListener l = new RollingXmlWriterTraceListener(sBaseLogname, purgeOldTraceFiles);
            l.MaxTraceFileSize = MaxTraceFileSize;
            l.MaxNumberTraceFiles = MaxFiles;
            l.Filter = new VerboseFilter();

            Trace.Listeners.Add(l);

            // Create event log listener.
            EventLogTraceListener e = new EventLogTraceListener(sApplicationName);
            e.Filter = new EventIdFilter();

            // Add xml file source.
            TraceSource ts = new TraceSource(LogFileTraceSourceName, SourceLevels.All);
            // Add the XML listener to this source.
            ts.Listeners.Add(l);

            // Add event log source.
            TraceSource ev = new TraceSource(EventLogTraceSourceName, SourceLevels.Information | SourceLevels.Warning | SourceLevels.Error | SourceLevels.Critical);
            // Add the event log listener to the source.
            ev.Listeners.Add(e);

            Instance.m_traceLog = ts;
            Instance.m_windowsEventLog = ev;
        }

        static public bool Verbose
        {
            get;
            set;
        }

        public static void StartNewTraceFile()
        {
            //-- Ignore if the log hasnt been created yet
            if (Instance == null)
                return;

            RollingXmlWriterTraceListener l = Instance.m_traceLog.Listeners.OfType<RollingXmlWriterTraceListener>().First();
            l.ForceStartNewTraceFile();
        }
        #endregion

        #region Properties

        /// <summary>
        /// The location of the logs files on disk.
        /// </summary>
        public static string LogFolderPath
        {
            get { return m_logFolder; }
        }

        /// <summary>
        /// The file name of the trace file currently being written to.
        /// </summary>
        public static string CurrentTraceFile
        {
            get
            {
                //-- Ignore if the log hasnt been created yet
                if (Instance == null)
                    return "";

                RollingXmlWriterTraceListener l = Instance.m_traceLog.Listeners.OfType<RollingXmlWriterTraceListener>().First();
                return l.CurrentTraceFileName;
            }
        }

        /// <summary>
        /// The name of this log, usually the application name.
        /// </summary>
        public static string Name { get { return m_eventLogSourceName; } }

        /// <summary>
        /// Returns the last time(UTC) that a trace file was created/rolled
        /// </summary>
        public static DateTime LastFileGeneratedTime
        {
            get
            {
                if (Instance == null)
                    return DateTime.MinValue;

                RollingXmlWriterTraceListener l = Instance.m_traceLog.Listeners.OfType<RollingXmlWriterTraceListener>().FirstOrDefault();
                if (l == null)
                    return DateTime.MinValue;

                return l.LastFileCreatedTime;
            }
        }

        public static bool EchoToConsole
        {
            get
            {
                return Instance.m_traceLog.Listeners.OfType<ColoredConsoleTraceListener>().Any();
            }

            set
            {
                //-- Add the listenter on true
                if (value && !EchoToConsole)
                {
                    Instance.m_traceLog.Listeners.Add(new ColoredConsoleTraceListener());
                    return;
                }

                //-- Remove the listener on false
                if (!value)
                {
                    var ctl = Instance.m_traceLog.Listeners.OfType<ColoredConsoleTraceListener>().SingleOrDefault();
                    if (ctl != null)
                        Instance.m_traceLog.Listeners.Remove(ctl);
                }
            }
        }

        /// <summary>
        /// Allow an external service set the AlertProvider. If can only be set once.
        /// </summary>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public static HQSLogAlertProvider NMAlertProvider
        {
            set
            {
                if (Instance == null)
                    throw new InvalidOperationException("HQSLog not intialized");

                if (Instance.m_alertProvider.GetType() != typeof(NullAlertProvider))
                    throw new InvalidOperationException("AlertProvider already supplied");
                Instance.m_alertProvider = value;
            }
        }
        #endregion

        #region Direct logging calls.

        public static void LogException(Exception ex, string operationUrl)
        {
            //-- Ignore if the log hasnt been created yet
            if (Instance == null)
                return;

            string s = string.Format("EXCEPTION {0}", ex.Message);
            Exception inner = ex.InnerException;
            while (inner != null)
            {
                s += " -> Inner: " + inner.Message;
                inner = inner.InnerException;
            }

            //-- Write to the log file
            LogError(s);
        }

        public static void LogException(Exception ex)
        {
            //-- Ignore if the log hasnt been created yet
            if (Instance == null)
                return;

            string s = string.Format("EXCEPTION {0}", ex.Message);
            Exception inner = ex.InnerException;
            while (inner != null)
            {
                s += " -> Inner: " + inner.Message;
                inner = inner.InnerException;
            }

            //-- Write to the log file
            LogError(s);
        }

        public static void LogException(string msg)
        {
            //-- Ignore if the log hasnt been created yet
            if (Instance == null)
                return;

            // Get this to the event log.
            LogError("EXCEPTION {0}", msg);
        }

        /// <summary>
        /// Informational log message.
        /// </summary>
        /// <param name="str">The string to log to the log.  The string is written at the informational level.</param>
        public static void LogString(string str)
        {
            //-- If the Log hasnt been created yet, ignore the call
            if (Instance == null)
                return;

            if (str == null)
                return;

            str = str.Trim();
            if (str.Length == 0)
                return;

            LogInformation(str);
        }

        /// <summary>
        /// Informational log message.
        /// </summary>
        /// <param name="fmt">The format string.</param>
        /// <param name="list">The list of objects that fill in the place holders of the format string</param>
        public static void LogVerbose(string fmt, params object[] list)
        {
            LogTraceEvent(TraceEventType.Verbose, 0, fmt, list);
        }

        /// <summary>
        /// Informational log message.
        /// </summary>
        /// <param name="fmt">The format string.</param>
        /// <param name="list">The list of objects that fill in the place holders of the format string</param>
        public static void LogInformation(string fmt, params object[] list)
        {
            LogTraceEvent(TraceEventType.Information, 0, fmt, list);
        }

        /// <summary>
        /// Warning log message.
        /// </summary>
        /// <param name="fmt">The format string.</param>
        /// <param name="list">The list of objects that fill in the place holders of the format string</param>
        public static void LogWarning(string fmt, params object[] list)
        {
            LogTraceEvent(TraceEventType.Warning, 0, fmt, list);
        }

        /// <summary>
        /// Informational log message.
        /// </summary>
        /// <param name="fmt">The format string.</param>
        /// <param name="list">The list of objects that fill in the place holders of the format string</param>
        public static void LogError(string fmt, params object[] list)
        {
            LogTraceEvent(TraceEventType.Error, 0, fmt, list);
        }

        /// <summary>
        /// Writes an event to the Event Log
        /// </summary>
        /// <param name="severity">The severity. Supported values are Info, Warning, Error, and Critical</param>
        /// <param name="id">The Event Id.  Must be greater that zero.</param>
        /// <param name="fmt">The format string.</param>
        /// <param name="list">The list of objects that fill in the place holders of the format string</param>
        [Obsolete("use either LogEventToNMAlert or LogEventToWindowsEventLog instead")]
        public static void LogEvent(TraceEventType severity, int id, string fmt, params object[] list)
        {
            return;
        }

        internal static void LogTraceEvent(TraceEventType t, int id, string fmt, params object[] list)
        {
            //-- If the Log hasnt been created yet, ignore the call
            if (Instance == null)
                return;
            try
            {
                Instance.m_traceLog.TraceEvent(t, id, fmt, list);
            }
            catch (FormatException ex)
            {
                string errMsg = "Tried to log a message, but a FormatException occured: " + ex.Message + " fmt: " + fmt;
                //-- USE THE STRING VERSION OF TRACEEVT!
                Instance.m_traceLog.TraceEvent(t, id, errMsg);
            }
            catch (Exception)
            {
            }
        }

        internal static void LogTraceEvent(TraceEventType t, int id, string msg)
        {
            //-- If the Log hasnt been created yet, ignore the call
            if (Instance == null)
                return;
            try
            {
                Instance.m_traceLog.TraceEvent(t, id, msg);
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// Log a data block.
        /// </summary>
        /// <param name="t">The trace event type</param>
        /// <param name="id">The event ID</param>
        /// <param name="list">An object array containing the trace data</param>
        public static void LogData(TraceEventType t, int id, params object[] list)
        {
            //-- If the Log hasnt been created yet, ignore the call
            if (Instance == null)
                return;
            try
            {
                Instance.m_traceLog.TraceData(t, id, list);
            }
            catch (Exception)
            {
            }
        }

        /// <summary>
        /// Log a transfer.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="message"></param>
        /// <param name="relatedId"></param>
        internal static void LogTransfer(int id, string message, Guid relatedId)
        {
            //-- If the Log hasnt been created yet, ignore the call
            if (Instance == null)
                return;
            try
            {
                Instance.m_traceLog.TraceTransfer(id, message, relatedId);
            }
            catch (Exception)
            {
            }
        }
        #endregion

        #region Event and Alerting Calls
        /// <summary>
        /// Send an alert to the NM Alert subsystem.  All calls to this method will also go into log file.
        /// </summary>
        /// <remarks>
        /// The alert Id MUST be a documented event id, or the wrath of Product Managment will befall you :)
        /// Refer to this page: https://wiki.nuancehce.com/display/NM/NM+Windows+Event+Logging
        /// which outlines alerting in general, and provides subpages for defining specific alert Ids and expected severity.
        /// </remarks>
        /// <param name="severity">The severity (see remarks)</param>
        /// <param name="alertId">Id of the alert (see remarks)</param>
        /// <param name="description">Brief description of the alert (cannot be null or empty)</param>
        /// <param name="details">Additional details of the alert (optional)</param>
        public static void LogNMAlert(NMAlertSeverity severity, int alertId, string description, string details = null)
        {
            if (Instance == null)
                return;

            TraceEventType traceLevel;
            switch (severity)
            {
                case NMAlertSeverity.Critical:
                    traceLevel = TraceEventType.Critical; break;
                case NMAlertSeverity.Error:
                    traceLevel = TraceEventType.Error; break;
                case NMAlertSeverity.Warning:
                    traceLevel = TraceEventType.Warning; break;
                case NMAlertSeverity.Information:
                    traceLevel = TraceEventType.Information; break;
                default:
                    LogError("Unsupported severity [{0}]: AlertId: [{1}] Description: [{2}] Details: [3}]",
                        severity, alertId, description, details ?? string.Empty);
                    return;
            }

            //-- Send to logfile
            LogTraceEvent(traceLevel, 0, "NMAlert: Severity [{0}]  AlertId: [{1}], Description: [{2}] Details: [{3}]",
                severity, alertId, description, details ?? string.Empty);

            //-- Send to alert subsytem
            Instance.m_alertProvider.InsertAlert(severity, alertId, description, details);
        }

        /// <summary>
        /// Send an alert to the Windows Event Log.  All calls to this method will also go to the NMAlert susbsystem, and the log file.
        /// </summary>
        /// <remarks>
        /// The alert Id MUST be a documented event id, or the wrath of Product Managment, and worse, DevOps will befall you :)
        /// Writing to the Windows Event Log is even more restrictive than writng to the NM Alert subsystem.
        /// Refer to this page: https://wiki.nuancehce.com/display/NM/NM+Windows+Event+Logging
        /// which outlines alerting in general, and provides subpages for defining specific alert Ids and expected severity.
        /// </remarks>
        /// <param name="severity">The severity (see remarks)</param>
        /// <param name="eventId">Id of the windows event (see remarks)</param>
        /// <param name="description">Brief description of the alert (cannot be null or empty)</param>
        /// <param name="details">Additional details of the alert (optional)</param>
        public static void LogToWindowsEventLog(NMAlertSeverity severity, int eventId, string description, string details = null)
        {
            if (Instance == null)
                return;

            TraceEventType traceLevel;
            switch (severity)
            {
                case NMAlertSeverity.Critical:
                    traceLevel = TraceEventType.Critical; break;
                case NMAlertSeverity.Error:
                    traceLevel = TraceEventType.Error; break;
                case NMAlertSeverity.Warning:
                    traceLevel = TraceEventType.Warning; break;
                case NMAlertSeverity.Information:
                    traceLevel = TraceEventType.Information; break;
                default:
                    LogError("Unsupported severity [{0}]: AlertId: [{1}] Description: [{2}] Details: [3}]",
                        severity, eventId, description, details ?? string.Empty);
                    return;
            }

            //-- Send to the alert log
            LogNMAlert(severity, eventId, description, details);

            if (Instance.m_alertProvider.ShouldWriteToEventLog(severity, eventId, description, details))
            {
                //-- Send to the NT log
                string message;
                if (string.IsNullOrWhiteSpace(details))
                    message = description;
                else
                    message = description + $"\r\nDetails: {details}";
                Instance.m_windowsEventLog.TraceEvent(traceLevel, eventId, message);
            }
        }
        #endregion

        #region Trace Listener Filters
        private class EventIdFilter : TraceFilter
        {
            /// <summary>
            /// Returns true if the eventType is less than or equal to the maximum level configured for the filter.
            /// </summary>
            public override bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1, object[] data)
            {
                return id > 0;
            }
        }

        private class VerboseFilter : TraceFilter
        {
            /// <summary>
            /// Returns true if the eventType is less than or equal to the maximum level configured for the filter.
            /// </summary>
            public override bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1, object[] data)
            {
                if (eventType != TraceEventType.Verbose)
                    return true;

                return HQSLog.Verbose;
            }
        }

        private class ColoredConsoleTraceListener : ConsoleTraceListener
        {
            /// <summary>
            /// Construct the console listener
            /// </summary>
            public ColoredConsoleTraceListener()
            {
                this.Filter = new VerboseFilter();
            }

            #region TextWriterTraceListener Overrides
            public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, object data)
            {
                base.TraceData(eventCache, source, eventType, id, data);
            }

            public override void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, params object[] data)
            {
                base.TraceData(eventCache, source, eventType, id, data);
            }

            public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id)
            {
                if (eventType > TraceEventType.Verbose)
                    return;

                var filter = this.Filter;
                if (filter == null || filter.ShouldTrace(eventCache, source, eventType, id, null, null, null, null))
                    this._writeMessage(eventCache, source, eventType, id, "Event: {0}", new object[] { id });
            }

            public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
            {
                if (eventType > TraceEventType.Verbose)
                    return;

                var filter = this.Filter;
                if (filter == null || filter.ShouldTrace(eventCache, source, eventType, id, message, null, null, null))
                    this._writeMessage(eventCache, source, eventType, id, message, null);
            }

            public override void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, params object[] args)
            {
                if (eventType > TraceEventType.Verbose)
                    return;

                var filter = this.Filter;
                if (filter == null || filter.ShouldTrace(eventCache, source, eventType, id, format, args, null, null))
                    this._writeMessage(eventCache, source, eventType, id, format, args);
            }

            public override void TraceTransfer(TraceEventCache eventCache, string source, int id, string message, Guid relatedActivityId)
            {
                base.TraceTransfer(eventCache, source, id, message, relatedActivityId);
            }
            #endregion

            #region Implementation
            /// <summary>
            /// Write a message to the file.  If a Filter is present, it will be checked to see if the message should be written.
            /// </summary>
            private void _writeMessage(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, object[] args)
            {
                if (Environment.UserInteractive == false)
                    return;

                string message;
                if (args != null)
                    message = string.Format(format, args);
                else
                    message = format;

                ConsoleColor foregroundColor;
                string level = _getLevel(eventType, out foregroundColor);
                DateTime timeStamp = eventCache.DateTime.ToLocalTime();
                string line = string.Format("{0} [{1}] {2} - {3}", timeStamp.ToString("HH:mm:ss.fff"), eventCache.ThreadId, level, message);
                Console.ForegroundColor = foregroundColor;
                Console.BackgroundColor = ConsoleColor.Black;
                this.WriteLine(line);
                Console.ResetColor();
            }

            /// <summary>
            /// Return a textual representation of the trace type
            /// </summary>
            private string _getLevel(TraceEventType t, out ConsoleColor foregroundColor)
            {
                string level;
                switch (t)
                {
                    case TraceEventType.Verbose:
                        level = "DEBUG";
                        foregroundColor = ConsoleColor.DarkGray;
                        break;
                    case TraceEventType.Information:
                        level = "INFO";
                        foregroundColor = ConsoleColor.Gray;
                        break;
                    case TraceEventType.Warning:
                        level = "WARN";
                        foregroundColor = ConsoleColor.Yellow;
                        break;
                    case TraceEventType.Error:
                        level = "ERROR";
                        foregroundColor = ConsoleColor.Red;
                        break;
                    case TraceEventType.Critical:
                        level = "CRITICAL";
                        foregroundColor = ConsoleColor.Red;
                        break;
                    case TraceEventType.Start:
                        level = "START";
                        foregroundColor = ConsoleColor.DarkGray;
                        break;
                    case TraceEventType.Stop:
                        level = "STOP";
                        foregroundColor = ConsoleColor.DarkGray;
                        break;
                    default:
                        level = t.ToString();
                        foregroundColor = Console.ForegroundColor;
                        break;
                }
                return level;
            }
            #endregion
        }
        #endregion

        private sealed class NullAlertProvider : HQSLogAlertProvider
        {
            protected internal override void InsertAlert(NMAlertSeverity severity, int alertId, string description, string details)
            {
            }

            protected internal override bool ShouldWriteToEventLog(NMAlertSeverity severity, int eventId, string description, string details)
            {
                return false;
            }
        }
    }
}

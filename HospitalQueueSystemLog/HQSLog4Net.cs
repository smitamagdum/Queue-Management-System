using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace HospitalQueueSystemLog
{
    public class HQSLog4Net
    {
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public void Fatal(object message, [CallerMemberName] string memberName = "")
        {
            StackFrame frame = new StackFrame(1, true);
            var fileName = frame.GetFileName();
            var lineNumber = frame.GetFileLineNumber();
            string name = " Methode Name : " + memberName + "  File Name : " + fileName + " Line Number : " + lineNumber;

            Log.Fatal(message + name);
        }
        public void Fatal(object message, Exception exceptionMessage, [CallerMemberName] string memberName = "")
        {
            StackFrame frame = new StackFrame(1, true);
            var fileName = frame.GetFileName();
            var lineNumber = frame.GetFileLineNumber();
            string name = " Methode Name : " + memberName + "  File Name : " + fileName + " Line Number : " + lineNumber;

            Log.Fatal(message + name, exceptionMessage);
        }
        public void Error(object message, [CallerMemberName] string memberName = "")
        {
            StackFrame frame = new StackFrame(1, true);
            var fileName = frame.GetFileName();
            var lineNumber = frame.GetFileLineNumber();
            string name = " Methode Name : " + memberName + "  File Name : " + fileName + " Line Number : " + lineNumber;

            Log.Error(message + name);
        }
        public void Error(object message, Exception exceptionMessage, [CallerMemberName] string memberName = "")
        {
            StackFrame frame = new StackFrame(1, true);
            var fileName = frame.GetFileName();
            var lineNumber = frame.GetFileLineNumber();
            string name = " Methode Name : " + memberName + "  File Name : " + fileName + " Line Number : " + lineNumber;

            Log.Error(message + name, exceptionMessage);
        }
        public void Warn(object message, [CallerMemberName] string memberName = "")
        {
            StackFrame frame = new StackFrame(1, true);
            var fileName = frame.GetFileName();
            var lineNumber = frame.GetFileLineNumber();
            string name = " Methode Name : " + memberName + "  File Name : " + fileName + " Line Number : " + lineNumber;

            Log.Warn(message + name);
        }
        public void Warn(object message, Exception exceptionMessage, [CallerMemberName] string memberName = "")
        {
            StackFrame frame = new StackFrame(1, true);
            var fileName = frame.GetFileName();
            var lineNumber = frame.GetFileLineNumber();
            string name = " Methode Name : " + memberName + "  File Name : " + fileName + " Line Number : " + lineNumber;

            Log.Warn(message + name, exceptionMessage);
        }
        public void Info(object message, [CallerMemberName] string memberName = "")
        {
            StackFrame frame = new StackFrame(1, true);
            var fileName = frame.GetFileName();
            var lineNumber = frame.GetFileLineNumber();
            string name = " Methode Name : " + memberName + "  File Name : " + fileName + " Line Number : " + lineNumber;

            Log.Info(message + name);
        }
        public void Info(object message, Exception exceptionMessage, [CallerMemberName] string memberName = "")
        {
            StackFrame frame = new StackFrame(1, true);
            var fileName = frame.GetFileName();
            var lineNumber = frame.GetFileLineNumber();
            string name = " Methode Name : " + memberName + "  File Name : " + fileName + " Line Number : " + lineNumber;

            Log.Info(message + name, exceptionMessage);
        }
        public void Debug(object message, [CallerMemberName] string memberName = "")
        {

            StackFrame frame = new StackFrame(1, true);
            var fileName = frame.GetFileName();
            var lineNumber = frame.GetFileLineNumber();
            string name = " Methode Name : " + memberName + "  File Name : " + fileName + " Line Number : " + lineNumber;


            Log.Debug(message + name);
        }
        public void Debug(object message, Exception exceptionMessage, [CallerMemberName] string memberName = "")
        {
            StackFrame frame = new StackFrame(1, true);
            var fileName = frame.GetFileName();
            var lineNumber = frame.GetFileLineNumber();
            string name = " Methode Name : " + memberName + "  File Name : " + fileName + " Line Number : " + lineNumber;

            Log.Debug(message + name, exceptionMessage);
        }
    }
}

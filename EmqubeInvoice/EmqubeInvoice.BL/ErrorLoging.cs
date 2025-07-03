/*
 * ErrorLogging class logs the error in 3 different ways
 * 1 = logging error in error log file "Error" dd-MMM-yy.log
 * 2 = logging error in system event and viewing it thru event viewer
 * 3 = logging error in database
 * 
 

*/

#region namespace used
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using context = System.Web.HttpContext;
#endregion

namespace EmqubeInvoice.BL
{
    public class ErrorLoging
    {
        #region private variable declare
        private static bool m_logFile = false;
        private static bool m_logSystemEvent = false;
        private static bool m_logDatabase = false;

        private static string m_eventLog;
        private static string m_eventSource;
        #endregion

        #region Property for logging error in file true / false 
        public bool logFile
        {
            get
            {
                return m_logFile;
            }
            set
            {
                m_logFile = value;
            }
        }
        #endregion

        #region Property for logging error in system event true / false
        public bool logSystemEvent
        {
            get
            {
                return m_logSystemEvent;
            }
            set
            {
                m_logSystemEvent = value;
            }
        }
        #endregion

        #region Property for logging error in database true / false
        public bool logDatabase
        {
            get
            {
                return m_logDatabase;
            }
            set
            {
                m_logDatabase = value;
            }
        }
        #endregion

        #region Property eventLog
        public string eventLog
        {
            set
            {
                m_eventLog = value;
            }
        }
        #endregion

        #region Property eventSource for e.g. www.emqube.com 
        public string eventSource
        {
            set
            {
                m_eventSource = value;
            }
        }
        #endregion

        #region Public Method to log error
        /// <summary>
        /// Logs the error.
        /// </summary>
        /// <param name="ee">The ee.</param>
        /// <param name="userFriendlyError">The user friendly error.</param>
        /// <returns></returns>
        public void LogError(Exception ee)
        {            
            if (m_logFile) // if the logfile is set to true then log error in the log file
                LogErrorInLogFile(ee);

            if (m_logSystemEvent) // if the logsystemevent is set to true then log error in the system event
                LogErrorInSystemEvent(ee);

            if (m_logDatabase) // if the logdatabase is set to true then log error in the database
                LogErrorInDatabase(ee);

        }
        #endregion

        #region Private Method to log the error exception in log file
        /// <summary>
        /// Log the error and return
        /// </summary>
        /// <param name="ee">The ee.</param>
        public static void LogErrorInLogFile(Exception ee)
        {
            try
            {                
                string path = context.Current.Server.MapPath("~/ErrorLogging/");
                // check if directory exists
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                path = path + "Error"+ DateTime.Today.ToString("dd-MMM-yy") + ".log";
                // check if file exist
                if (!File.Exists(path))
                {
                    File.Create(path).Dispose();
                }
                 //log the error now
                using (StreamWriter writer = File.AppendText(path))
                {
                    string error = "\r\nLog written at : " + DateTime.Now.ToString() +
                                   "\r\nError occured on page : " + context.Current.Request.Url.ToString() +
                                   "\r\n\r\nHere is the actual error :\n" + ee.ToString()+
                                    "\r\n\r\nHere is the Source :\n" + ee.Source + "  StackTrace \n" + ee.StackTrace + " Message \n" + ee.Message + " InnerException \n" + ee.InnerException;
                    writer.WriteLine(error);
                    writer.WriteLine("====================================================================================");
                    writer.Flush();
                    writer.Close();
                }

            }
            catch
            {
                throw;
            }
        }
        #endregion

        #region Private Method to log the error exception in system event
        /// <summary>
        /// Logs the error in system event.
        /// </summary>
        /// <param name="ee">The ee.</param>
        private static void LogErrorInSystemEvent(Exception ee)
        {
            // check if source exists
            if (!EventLog.SourceExists(m_eventSource))
            {
                System.Diagnostics.EventLog.CreateEventSource(m_eventSource, m_eventLog);
            }

            // create the instance of the EventLog and log the error
            using (EventLog myLog = new EventLog(m_eventLog))
            {
                myLog.Source = m_eventSource;

                string error = "\r\nLog written at : " + DateTime.Now.ToString() +
                               "\r\nError occured on page : " + context.Current.Request.Url.ToString() +
                               "\r\n\nHere is the actual error :\n" + ee.ToString();
                myLog.WriteEntry(error, EventLogEntryType.Error);
            }

        }
        #endregion

        #region Private Method to log the error exception in database
        /// <summary>
        /// Logs the error in system event.
        /// </summary>
        /// <param name="ee">The ee.</param>
        private static void LogErrorInDatabase(Exception ee)
        {

        }
        #endregion

    }
}

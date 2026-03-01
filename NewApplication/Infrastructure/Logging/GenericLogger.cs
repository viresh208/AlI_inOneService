using log4net;
using log4net.Config;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Reflection;

namespace StudyConfigurationWizard.Infrastructure.Logging
{
    public class GenericLogger<T> : IGenericLogger<T>
    {
        private static bool _isConfigured = false;
        private readonly ILogger<T> _logger;

        public GenericLogger(ILogger<T> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Initializes Log4net configuration from the specified configuration file.
        /// </summary>
        /// <param name="configFilePath">The path to the Log4net configuration file.</param>
        public void InitializeLogger(string configFilePath = "log4net.config")
        {
            if (!_isConfigured)
            {
                var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
                XmlConfigurator.Configure(logRepository, new FileInfo(configFilePath));
                _isConfigured = true;
            }
        }

        /// <summary>
        /// Logs an informational message.
        /// </summary>
        public void LogInformation(string message)
        {
            // Log via Microsoft.Extensions.Logging
            _logger.LogInformation(message);

            // Optionally, log to Log4net (if needed)
            var log4NetLogger = LogManager.GetLogger(typeof(T));
            log4NetLogger.Info(message);
        }

        /// <summary>
        /// Logs an error message with an optional exception.
        /// </summary>
        public void LogError(string message, Exception exception = null)
        {
            // Log via Microsoft.Extensions.Logging
            if (exception != null)
            {
                _logger.LogError(exception, message);
            }
            else
            {
                _logger.LogError(message);
            }

            // Optionally, log to Log4net (if needed)
            var log4NetLogger = LogManager.GetLogger(typeof(T));
            log4NetLogger.Error(message, exception);
        }

        /// <summary>
        /// Logs an exception with an additional message.
        /// </summary>
        public void LogException(Exception exception, string additionalMessage)
        {
            var errMsg = $"Error occurred at {additionalMessage}: {exception.Message} {GetExceptionMessage(exception)}";

            // Log via Microsoft.Extensions.Logging
            _logger.LogError(exception, errMsg);

            // Optionally, log to Log4net (if needed)
            var log4NetLogger = LogManager.GetLogger(typeof(T));
            log4NetLogger.Error(errMsg, exception);
        }

        private static string GetExceptionMessage(Exception e)
        {
            return e.InnerException != null ? $"{e.Message} {e.InnerException}" : e.Message;
        }
    }
}

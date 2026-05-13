using Microsoft.AspNetCore.Http;
using Serilog.Context;
using Serilog.Core;
using Serilog.Core.Enrichers;
using System;
using System.Net.Http;
using ThreeSPOS.Sales.Apis.MenuSyncV2.Models;

namespace Microsoft.Extensions.Logging
{
    public static partial class LoggerExtensions
    {

        public static void LogInformation(this ILogger logger, string message, CustomMenuUploadLogs customMenuUploadLogs)
        {
            ILogEventEnricher[] enrichers =
                {
                 new PropertyEnricher("SystemID", customMenuUploadLogs.SystemID),
                 new PropertyEnricher("BranchID", customMenuUploadLogs.BranchID),
                 new PropertyEnricher("CustomProperty2", customMenuUploadLogs.CustomProperty2),
                 new PropertyEnricher("CustomProperty1", customMenuUploadLogs.CustomProperty1),
                 };
            using (LogContext.Push(enrichers))
            {
                logger.Log(LogLevel.Information, message);
            }
        }
        public static void LogDebug(this ILogger logger, string message, CustomErrorLogs customErrorLogs)
        {
            ILogEventEnricher[] enrichers =
                {
                 new PropertyEnricher("SystemID", customErrorLogs.SystemID),
                 new PropertyEnricher("CustomProperty1", customErrorLogs.CustomProperty1),

                 };
            using (LogContext.Push(enrichers))
            {
                logger.Log(LogLevel.Debug, message);
            }
        }

        public static void LogInformation(this ILogger logger, string message, CustomErrorLogs customErrorLogs)
        {
            ILogEventEnricher[] enrichers =
                {
                 new PropertyEnricher("SystemID", customErrorLogs.SystemID),
                 new PropertyEnricher("CustomProperty1", customErrorLogs.CustomProperty1),

                 };
            using (LogContext.Push(enrichers))
            {
                logger.Log(LogLevel.Information, message);
            }
        }
        public static void LogWarning(this ILogger logger, string message, CustomErrorLogs customErrorLogs)
        {
            ILogEventEnricher[] enrichers =
                {
                 new PropertyEnricher("SystemID", customErrorLogs.SystemID),
                 new PropertyEnricher("CustomProperty1", customErrorLogs.CustomProperty1),

                 };
            using (LogContext.Push(enrichers))
            {
                logger.Log(LogLevel.Warning, message);
            }
        }
        public static void LogError(this ILogger logger, string message, CustomErrorLogs customErrorLogs)
        {
            ILogEventEnricher[] enrichers =
                {
                 new PropertyEnricher("SystemID", customErrorLogs.SystemID),
                 new PropertyEnricher("CustomProperty1", customErrorLogs.CustomProperty1),

                 };
            using (LogContext.Push(enrichers))
            {
                logger.Log(LogLevel.Error, message);
            }
        }
        public static void LogError(this ILogger logger, Exception exception,string message, CustomErrorLogs customErrorLogs)
        {
            ILogEventEnricher[] enrichers =
                {
                 new PropertyEnricher("SystemID", customErrorLogs.SystemID),
                 new PropertyEnricher("CustomProperty1", customErrorLogs.CustomProperty1),

                 };
            using (LogContext.Push(enrichers))
            {
                logger.Log(LogLevel.Error, exception,message);
            }
        }
        public static void LogCritical(this ILogger logger, string message, CustomErrorLogs customErrorLogs)
        {
            ILogEventEnricher[] enrichers =
                {
                 new PropertyEnricher("SystemID", customErrorLogs.SystemID),
                 new PropertyEnricher("CustomProperty1", customErrorLogs.CustomProperty1),

                 };
            using (LogContext.Push(enrichers))
            {
                logger.Log(LogLevel.Critical, message);
            }
        }
        public static void LogCritical(this ILogger logger, Exception exception, string message, CustomErrorLogs customErrorLogs)
        {
            ILogEventEnricher[] enrichers =
                {
                 new PropertyEnricher("SystemID", customErrorLogs.SystemID),
                 new PropertyEnricher("CustomProperty1", customErrorLogs.CustomProperty1),

                 };
            using (LogContext.Push(enrichers))
            {
                logger.Log(LogLevel.Critical, exception, message);
            }
        }

    }
}

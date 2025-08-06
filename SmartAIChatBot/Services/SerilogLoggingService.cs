using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;
using SmartAIChatBot.Interfaces;

namespace SmartAIChatBot.Services
{
    public class SerilogLoggingService : ILoggingService
    {

        public void LogInformation(string message)
        {
            Serilog.Log.Information(message);
        }

        public void LogWarning(string message)
        {
            Serilog.Log.Warning(message);
        }

        public void LogError(string message, Exception ex = null)
        {
            Serilog.Log.Error(ex, message);
        }
    }
}

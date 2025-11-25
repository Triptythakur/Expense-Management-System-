namespace Expense_Management.CommanFunction
{
    public static class AuditLog
    {
        public static void Write(string message)
        {
            string logPath = "C:\\Logs\\auditlog.txt"; 
            string logEntry = $"{DateTime.Now}: {message}{Environment.NewLine}";

            File.AppendAllText(logPath, logEntry);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bankNightlyOperations.services
{
    internal class ExeRunner
    {

        public async Task<int> RunWithLogs(string exePath, Action<string> logAction)
        {
            Process process = new Process();
            process.StartInfo.FileName = "cmd.exe";
            process.StartInfo.Arguments = $"/c \"{exePath}\"";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.CreateNoWindow = true;

            process.OutputDataReceived += (s, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                    logAction(e.Data);
            };

            process.Start();
            process.BeginOutputReadLine();

            await process.WaitForExitAsync();
            return process.ExitCode;
        }



    }
}

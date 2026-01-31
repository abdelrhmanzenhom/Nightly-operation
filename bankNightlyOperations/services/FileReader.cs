using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bankNightlyOperations.services
{
    internal class FileReader
    {
        
        string logs;
        public FileReader() {
        }
        public string errorReader(string logFile)
        {

            StreamReader sr = new StreamReader(logFile);
            string line;
            logs = null;
            while ((line = sr.ReadLine()) != null)
            {
                if (line.IndexOf("error", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    Trace.WriteLine(line);
                    logs += '\n'+line;
                }
            }
            if (logs != null) 
                return logs;
                else
            return "working";

        }
    }
}



    


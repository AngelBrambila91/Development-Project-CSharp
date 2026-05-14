using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static System.Environment;

namespace MyTakeProject.DataContext.MSSQL
{
    public class MyTakeProjectContextLogger
    {
        public static void WriteLine(string message)
        {
            string folder = Path.Combine(GetFolderPath(SpecialFolder.Desktop), "book-logs-mssql");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            string dateTimeStamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string path = Path.Combine(folder, $"log-{dateTimeStamp}.txt");
            StreamWriter textFile = File.AppendText(path);
            textFile.WriteLine(message);
            textFile.Close();
        }
    }
}